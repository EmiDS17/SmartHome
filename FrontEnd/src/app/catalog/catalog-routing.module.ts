import { NgModule } from '@angular/core';
import { CatalogPageComponent } from './catalog-page/catalog-page.component';
import { RouterModule } from '@angular/router';

const routes = [
  {
    path: '',
    component: CatalogPageComponent
  }
];

@NgModule({
  declarations: [],
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CatalogRoutingModule { }
