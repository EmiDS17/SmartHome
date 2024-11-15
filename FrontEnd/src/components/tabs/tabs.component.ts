import { Component, Input } from '@angular/core';
import { TabItem } from './tab-item';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-tabs',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './tabs.component.html',
  styles: `span { margin: 0 1rem; }`
})
export class TabsComponent {
@Input({required: true}) tabs!: TabItem[];
}
