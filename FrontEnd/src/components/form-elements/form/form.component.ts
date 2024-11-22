import {Component, EventEmitter, Input, Output} from '@angular/core';
import {FormGroup} from '@angular/forms';
import {ReactiveFormsModule} from '@angular/forms';

@Component({
    selector: 'app-form',
    templateUrl: './form.component.html',
    styles: ``,
    standalone: true,
    imports: [ReactiveFormsModule]
})
export class FormComponent {
    @Input({required: true}) form!: FormGroup;

    @Output() onSubmit = new EventEmitter<any>();

    public onLocalSubmit() {
        const isValid = this.form.valid;

        if (!isValid) {
            this.form.markAllAsTouched();
            return;
        }
        this.onSubmit.emit(this.form.value);
        this.form.reset();
    }
}
