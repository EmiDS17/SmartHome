import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CatalogRoutingModule } from './catalog-routing.module';
import { CatalogPageComponent } from './catalog-page/catalog-page.component';
import { DeviceCardGalleryComponent } from "../../business-components/device-card-gallery/device-card-gallery.component";
import { DeviceCardGalleryFiltersComponent } from "../../business-components/device-card-gallery-filters/device-card-gallery-filters.component";
import { TablePaginationComponent } from "../../components/table-pagination/table-pagination.component";
import { ErrorModalComponent } from "../../components/error-modal/error-modal.component";
import {FormsModule} from "@angular/forms";
import { SuccessModalComponent } from "../../components/success-modal/success-modal.component";



@NgModule({
  declarations: [
    CatalogPageComponent
  ],
    imports: [
    CommonModule,
    CatalogRoutingModule,
    DeviceCardGalleryComponent,
    DeviceCardGalleryFiltersComponent,
    TablePaginationComponent,
    ErrorModalComponent,
    FormsModule,
    SuccessModalComponent
]
})
export class CatalogModule { }
