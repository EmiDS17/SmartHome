import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-error-modal',
  standalone: true,
  imports: [],
  templateUrl: './error-modal.component.html',
  styles: `div { background-color: #ffb4ab; border-color: #c3e6cb;
    color: #690005; padding: 0.75rem 1.25rem; margin-bottom: 1rem;
    border: 1px solid transparent; border-radius: 0.25rem; }`
})
export class ErrorModalComponent {
  @Input({ required: true}) message!: string;
  @Input({ required: true}) id!: string;
}
