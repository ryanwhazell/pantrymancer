import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { apiErrorInterceptor } from './api-error.interceptor';
import { ApiErrorService } from './api-error.service';

describe('apiErrorInterceptor', () => {
  let http: HttpTestingController;
  let apiError: ApiErrorService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([apiErrorInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    http = TestBed.inject(HttpTestingController);
    apiError = TestBed.inject(ApiErrorService);
  });

  afterEach(() => http.verify());

  /** Sends a request, answers it with `status`, and returns the status the caller saw. */
  function requestFailingWith(status: number): number | undefined {
    let seenByCaller: number | undefined;
    TestBed.inject(HttpClient)
      .get('/api/test')
      .subscribe({ error: (err) => (seenByCaller = err.status) });
    http.expectOne('/api/test').flush(null, { status, statusText: 'Failed' });
    return seenByCaller;
  }

  it.each([0, 500, 503])('shows a message on status %i and passes the error on', (status) => {
    expect(requestFailingWith(status)).toBe(status);
    expect(apiError.message()).toContain('Something went wrong');
  });

  it.each([400, 404])('leaves status %i to the calling page', (status) => {
    expect(requestFailingWith(status)).toBe(status);
    expect(apiError.message()).toBeNull();
  });

  it('clears the old message when a new request starts', () => {
    requestFailingWith(500);

    TestBed.inject(HttpClient).get('/api/test').subscribe();
    expect(apiError.message()).toBeNull();
    http.expectOne('/api/test').flush({});
  });
});
