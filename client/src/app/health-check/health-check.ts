import { DatePipe } from '@angular/common';
import { Component, OnInit, VERSION, inject, signal } from '@angular/core';
import { HealthService } from '../core/health.service';
import { HealthResponse } from '../core/health.model';

/**
 * Test page proving the whole stack works:
 * Angular (this page) -> ASP.NET Core API -> EF Core -> SQLite.
 *
 * State is held in signals; the template re-renders when they change.
 */
@Component({
  selector: 'app-health-check',
  imports: [DatePipe],
  templateUrl: './health-check.html',
  styleUrl: './health-check.css',
})
export class HealthCheck implements OnInit {
  private readonly healthService = inject(HealthService);

  protected readonly angularVersion = VERSION.full;
  protected readonly loading = signal(false);
  protected readonly health = signal<HealthResponse | null>(null);
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.refresh();
  }

  refresh(): void {
    this.loading.set(true);
    this.error.set(null);

    this.healthService.getHealth().subscribe({
      next: (response) => {
        this.health.set(response);
        this.loading.set(false);
      },
      error: (err) => {
        this.health.set(null);
        this.error.set(
          `Could not reach the API (${err.status || 'network error'}). Is it running on http://localhost:5080?`,
        );
        this.loading.set(false);
      },
    });
  }
}
