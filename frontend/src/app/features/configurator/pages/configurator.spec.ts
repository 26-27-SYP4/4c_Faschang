import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { Configurator } from './configurator';
import { CatalogCategory } from '../models/catalog';

const categories: CatalogCategory[] = [
  {
    id: 'body',
    name: 'Grundkorpus',
    required: true,
    options: [
      { id: 'B1', name: 'Korpus A' },
      { id: 'B2', name: 'Korpus B' },
    ],
  },
  {
    id: 'sides',
    name: 'Seitenwände',
    required: false,
    options: [
      { id: 'S1', name: 'Wand A' },
      { id: 'S2', name: 'Wand B' },
    ],
  },
  {
    id: 'roof',
    name: 'Dach',
    required: true,
    options: [
      { id: 'D1', name: 'Dach A' },
      { id: 'D2', name: 'Dach B' },
    ],
  },
  { id: 'extras', name: 'Zubehör', required: false, options: [{ id: 'Z1', name: 'Zubehör A' }] },
];

describe('Configurator', () => {
  let fixture: ComponentFixture<Configurator>;
  let http: HttpTestingController;
  let page: HTMLElement;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [Configurator],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(Configurator);
    page = fixture.nativeElement;
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  it('passes each category its own options in API order', () => {
    expect(page.querySelector('[role=status]')?.textContent).toContain('wird geladen');
    http.expectOne('/api/catalog').flush({ categories });
    fixture.detectChanges();

    const sections = fixture.debugElement.queryAll(By.css('section'));
    expect(sections).toHaveLength(4);
    expect(page.textContent).toContain('7 Optionen');
    sections.forEach((section, index) => {
      expect(section.nativeElement.querySelector('h3').textContent).toBe(categories[index].name);
      expect(section.nativeElement.textContent).toContain(
        categories[index].required ? 'Pflicht' : 'Optional',
      );
      const list = section.query(By.css('app-option-list'));
      expect(list.componentInstance.options()).toEqual(categories[index].options);
      for (const option of categories[index].options) {
        expect(list.nativeElement.textContent).toContain(option.name);
      }
    });
  });

  it('keeps an empty roof visible without controls', () => {
    http.expectOne('/api/catalog').flush({
      categories: categories.map((category) =>
        category.id === 'roof' ? { ...category, options: [] } : category,
      ),
    });
    fixture.detectChanges();

    const roof = page.querySelectorAll('section')[2];
    expect(page.textContent).toContain('5 Optionen');
    expect(roof.textContent).toContain('Dach');
    expect(roof.textContent).toContain('Keine Optionen verfügbar');
    expect(roof.querySelector('app-option-list, button, input, select, a, [tabindex]')).toBeNull();
    expect(page.querySelectorAll('app-option-list')).toHaveLength(3);
  });

  it('retries after a loading error', () => {
    http.expectOne('/api/catalog').flush(null, { status: 503, statusText: 'Service Unavailable' });
    fixture.detectChanges();
    expect(page.querySelector('[role=alert]')?.textContent).toContain('nicht geladen');
    expect(page.textContent).not.toContain('keine Kategorien');
    expect(page.querySelector('section')).toBeNull();

    page.querySelector('button')!.click();
    fixture.detectChanges();
    expect(page.querySelector('button')).toBeNull();
    expect(page.querySelector('[role=status]')).toBeTruthy();
    http.expectOne('/api/catalog').flush({ categories });
    fixture.detectChanges();
    expect(page.querySelector('[role=alert]')).toBeNull();
    expect(page.querySelectorAll('section')).toHaveLength(4);
  });
});
