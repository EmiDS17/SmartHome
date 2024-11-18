import { Component, EventEmitter, Output } from '@angular/core';
import { FormGroup, FormControl, Validators } from '@angular/forms';
import { AdminManagementService } from '../../../../../backend/services/admin/admin-management.service';
import { DeleteAdminModel } from '../../../../../backend/services/admin/Models/delete-admin-model';

@Component({
  selector: 'app-delete-admin-form',
  templateUrl: './delete-admin-form.component.html',
  styles: `div { padding-bottom: 1.5rem; }`
})
export class DeleteAdminFormComponent {
  public readonly formField: any = {
    email: {
      name: "email",
      required: "Email is required",
      email: "Email is invalid"
    }
  }

  deleteAdminForm = new FormGroup({
    [this.formField.email.name]: new FormControl("", [
      Validators.required, Validators.email
    ])
  });

  deleteAdminStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(
    private readonly _adminManagementService: AdminManagementService
  ) { }

  onSubmit(values: DeleteAdminModel) {
    if (confirm("Are you sure you want to delete this admin?")) {
      this.deleteAdminStatus = { loading: true };

      this._adminManagementService.deleteAdmin(values)
        .subscribe({
          next: () => {
            this.deleteAdminStatus = null;
            ui("#success");
          },
          error: (error) => {
            this.deleteAdminStatus = { error };
            ui("#error");
          }
        });
    }
  }
}
