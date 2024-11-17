import {NgModule} from '@angular/core';
import {RouterModule, Routes} from "@angular/router";
import {CommonModule} from '@angular/common';


const routes: Routes = [
    {
        path: 'createHome',
        loadChildren: () => import('./create-home/create-home.module').then(m => m.CreateHomeModule)
    },
    {
        path: 'myHomes',
        loadChildren: () => import('./my-homes/my-homes.module').then(m => m.MyHomesModule)
    }
];

@NgModule({
    declarations: [],
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule]
})
export class HomeOwnerRoutingModule {
}
