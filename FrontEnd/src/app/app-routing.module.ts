import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { authGuard } from '../guards/auth.guard';
import { adminGuard } from '../guards/admin.guard';
import { companyOwnerGuard } from '../guards/company-owner.guard';

const routes: Routes = [
  {
    path: 'admin',
    canActivate: [authGuard, adminGuard],
    loadChildren: () => import('./admin/admin.module').then(m => m.AdminModule)
  },
  {
    path: 'homeOwner',
    loadChildren: () => import('./home-owner/home-owner.module').then(m => m.HomeOwnerModule)
  },
  {
    path: 'companyOwner',
    canActivate: [authGuard, companyOwnerGuard],
    loadChildren: () => import('./company-owner/company-owner.module').then(m => m.CompanyOwnerModule)
  },
  {
    path: 'catalog',
    canActivate: [authGuard],
    loadChildren: () => import('./catalog/catalog.module').then(m => m.CatalogModule)
  },
  {
    path: '',
    redirectTo: 'catalog',
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: 'catalog'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
