import { Component,  Input} from '@angular/core';
import {CommonModule} from '@angular/common';

@Component({
    selector: 'app-home-card-grid',
    standalone: true,
    imports: [CommonModule],
    templateUrl: './home-card-grid.component.html',
    styleUrl: './home-card-grid.component.css'
})
export class HomeCardGridComponent {

    @Input() items!: { name: string; addressStreet: string }[] | null; // Lista de ítems para mostrar
    @Input() columns: number = 3; // Número de columnas por fila


    getRows(): { name: string; addressStreet: string }[][]{
      
            const rows: { name: string; addressStreet: string }[][] = [];
            for (let i = 0; i < this.items!.length; i += this.columns) {
                rows.push(this.items!.slice(i, i + this.columns));
            }
            return rows;
        
    }
}