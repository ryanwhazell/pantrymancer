import { Injectable, signal } from '@angular/core';

/**
 * Holds the current API error message, or null when there isn't one.
 * The interceptor writes to it and the root component shows it.
 */
@Injectable({ providedIn: 'root' })
export class ApiErrorService {
  private readonly current = signal<string | null>(null);

  readonly message = this.current.asReadonly();

  show(message: string): void {
    this.current.set(message);
  }

  clear(): void {
    this.current.set(null);
  }
}
