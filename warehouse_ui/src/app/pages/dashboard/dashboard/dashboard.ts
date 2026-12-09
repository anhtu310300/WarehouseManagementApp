import {
  Component,
  inject,
  OnDestroy,
  OnInit,
  signal,
} from '@angular/core';
import { DatePipe, DecimalPipe, formatDate } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Subscription } from 'rxjs';


import { GLOBAL_CONSTANT } from '../../../core/constant/global.constant';
import { DashboardService } from '../../../core/services/dashboard-service';
import { WarehouseService } from '../../../core/services/warehouse-service';
import { IOwnerDashboardResponse, IWarehouseDashboardResponse } from '../../../core/models/interfaces/dashboard.model';
import { WarehouseModel } from '../../../core/models/classes/warehouse.model';
import { IUser } from '../../../core/models/interfaces/IUser';
import { IApiResponse } from '../../../core/models/interfaces/api-response.model';

@Component({
  imports: [ReactiveFormsModule, DatePipe, DecimalPipe],
  selector: 'app-dashboard',
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit, OnDestroy {
  dashboardService = inject(DashboardService);
  warehouseService = inject(WarehouseService);
  formBuilder = inject(FormBuilder);

  ownerDashboard = signal<IOwnerDashboardResponse | null>(null);
  warehouseDashboard = signal<IWarehouseDashboardResponse | null>(null);
  warehouseList = signal<WarehouseModel[]>([]);

  isOwnerLoading = signal<boolean>(false);
  isShowLoader = signal<boolean>(false);

  role: string = '';
  filterForm!: FormGroup;
  subscription = new Subscription();

  ngOnInit(): void {
    this.initializeForm();

    const localData = localStorage.getItem(
      GLOBAL_CONSTANT.LOCAL_LOGIN_KEY,
    );

    if (localData) {
      const loggedUser: IUser = JSON.parse(localData);
      this.role = loggedUser.role;
    }

    if (this.role === 'Admin') {
      this.getOwnerDashboard();
    }

    if (this.role === 'Admin' || this.role === 'Manager') {
      this.getAllWarehouse();
    }
  }

  initializeForm(): void {
    this.filterForm = this.formBuilder.group({
      warehouseId: [0, [Validators.required, Validators.min(1)]],
      date: [
        formatDate(new Date(), 'yyyy-MM-dd', 'en-US'),
        [Validators.required],
      ],
    });
  }

  getOwnerDashboard(): void {
    if (this.isOwnerLoading()) return;

    this.isOwnerLoading.set(true);

    this.subscription.add(
      this.dashboardService.getOwnerDashboard().subscribe({
        next: (res: IApiResponse<IOwnerDashboardResponse>) => {
          this.isOwnerLoading.set(false);

          if (res.isSuccess && res.data) {
            this.ownerDashboard.set(res.data);
          } else {
            alert(res.errorMessages);
          }
        },
        error: (err: HttpErrorResponse) => {
          this.isOwnerLoading.set(false);

          alert(
            err.error?.errorMessages?.join('\n') ||
              'Unable to load the overview.',
          );
        },
      }),
    );
  }

  getAllWarehouse(): void {
    this.isShowLoader.set(true);

    this.subscription.add(
      this.warehouseService.getAll().subscribe({
        next: (res: IApiResponse<WarehouseModel[]>) => {
          this.isShowLoader.set(false);

          if (res.isSuccess) {
            this.warehouseList.set(res.data ?? []);

            const firstWarehouse = this.warehouseList()[0];

            if (firstWarehouse) {
              this.filterForm.patchValue({
                warehouseId: firstWarehouse.warehouseId,
              });

              this.getWarehouseDashboard();
            }
          } else {
            alert(res.errorMessages);
          }
        },
        error: (err: HttpErrorResponse) => {
          this.isShowLoader.set(false);

          alert(
            err.error?.errorMessages?.join('\n') ||
              'Unable to load warehouses.',
          );
        },
      }),
    );
  }

  getWarehouseDashboard(): void {
    if (this.filterForm.invalid || this.isShowLoader()) return;

    const warehouseId = Number(this.filterForm.value.warehouseId);
    const date: string = this.filterForm.value.date;

    this.isShowLoader.set(true);
    this.warehouseDashboard.set(null);

    this.subscription.add(
      this.dashboardService
        .getWarehouseDashboard(warehouseId, date)
        .subscribe({
          next: (res: IApiResponse<IWarehouseDashboardResponse>) => {
            this.isShowLoader.set(false);

            if (res.isSuccess && res.data) {
              this.warehouseDashboard.set(res.data);
            } else {
              alert(res.errorMessages);
            }
          },
          error: (err: HttpErrorResponse) => {
            this.isShowLoader.set(false);

            alert(
              err.error?.errorMessages?.join('\n') ||
                'Unable to load the warehouse dashboard.',
            );
          },
        }),
    );
  }

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }
}