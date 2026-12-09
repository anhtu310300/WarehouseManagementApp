import { Component, inject, signal } from '@angular/core';
import { IUser } from '../../../core/models/interfaces/IUser';
import { GLOBAL_CONSTANT } from '../../../core/constant/global.constant';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { CommonService } from '../../../core/services/common-service';
import { User } from '../../../core/services/user';

@Component({
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  selector: 'app-layout',
  styleUrl: './layout.css',
  templateUrl: './layout.html',
})
export class Layout {
  loggedUser!: IUser;
  router = inject(Router);
  userService = inject(User);
  commonService = inject(CommonService);
  isShowLoader = signal<boolean>(false);

  constructor() {
    const localData = localStorage.getItem(GLOBAL_CONSTANT.LOCAL_LOGIN_KEY);
    if (localData != null) {
      this.loggedUser = JSON.parse(localData);
    }

    this.commonService.isShowLoader$.subscribe({
      next: (flag: boolean) => {
        this.isShowLoader.set(flag);
      },
    });
  }

  onSignOut(): void {
    this.userService.revokeToken().subscribe({
      next: () => this.clearSession(),
      error: () => this.clearSession(),
    });
  }

  private clearSession(): void {
    localStorage.removeItem(GLOBAL_CONSTANT.LOCAL_TOKEN_KEY);
    localStorage.removeItem(GLOBAL_CONSTANT.LOCAL_LOGIN_KEY);
    void this.router.navigateByUrl('/login');
  }
}
