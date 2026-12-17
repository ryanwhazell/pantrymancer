import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { HealthResponse } from './health.model';

/**
 * Talks to the .NET API's health endpoint.
 *
 * `providedIn: 'root'` registers one shared instance with Angular's dependency
 * injection, and `inject(HttpClient)` asks DI for the HTTP client, the same
 * idea as constructor injection in the C# API.
 *
 * The URL is relative ("/api/..."). During `ng serve`, proxy.conf.json forwards
 * /api calls to http://localhost:5080, so the browser never makes a
 * cross-origin request and the API needs no CORS setup.
 */
@Injectable({ providedIn: 'root' })
export class HealthService {
  private readonly http = inject(HttpClient);

  getHealth(): Observable<HealthResponse> {
    return this.http.get<HealthResponse>('/api/health');
  }
}
