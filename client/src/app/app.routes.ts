import { Routes } from '@angular/router';
import { HealthCheck } from './health-check/health-check';

export const routes: Routes = [
  { path: '', component: HealthCheck, title: 'Pantrymancer | Stack check' },
  { path: '**', redirectTo: '' },
];
