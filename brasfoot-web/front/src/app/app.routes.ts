import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/menu/menu.component').then((m) => m.MenuComponent)
  },
  {
    path: 'pre-jogo/:id',
    loadComponent: () =>
      import('./pages/pre-jogo/pre-jogo.component').then((m) => m.PreJogoComponent)
  },
  { path: '**', redirectTo: '' }
];
