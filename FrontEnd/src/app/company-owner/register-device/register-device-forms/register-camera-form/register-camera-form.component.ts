import { Component } from '@angular/core';
import { RegisterDeviceService } from '../../../../../backend/services/devices/register-device.service';
import { FormGroup, FormControl, Validators, FormArray } from '@angular/forms';

@Component({
  selector: 'app-register-camera-form',
  templateUrl: './register-camera-form.component.html',
  styles: `.photo-input { display: flex;
    justify-content: row; }`
})
export class RegisterCameraFormComponent {
  public readonly formField: any = {
    name: {
      name: 'name',
      required: 'Name is required',
      minlength: 'Name must be at least 3 characters long',
    },
    model: {
      value: {
        name: 'model.value',
        required: 'Model Value is required',
      },
    },
    description: {
      name: 'description',
      required: 'Description is required',
    },
    photos: {
      name: 'photos',
      required: 'At least one photo URL is required',
      url: {
        name: 'url',
        required: 'Photo URL is required',
        pattern: 'Photo URL must be a valid URL',
      },
    },
    supportsMotionDetection:
    {
      name: 'supportsMotionDetection',
    },
    supportsPersonDetection:
    {
      name: 'supportsPersonDetection',
    },
  };

  cameraForm = new FormGroup({
    [this.formField.name.name]: new FormControl('', [
      Validators.required,
      Validators.minLength(3),
    ]),
    model: new FormGroup({
      [this.formField.model.value.name.split('.')[1]]: new FormControl('', [
        Validators.required,
      ]),
    }),
    [this.formField.description.name]: new FormControl('', Validators.required),
    [this.formField.photos.name]: new FormArray([
      new FormGroup({
        [this.formField.photos.url.name]: new FormControl('', [
          Validators.required
        ]),
      }),
    ]),
    [this.formField.supportsMotionDetection.name]: new FormControl(false),
    [this.formField.supportsPersonDetection.name]: new FormControl(false),
  });

  get photos(): FormArray {
    return this.cameraForm.get(this.formField.photos.name) as FormArray;
  }

  addPhoto(): void {
    this.photos.push(
      new FormGroup({
        [this.formField.photos.url.name]: new FormControl('', [
          Validators.required,
        ]),
      })
    );
  }

  removePhoto(index: number): void {
    this.photos.removeAt(index);
  }

  registerStatus: {
    loading?: true;
    error?: string;
  } | null = null;

  constructor(private readonly _registerDeviceService: RegisterDeviceService
  ) { }

  onSubmit(): void {
    const isValid = this.cameraForm.valid;

    if (!isValid) {
      this.cameraForm.markAllAsTouched();
      return;
    }

    const formValue = { ...this.cameraForm.value } as any;
    formValue.photos = (formValue.photos as { url: string }[]).map(photo => photo.url);
    this.cameraForm.reset();

    this.registerStatus = { loading: true };

    this._registerDeviceService.registerCamera(formValue).subscribe({
      next: () => {
        this.registerStatus = null;
        ui('#success');
      },
      error: (error) => {
        this.registerStatus = { error };
        ui('#error');
      },
    });
  }

}
