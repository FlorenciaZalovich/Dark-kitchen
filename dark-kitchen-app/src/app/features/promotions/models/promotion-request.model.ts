export interface PromotionRequest {
  name: string;
  dateFrom: string;
  dateTo: string;
  discountPercentage: number;
  productIds: number[];
}
