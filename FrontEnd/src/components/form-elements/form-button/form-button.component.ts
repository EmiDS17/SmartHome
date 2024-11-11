import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-form-button',
  templateUrl: './form-button.component.html',
  styles: ``,
  standalone: true,
})
export class FormButtonComponent {
  @Input({required: true}) title!: string;
  @Input() className: string = '';
  @Input() disabled: boolean | null = null;
}
