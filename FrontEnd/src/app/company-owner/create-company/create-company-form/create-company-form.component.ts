import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormGroup, FormControl, Validators } from '@angular/forms';
import { Subscription } from 'rxjs';
import { CreateCompanyService } from '../../../../backend/services/company-owner/create-company.service';
import { ModelValidatorStatus } from './models/model-validator-status';
import { CreateCompanyModel } from '../../../../backend/services/company-owner/models/create-company-model';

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

  validatorStatus: ModelValidatorStatus = {
    loading: true,
    modelValidators: []
  };

  createCompanyStatus: {
    loading?: true,
    error?: string
  } | null = null;

  private _modelValidatorsGetAllSubscription: Subscription | null = null;

  constructor(
    private readonly _createCompanyService: CreateCompanyService
  ) { }

  ngOnDestroy() {
    this._modelValidatorsGetAllSubscription?.unsubscribe();
  }

  ngOnInit() {
    this._modelValidatorsGetAllSubscription = this._createCompanyService.getModelValidators().subscribe({
      next: (response) => {
        this.validatorStatus = {
          modelValidators: response.modelValidators
        }
      },
      error: (error) => {
        this.validatorStatus = {
          modelValidators: [],
          error
        };
        ui("#validators-error");
      }
    });
  }

  public onSubmit(values: CreateCompanyModel) {
    this.createCompanyStatus = { loading: true };

    this._createCompanyService.createCompany(values).subscribe({
      next: (response) => {
        this.createCompanyStatus = null;
        ui("#success");
      },
      error: (error) => {
        this.createCompanyStatus = { error };
        ui("#submit-error");
      }
    });
    
    console.log(values);

  }
}
