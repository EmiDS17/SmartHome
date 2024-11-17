import { Component } from '@angular/core';
import { AdminManagementService } from '../../../../../backend/services/admin/admin-management.service';

@Component({
  selector: 'app-register-company-owner-form',
  templateUrl: './register-company-owner-form.component.html',
  styles: `.error-div { color: #ba1a1a; }
  div { padding-bottom: 1.5rem; }`
})
export class RegisterCompanyOwnerFormComponent {

  registerCompanyOwnerStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _adminManagementService: AdminManagementService
  ) { }

  public onSubmit(value: any) {
    console.log(value);
    this.registerCompanyOwnerStatus = { loading: true };

    this._adminManagementService.registerCompanyOwner(value)
      .subscribe({
        next: (response) => {
          this.registerCompanyOwnerStatus = null;
          ui("#success")
        },
        error: (error) => {
          this.registerCompanyOwnerStatus = { error };
          ui("#error")
        }
      });
  }
}
