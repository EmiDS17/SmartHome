import { Component } from '@angular/core';
import { AdminManagementService } from '../../../../../backend/services/admin/admin-management.service';
import { CreateOthersModel } from '../../../../../backend/services/admin/Models/create-others-model';

@Component({
  selector: 'app-register-admin-form',
  templateUrl: './register-admin-form.component.html',
  styles: `.error-div { color: #ba1a1a; }
  div { padding-bottom: 1.5rem; }
  .success { background-color: #d4edda; border-color: #c3e6cb; color: #155724; padding: 0.75rem 1.25rem; margin-bottom: 1rem; border: 1px solid transparent; border-radius: 0.25rem; }`
})
export class RegisterAdminFormComponent {

  registerAdminStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _adminManagementService: AdminManagementService
  ) { }

  public onSubmit(values: CreateOthersModel) {
    this.registerAdminStatus = { loading: true };

    this._adminManagementService.registerAdmin(values)
      .subscribe({
        next: (response) => {
          this.registerAdminStatus = null;
          ui("#success");
        },
        error: (error) => {
          this.registerAdminStatus = { error };
          ui("#error");
        }
      });
  }
}
