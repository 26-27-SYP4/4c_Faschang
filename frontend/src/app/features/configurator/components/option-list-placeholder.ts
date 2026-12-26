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
      margin: 0;
      list-style: none;
    }
    li {
      padding: 0.8rem 0;
      border-top: 1px solid #e6e5dc;
    }
  `,
})
export class OptionListPlaceholder {
  readonly options = input.required<CatalogOption[]>();
}
