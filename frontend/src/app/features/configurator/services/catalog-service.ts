import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Catalog } from '../models/catalog';

@Injectable({ providedIn: 'root' })
export class CatalogService {
  private readonly http = inject(HttpClient);

  loadCatalog() {
    return this.http.get<Catalog>('/api/catalog');
  }
}
