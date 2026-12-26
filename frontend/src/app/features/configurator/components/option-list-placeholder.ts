import { Component, input } from '@angular/core';
import { CatalogOption } from '../models/catalog';

// Bis #45 die Optionsliste liefert, bleibt die Übergabe je Kategorie sichtbar und testbar.
@Component({
  selector: 'app-option-list',
  template: `
    <ul>
      @for (option of options(); track option.id) {
        <li>{{ option.name }}</li>
      }
    </ul>
  `,
  styles: `
    ul {
      padding: 0;
      margin: 1rem 0 0;
      display: grid;
      grid-template-columns: repeat(2, minmax(0, 1fr));
      gap: 0.65rem;
      list-style: none;
    }
    li {
      padding: 0.85rem 1rem;
      background: #f1efe9;
      border-radius: 0.5rem;
    }
  `,
})
export class OptionListPlaceholder {
  readonly options = input.required<CatalogOption[]>();
}
