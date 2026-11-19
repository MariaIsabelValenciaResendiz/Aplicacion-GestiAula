import { Routes } from '@angular/router';
import { rolGuard } from './core/guards/rol.guard';
import { Login } from './features/auth/login/login';
import { MenuDirector } from './features/director/menu-director/menu-director';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: Login },
  { path: 'director', component: MenuDirector, canActivate: [rolGuard('Director')] },
  { path: '**', redirectTo: 'login' },
];