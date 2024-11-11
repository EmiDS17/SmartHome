import { NgIf, NgClass } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-input',
  standalone: true,
  imports: [FormsModule, NgIf, NgClass],
  templateUrl: './input.component.html',
  styleUrl: './input.component.css'
})
export class InputComponent {
  @Input() label: string | null = null;
  @Input() type: "text" | "password" | "number" = "text";
  @Input() value: string | null = null;
  @Input() error: string | null = null;

  @Output() valueChange = new EventEmitter<string>();

  public onValueChange(event: any) {
    this.valueChange.emit(event.target.value);
  }
}
