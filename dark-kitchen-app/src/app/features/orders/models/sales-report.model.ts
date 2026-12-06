export interface SalesClient {
  clientName: string;
  total: number;
}

export interface SalesPeriod {
  period: string;
  clients: SalesClient[];
  periodTotal: number;
}

export interface SalesReport {
  periods: SalesPeriod[];
  generalTotal: number;
}