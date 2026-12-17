import { Routes } from '@angular/router';
import { Catalog } from './catalog/catalog';
import { Dishes } from './dishes/dishes';
import { HealthCheck } from './health-check/health-check';
import { Pantry } from './pantry/pantry';
import { WhatCanIMake } from './what-can-i-make/what-can-i-make';

// The router uses the first match, so the '**' catch-all must stay last.
export const routes: Routes = [
  { path: 'pantry', component: Pantry, title: 'Pantrymancer | Pantry' },
  { path: 'what-can-i-make', component: WhatCanIMake, title: 'Pantrymancer | What can I make' },
  { path: 'dishes', component: Dishes, title: 'Pantrymancer | Dishes' },
  { path: 'catalog', component: Catalog, title: 'Pantrymancer | Catalog' },
  // Developer page, reachable by URL only: it isn't in the nav.
  { path: 'status', component: HealthCheck, title: 'Pantrymancer | Stack check' },
  // Everything else, including the bare '/', goes to the pantry.
  { path: '**', redirectTo: 'pantry' },
];
