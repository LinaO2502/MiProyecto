import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { VisitaComponent } from './Visitas/visita.component';

const routes: Routes = [
  { path: 'registrar-visita', component: VisitaComponent },
  { path: '', redirectTo: '/registrar-visita', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
