import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-success-modal',
  standalone: true,
  imports: [],
  templateUrl: './success-modal.component.html',
  styles: `div { background-color: #d4edda; border-color: #c3e6cb;
    color: #155724; padding: 0.75rem 1.25rem; margin-bottom: 1rem;
    border: 1px solid transparent; border-radius: 0.25rem; }`
})
export class SuccessModalComponent {
@Input({ required: true}) message!: string;
@Input({ required: true}) id!: string;
}
