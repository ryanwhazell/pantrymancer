import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ApiErrorService } from './core/api-error.service';

/** Root component: the nav and error banner, around whichever page the router picks. */
@Component({
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly apiError = inject(ApiErrorService);

  protected readonly navLinks = [
    { path: '/pantry', label: 'Pantry' },
    { path: '/what-can-i-make', label: 'What can I make' },
    { path: '/dishes', label: 'Dishes' },
    { path: '/catalog', label: 'Catalog' },
  ];
}
