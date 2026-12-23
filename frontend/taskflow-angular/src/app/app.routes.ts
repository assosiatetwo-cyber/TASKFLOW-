import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login').then((module) => module.Login),
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./features/dashboard/dashboard').then((module) => module.Dashboard),
  },
  {
    path: 'organizations',
    canActivate: [authGuard],
    loadComponent: () => import('./features/organizations/organizations').then((module) => module.Organizations),
  },
  {
    path: 'projects',
    canActivate: [authGuard],
    loadComponent: () => import('./features/projects/projects').then((module) => module.Projects),
  },
  {
    path: 'tasks',
    canActivate: [authGuard],
    loadComponent: () => import('./features/tasks/tasks').then((module) => module.Tasks),
  },
  {
    path: 'kanban',
    canActivate: [authGuard],
    loadComponent: () => import('./features/kanban/kanban').then((module) => module.Kanban),
  },
  {
    path: '**',
    redirectTo: '',
  },
];
