import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { CatalogService } from './catalog-service';

describe('CatalogService', () => {
  let http: HttpTestingController;
  let service: CatalogService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    service = TestBed.inject(CatalogService);
  });

  afterEach(() => http.verify());

  it('returns the catalog from the API', async () => {
    const catalog = { categories: [{ id: 'roof', name: 'Dach', required: true, options: [] }] };
    const response = firstValueFrom(service.loadCatalog());
    http.expectOne({ method: 'GET', url: '/api/catalog' }).flush(catalog);
    expect(await response).toEqual(catalog);
  });

  it('propagates a missing catalog source', async () => {
    const response = firstValueFrom(service.loadCatalog());
    http.expectOne('/api/catalog').flush(null, { status: 503, statusText: 'Service Unavailable' });
    await expect(response).rejects.toMatchObject({ status: 503 });
  });
});
