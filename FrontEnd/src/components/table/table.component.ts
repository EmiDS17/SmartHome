import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-table',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './table.component.html',
  styles: ``
})
export class TableComponent {
  @Input({ required: true }) headers!: { label: string, key: string }[];
  @Input({ required: true }) rows!: any[];

}
