import { Component } from '@angular/core';
import { AccountInfoResponse } from '../../../../backend/services/admin/Models/account-info-response';
import { GetAccountsResponse } from '../../../../backend/services/admin/Models/get-accounts-response';
import { GetAccountsQueryParams } from '../../../../backend/services/admin/Models/get-accounts-query-params';
import { AdminDashboardService } from '../../../../backend/services/admin/admin-dashboard.service';
import { Router, ActivatedRoute } from '@angular/router';
import { debounceTime, Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-view-accounts-page',
  templateUrl: './view-accounts-page.component.html',
  styleUrls: ['./view-accounts-page.component.css']
})
export class ViewAccountsPageComponent {
  loadAccountsStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  currentTotalPages = 1;
  currentAccounts: AccountInfoResponse[] = [];

  pageNumber: number = 1;
  pageSize: number = 10;
  role?: string;
  fullName?: string;

  private destroy$ = new Subject<void>();
  private roleInput$ = new Subject<string>();
  private fullNameInput$ = new Subject<string>();
  private pageSizeInput$ = new Subject<number>();

  constructor(
    private readonly _adminDashboardService: AdminDashboardService,
    private readonly _router: Router,
    private readonly _activatedRoute: ActivatedRoute
  ) { }

  ngOnInit(): void {
    this._activatedRoute.queryParams.subscribe(params => {
      this.pageNumber = +params['pageNumber'] || 1;
      this.pageSize = +params['pageSize'] || 10;
      this.role = params['role'] || null;
      this.fullName = params['fullName'] || null;

      this.loadAccounts();
    });

    this.roleInput$
      .pipe(debounceTime(500), takeUntil(this.destroy$))
      .subscribe((value) => {
        this.role = value;
        this.loadAccounts();
      });

    this.fullNameInput$
      .pipe(debounceTime(500), takeUntil(this.destroy$))
      .subscribe((value) => {
        this.fullName = value;
        this.loadAccounts();
      });

    this.pageSizeInput$
      .pipe(debounceTime(1000), takeUntil(this.destroy$))
      .subscribe((value) => {
        this.pageSize = +value;
        this.loadAccounts();
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onPageChange(page: number) {
    this.pageNumber = page;
    this.loadAccounts();
    console.log('Page changed to: ', page);
  }

  onPageSizeInputChange(pageSize: number) {
    this.pageSizeInput$.next(pageSize);
    console.log('Page size changed to: ', pageSize);
  }

  onRoleInputChange(role: string) {
    this.roleInput$.next(role);
    console.log('Role changed to: ', role);
  }

  onFullNameInputChange(fullName: string) {
    this.fullNameInput$.next(fullName);
    console.log('Full Name changed to: ', fullName);
  }

  loadAccounts(): void {
    this.loadAccountsStatus = { loading: true };
    let queryParams = this.updateQueryParams();

    this._adminDashboardService.getAccounts(queryParams)
      .subscribe({
        next: (response: GetAccountsResponse) => {
          this.loadAccountsStatus = null;
          this.currentAccounts = response.records;
          this.currentTotalPages = Math.max(response.totalPages, 1);
        },
        error: (error) => {
          this.loadAccountsStatus = { error };
          ui("#error");
        }
      });
  }

  updateQueryParams(): GetAccountsQueryParams {
    let params: GetAccountsQueryParams = {
      pageNumber: this.pageNumber,
      pageSize: this.pageSize,
      role: this.role,
      fullName: this.fullName
    };

    this._router.navigate([], {
      relativeTo: this._activatedRoute,
      queryParams: params,
      queryParamsHandling: 'merge',
    });

    return params;
  }
}
