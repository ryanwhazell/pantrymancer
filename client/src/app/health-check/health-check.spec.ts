import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { HealthCheck } from './health-check';
import { HealthResponse } from '../core/health.model';

describe('HealthCheck', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HealthCheck],
      // Real HttpClient, but requests go to a fake backend we control.
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('shows API and database details when the API is healthy', async () => {
    const fixture = TestBed.createComponent(HealthCheck);
    fixture.detectChanges();

    const response: HealthResponse = {
      status: 'Healthy',
      serverTimeUtc: '2026-01-01T00:00:00Z',
      dotnetVersion: '.NET 10.0.0',
      environment: 'Development',
      database: {
        canConnect: true,
        provider: 'Microsoft.EntityFrameworkCore.Sqlite',
        appliedMigrations: ['InitialCreate'],
        counts: { cuisines: 8, ingredients: 21, dishes: 7, dishComponents: 35, pantryItems: 0 },
        error: null,
      },
    };
    http.expectOne('/api/health').flush(response);
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('.NET 10.0.0');
    expect(text).toContain('Microsoft.EntityFrameworkCore.Sqlite');
  });

  it('shows a helpful message when the API is down', async () => {
    const fixture = TestBed.createComponent(HealthCheck);
    fixture.detectChanges();

    http.expectOne('/api/health').flush(null, { status: 0, statusText: 'Unknown Error' });
    await fixture.whenStable();

    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Could not reach the API');
  });
});
