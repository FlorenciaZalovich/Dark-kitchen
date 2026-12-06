export interface AddressRequest {
  street: string;
  doorNumber: string;
  apartment: string;
}

export interface OrderProductRequest {
  productId: number;
  quantity: number;
}

export interface OrderRequest {
  deliveryTypeId: number;
  address: AddressRequest;
  products: OrderProductRequest[];
}
