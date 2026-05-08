export interface InvoiceItem {
  lrNo: string;
  date: string;
  box: number;
  description: string;
  vehicleNo: string;
  vehicleType: string;
  rate: number;
  freight: number;
  dwbChg: number;
  collHalting: number;
  delHalting: number;
  amount: number;
}
