import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';
import { ApiErrorService } from './core/api-error.service';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter(routes)],
    }).compileComponents();
  });

  async function renderAt(url: string) {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl(url);
    await fixture.whenStable();
    return { fixture, element: fixture.nativeElement as HTMLElement };
  }

  it('shows a nav link for each main page', async () => {
    const { element } = await renderAt('/pantry');

    const links = [...element.querySelectorAll('nav a')].map((a) => [
      a.textContent?.trim(),
      a.getAttribute('href'),
    ]);
    expect(links).toEqual([
      ['Pantry', '/pantry'],
      ['What can I make', '/what-can-i-make'],
      ['Dishes', '/dishes'],
      ['Catalog', '/catalog'],
    ]);
  });

  it.each([
    ['/pantry', 'Pantry'],
    ['/what-can-i-make', 'What can I make'],
    ['/dishes', 'Dishes'],
    ['/catalog', 'Catalog'],
  ])('%s opens its page and marks only its own link as current', async (url, name) => {
    const { element } = await renderAt(url);

    expect(element.querySelector('main h1')?.textContent).toBe(name);
    const current = [...element.querySelectorAll('nav a[aria-current="page"]')];
    expect(current.map((a) => a.textContent?.trim())).toEqual([name]);
  });

  it.each(['/', '/no-such-page', '/dishes/no-such-page'])('redirects %s to Pantry', async (url) => {
    await renderAt(url);

    expect(TestBed.inject(Router).url).toBe('/pantry');
  });

  it('shows an API error until it is dismissed', async () => {
    const { fixture, element } = await renderAt('/pantry');
    expect(element.querySelector('[role="alert"]')).toBeNull();

    TestBed.inject(ApiErrorService).show('It broke');
    await fixture.whenStable();
    expect(element.querySelector('[role="alert"]')?.textContent).toContain('It broke');

    element.querySelector<HTMLButtonElement>('[role="alert"] button')?.click();
    await fixture.whenStable();
    expect(element.querySelector('[role="alert"]')).toBeNull();
  });
});
