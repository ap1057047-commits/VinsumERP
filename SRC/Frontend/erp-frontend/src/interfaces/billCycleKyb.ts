export interface BillCycleKybRow {
  dwbNo: string;
  docketDate: string;
  customerCode: string;
  customerName: string;
  billingBranch: string;
  origin: string;
  destination: string;
  deliveryDate: string;
  days: number;
  avg: number;
  podSend: string;
  podReceive: string;
  podDays: number;
  podAvg: number;
  billDate: string;
  billSubmit: string;
  billDays: number;
  billAvg: number;
  paymentReceive: string;
  totalDaysTillSubmission: number;
  paymentDays: number;
  paymentAvg: number;
}
