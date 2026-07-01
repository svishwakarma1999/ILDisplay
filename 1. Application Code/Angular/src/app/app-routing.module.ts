import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from './components/login/login.component';
import { NotFoundComponent } from './components/not-found/not-found.component';
import { LGDTModule } from './modules/lgdt/lgdt.module';
import { AuthGuard } from './gurads/auth.guard';
// import { LoginTestComponent } from './components/login/loginTest.component';


const routes: Routes = [

  { path: '', redirectTo: '/validate', pathMatch: 'full' },
  { path: 'validate', component: LoginComponent },
  // { path: 'validate', component: LoginTestComponent },
  {
    path: 'LG',
     loadChildren: ()=> import('./modules/lgdt/lgdt.module').then((m) => m.LGDTModule),
  },




  { path: '**', component: NotFoundComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
