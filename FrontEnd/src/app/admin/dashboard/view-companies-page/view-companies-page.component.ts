import { Component } from '@angular/core';
import { CompanyInfoResponse } from '../../../../backend/services/admin/Models/company-info-response';
import { GetCompaniesQueryParams } from '../../../../backend/services/admin/Models/get-companies-query-params';
import { GetCompaniesResponse } from '../../../../backend/services/admin/Models/get-companies-response';
import { Router, ActivatedRoute } from '@angular/router';
import { Subject, debounceTime, takeUntil } from 'rxjs';
import { AdminDashboardService } from '../../../../backend/services/admin/admin-dashboard.service';

@Component({
  selector: 'app-view-companies-page',
  templateUrl: './view-companies-page.component.html',
  styleUrl: './view-companies-page.component.css'
})
export class ViewCompaniesPageComponent {
  loadCompaniesStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  currentTotalPages = 1;
  currentCompanies: CompanyInfoResponse[] = [];

  pageNumber: number = 1;
  pageSize: number = 10;
  companyName?: string;
  ownerFullName?: string;

  private destroy$ = new Subject<void>();
  private companyNameInput$ = new Subject<string>();
  private ownerFullNameInput$ = new Subject<string>();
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
      this.companyName = params['companyName'] || null;
      this.ownerFullName = params['ownerFullName'] || null;

      this.loadCompanies();
    });

    this.companyNameInput$
      .pipe(debounceTime(500), takeUntil(this.destroy$))
      .subscribe((value) => {
        this.companyName = value;
        this.loadCompanies();
      });

    this.ownerFullNameInput$
      .pipe(debounceTime(500), takeUntil(this.destroy$))
      .subscribe((value) => {
        this.ownerFullName = value;
        this.loadCompanies();
      });

    this.pageSizeInput$
      .pipe(debounceTime(1000), takeUntil(this.destroy$))
      .subscribe((value) => {
        this.pageSize = value;
        this.loadCompanies();
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onPageChange(page: number) {
    this.pageNumber = page;
    this.loadCompanies();
    console.log('Page changed to: ', page);
  }

  onCompanyNameInputChange(value: string) {
    this.companyNameInput$.next(value);
  }

  onOwnerFullNameInputChange(value: string) {
    this.ownerFullNameInput$.next(value);
  }

  onPageSizeInputChange(value: number) {
    this.pageSizeInput$.next(value);
  }

  loadCompanies() {
    this.loadCompaniesStatus = { loading: true };
    let queryParams = this.updateQueryParams();

    this._adminDashboardService.getCompanies(queryParams)
      .subscribe({
        next: (response: GetCompaniesResponse) => {
          this.loadCompaniesStatus = null;
          this.currentCompanies = response.records;
          this.currentTotalPages = Math.max(response.totalPages, 1);
        },
        error: (error) => {
          this.loadCompaniesStatus = { error: error };
          ui("#error");
        }
      });
  }

  private updateQueryParams(): GetCompaniesQueryParams {
    let params: GetCompaniesQueryParams = {
      pageNumber: this.pageNumber,
      pageSize: this.pageSize,
      companyName: this.companyName,
      ownerFullName: this.ownerFullName
    };

    this._router.navigate([], {
      relativeTo: this._activatedRoute,
      queryParams: params,
      queryParamsHandling: 'merge'
    });

    return params;
  }
}
