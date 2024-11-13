import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-main-nav',
  templateUrl: './main-nav.component.html',
  styleUrl: './main-nav.component.css',
})
export class MainNavComponent {
  constructor(private router: Router) {}

  navigateToLogin = () => {
    this.router.navigate(['login']);
    console.log('Navigating to login');
  } 

  navigateToRegister = () => {
    this.router.navigate(['register']);
    console.log('Navigating to register');
  }
}
