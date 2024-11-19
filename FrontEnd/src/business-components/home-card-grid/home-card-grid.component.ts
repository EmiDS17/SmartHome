import { Component,  Input} from '@angular/core';
import {CommonModule} from '@angular/common';
import { Router } from '@angular/router';

@Component({
    selector: 'app-home-card-grid',
    standalone: true,
    imports: [CommonModule],
    templateUrl: './home-card-grid.component.html',
    styleUrl: './home-card-grid.component.css'
})
export class HomeCardGridComponent {

    @Input() items!: { name: string; addressStreet: string ;id:number}[] | null; 
    @Input() columns: number = 3;
    
    constructor(private router: Router) {}

    getRows(): { name: string; addressStreet: string ;id:number}[][]{
      
            const rows: { name: string; addressStreet: string ;id:number}[][] = [];
            for (let i = 0; i < this.items!.length; i += this.columns) {
                rows.push(this.items!.slice(i, i + this.columns));
            }
            return rows;
        
    }

    navigateToItem(id: number): void {
        this.router.navigate(['/homeOwner/myHomes', id]); 
    }
}
