import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-slider',
  standalone: true,
  imports: [],
  templateUrl: './slider.component.html',
  styles: ``
})
export class SliderComponent {
  @Input() label: string | null = null;
  @Input() min: number | null = null;
  @Input() max: number | null = null;

  @Output() valueChange = new EventEmitter<number>();

  public onValueChange(event: any) {
    this.valueChange.emit(event.target.value);
  }
}
