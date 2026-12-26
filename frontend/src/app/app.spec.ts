import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';

describe('App', () => {
  it('loads the catalog once on the home page', async () => {
    TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter(routes), provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(App);
    const http = TestBed.inject(HttpTestingController);
    await TestBed.inject(Router).navigateByUrl('/');
    fixture.detectChanges();
    http.expectOne({ method: 'GET', url: '/api/catalog' }).flush({ categories: [] });
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Derzeit sind keine Kategorien verfügbar');
    http.verify();
  });
});
