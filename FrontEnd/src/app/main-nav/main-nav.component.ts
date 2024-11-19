import { ChangeDetectorRef, Component } from '@angular/core';
import { Router } from '@angular/router';
import { SessionService } from '../../backend/services/session/session.service';
import ui from 'beercss';

@Component({
  selector: 'app-main-nav',
  templateUrl: './main-nav.component.html',
  styleUrl: './main-nav.component.css',
})
export class MainNavComponent {
  constructor(private _router: Router,
    public sessionService: SessionService,
    private cd: ChangeDetectorRef
  ) {
    document.body.classList.remove('dark');
  }

  navigateToLogin = () => {
    this._router.navigate(['login']);
    console.log('Navigating to login');
  } 

  navigateToRegister = () => {
    this._router.navigate(['register']);
    console.log('Navigating to register');
  }

  onLogout = () => {
    this.sessionService.logout();
    this.cd.detectChanges();

    this.navigateToLogin();
  }
}
