import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

/** Root component: just a shell that renders whichever page the router picks. */
@Component({
  imports: [RouterOutlet],
  selector: 'app-root',
  templateUrl: './app.html',
})
export class App {}
