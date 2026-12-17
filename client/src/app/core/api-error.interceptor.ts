import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { ApiErrorService } from './api-error.service';

/**
 * Runs around every HttpClient request, like middleware in the ASP.NET pipeline.
 *
 * Shows the banner when the API itself fails: no response (status 0) or a 5xx.
 * A 4xx means the API is working but refused this request (say, a form with a
 * missing name), so the page that sent it should explain what to fix.
 */
export const apiErrorInterceptor: HttpInterceptorFn = (req, next) => {
  const apiError = inject(ApiErrorService);

  // A new attempt makes the old message out of date.
  apiError.clear();

  return next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status === 0 || err.status >= 500) {
        apiError.show('Something went wrong talking to the server. Please try again.');
      }
      // Pass the error on, so the calling page can still react to it.
      return throwError(() => err);
    }),
  );
};
