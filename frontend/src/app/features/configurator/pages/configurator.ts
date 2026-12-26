import { Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Catalog } from '../models/catalog';
import { CatalogService } from '../services/catalog-service';
import { OptionListPlaceholder } from '../components/option-list-placeholder';

@Component({
  selector: 'app-configurator',
  imports: [OptionListPlaceholder],
  templateUrl: './configurator.html',
  styleUrl: './configurator.css',
})
export class Configurator {
  private readonly service = inject(CatalogService);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly catalog = signal<Catalog | 'loading' | 'error'>('loading');
  protected readonly optionCount = computed(() => {
    const catalog = this.catalog();
    return typeof catalog === 'string'
      ? 0
      : catalog.categories.reduce((total, category) => total + category.options.length, 0);
  });

  constructor() {
    this.loadCatalog();
  }

  protected loadCatalog(): void {
    this.catalog.set('loading');
    this.service
      .loadCatalog()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (catalog) => this.catalog.set(catalog),
        error: () => this.catalog.set('error'),
      });
  }
}
