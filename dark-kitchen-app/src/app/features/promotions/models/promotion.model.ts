export interface Promotion {
  id: number;
  name: string;
  dateFrom: string;
  dateTo: string;
  discountPercentage: number;
  products: PromotionProduct[];
}

export interface PromotionProduct {
  id: number;
  code: string;
  name: string;
}
