import { Component } from '@angular/core';

@Component({
  selector: 'app-home-display',
  templateUrl: './home-display.component.html',
  styles: ``
})
export class HomeDisplayComponent {
  homes?: { name: string; addressStreet: string }[] | null = [{name:"hola",addressStreet:"hola"},{name:"hola",addressStreet:"hola"},{name:"hola",addressStreet:"hola"},{name:"hola",addressStreet:"hola"}];
  cantColumns: number = 4;
  
}
