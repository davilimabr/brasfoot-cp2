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
  {
    path: 'simulacao/:id',
    loadComponent: () =>
      import('./pages/simulacao/simulacao.component').then((m) => m.SimulacaoComponent)
  },
  {
    path: 'classificacao',
    loadComponent: () =>
      import('./pages/classificacao/classificacao.component').then((m) => m.ClassificacaoComponent)
  },
  { path: '**', redirectTo: '' }
];
