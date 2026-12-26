export interface Catalog {
  categories: CatalogCategory[];
}

export interface CatalogCategory {
  id: string;
  name: string;
  required: boolean;
  options: CatalogOption[];
}

export interface CatalogOption {
  id: string;
  name: string;
}
