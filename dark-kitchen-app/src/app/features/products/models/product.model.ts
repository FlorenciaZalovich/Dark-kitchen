export interface Product {
  id: number;
  code: string;
  name: string;
  description: string;
  price: number;
  commercialLine: string;
  category: string;
  photos: string[];
  isActive: boolean;
}
