import { Component } from '@angular/core';
import { FormGroup, FormControl, Validators } from '@angular/forms';

@Component({
  selector: 'app-create-company-form',
  templateUrl: './create-company-form.component.html',
  styles: ``
})
export class CreateCompanyFormComponent {
  public readonly formField: any = {
    companyName: {
      name: "companyName",
      required: "Company Name is required"
    },
    logoPath: {
      name: "logoPath",
      required: "Logo URL is required"
    },
    rut: {
      name: "rut",
      required: "Rut is required"
    },
    modelValidatorImplementationName: {
      name: "modelValidatorImplementationName",
      required: "Model Validator is required"
    }
  }

  createCompanyForm = new FormGroup({
    [this.formField.companyName.name]: new FormControl("", [
      Validators.required
    ]),
    [this.formField.logoPath.name]: new FormControl("", [
      Validators.required
    ]),
    [this.formField.rut.name]: new FormControl("", [
      Validators.required
    ]),
    [this.formField.modelValidatorImplementationName.name]: new FormControl("", [
      Validators.required
    ]),
  });

  modelValidatorsStatus: {
    loading?: true,
    modelValidators: Array<string>,
    error?: string
  } | null = null;

  createCompanyStatus: {
    loading?: true,
    error?: string
  } | null = null;

  modelValidators: Array<string> = ["Model Validator 1", "Model Validator 2", "Model Validator 3"];

  public onSubmit(values: any) {
    console.log(values);
  }
}
