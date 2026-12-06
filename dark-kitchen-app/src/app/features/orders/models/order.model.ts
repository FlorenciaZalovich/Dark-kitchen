import { OrderStatus } from "./order-status.enum";

export interface OrderProduct {
  productName: string;
  quantity: number;
  price: number;
  promotionApplied: string | null;
  discountPercentage: number | null;
}

export interface DispatcherOrderProduct {
  code: string;
  name: string;
  quantity: number;
  price: number;
}

export interface OrderAddress {
  street: string;
  doorNumber: string;
  apartment: string;
}

export interface Order {
  id: number;
  orderNumber: number;
  clientId: number;
  clientName: string;
  clientSurname: string;
  clientEmail: string;
  clientPhone: string;
  date: string;
  status: OrderStatus;
  deliveryType: string;
  shippingCost: number;
  subtotal: number;
  total: number;
  productCount: number;
  address: OrderAddress;
  products: OrderProduct[] | DispatcherOrderProduct[];
}

export interface OrderDetail {
  id: number;
  orderNumber: number;
  clientId: number;
  clientName: string;
  clientSurname: string;
  clientEmail: string;
  clientPhone: string;
  date: string;
  status: OrderStatus;
  deliveryType: string;
  shippingCost: number;
  subtotal: number;
  total: number;
  address: OrderAddress;
  products: OrderProduct[];
}

export interface CreateOrderResponse {
  clientId: number;
  orderNumber: number;
  subtotal: number;
  shippingCost: number;
  discountApplied: number;
  total: number;
}
