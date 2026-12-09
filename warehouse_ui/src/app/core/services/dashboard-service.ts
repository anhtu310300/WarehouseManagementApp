import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { GLOBAL_CONSTANT } from '../constant/global.constant';
import { IApiResponse } from '../models/interfaces/api-response.model';
import {
  IOwnerDashboardResponse,
  IWarehouseDashboardResponse,
} from '../models/interfaces/dashboard.model';

@Injectable({
  providedIn: 'root',
})
export class DashboardService {
  http = inject(HttpClient);

  api_url: string = `${environment.API_URL}/${GLOBAL_CONSTANT.API_METHODS.DASHBOARDS}`;

  getOwnerDashboard(): Observable<IApiResponse<IOwnerDashboardResponse>> {
    return this.http.get<IApiResponse<IOwnerDashboardResponse>>(`${this.api_url}/owner`);
  }

  getWarehouseDashboard(
    warehouseId: number,
    date: string,
  ): Observable<IApiResponse<IWarehouseDashboardResponse>> {
    return this.http.get<IApiResponse<IWarehouseDashboardResponse>>(
      `${this.api_url}/warehouses/${warehouseId}`,
      {
        params: { date },
      },
    );
  }
}
