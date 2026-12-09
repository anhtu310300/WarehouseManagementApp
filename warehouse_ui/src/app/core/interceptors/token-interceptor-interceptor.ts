import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, catchError, finalize, shareReplay, switchMap, tap, throwError } from 'rxjs';
import { GLOBAL_CONSTANT } from '../constant/global.constant';
import { environment } from '../../../environments/environment';
import { User } from '../services/user';
import { IApiResponse } from '../models/interfaces/api-response.model';
import { IAuthLoginResponse } from '../models/interfaces/IUser';

let refreshRequest$: Observable<IApiResponse<IAuthLoginResponse>> | null = null;

export const tokenInterceptor: HttpInterceptorFn = (req, next) => {
  const userService = inject(User);
  const router = inject(Router);


  const isApiRequest = req.url.startsWith(`${environment.API_URL}/`);
  const requestPath = req.url.split('?')[0];
  const authEndpoints = [
    GLOBAL_CONSTANT.API_METHODS.LOGIN,
    GLOBAL_CONSTANT.API_METHODS.REFRESH,
    GLOBAL_CONSTANT.API_METHODS.REVOKE,
  ];
  const isAuthRequest = authEndpoints.some(
    (endpoint) => requestPath === `${environment.API_URL}/${endpoint}`,
  );


  if (!isApiRequest || isAuthRequest) {
    return next(req);
  }

  const token = localStorage.getItem(GLOBAL_CONSTANT.LOCAL_TOKEN_KEY);

  if (!token) {
    return next(req);
  }


  const authRequest = req.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`,
    },
  });


  return next(authRequest).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status !== 401) {
        return throwError(() => error);
      }


      const latestToken = localStorage.getItem(GLOBAL_CONSTANT.LOCAL_TOKEN_KEY);

      if (!latestToken) {
        return throwError(() => error);
      }

      if (latestToken !== token) {
        return next(
          req.clone({
            setHeaders: {
              Authorization: `Bearer ${latestToken}`,
            },
          }),
        );
      }
       
      if (!refreshRequest$) {
        refreshRequest$ = userService.refreshToken().pipe(
          tap((response) => {
            if (localStorage.getItem(GLOBAL_CONSTANT.LOCAL_TOKEN_KEY) !== token) {
              throw new Error('Session changed during refresh');
            }

            const newToken = response.data?.accessToken;

            if (!response.isSuccess || !newToken) {
              throw new Error('Refresh did not return a valid access token');
            }

            localStorage.setItem(GLOBAL_CONSTANT.LOCAL_TOKEN_KEY, newToken);
          }),
          catchError((refreshError) => {
            if (
              localStorage.getItem(GLOBAL_CONSTANT.LOCAL_TOKEN_KEY) === token &&
              (!(refreshError instanceof HttpErrorResponse) ||
                refreshError.status === 401 ||
                refreshError.status === 403)
            ) {
              localStorage.removeItem(GLOBAL_CONSTANT.LOCAL_TOKEN_KEY);
              localStorage.removeItem(GLOBAL_CONSTANT.LOCAL_LOGIN_KEY);
              void router.navigate(['/login']);
            }

            return throwError(() => refreshError);
          }),
          finalize(() => {
            refreshRequest$ = null;
          }),
          shareReplay({ bufferSize: 1, refCount: false }),
        );
      }

       

      return refreshRequest$.pipe(
        switchMap((response) => {
          const retryRequest = req.clone({
            setHeaders: {
              Authorization: `Bearer ${response.data!.accessToken}`,
            },
          });

          return next(retryRequest);
        }),
      );
    }),
  );
};
