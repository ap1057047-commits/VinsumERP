export interface BillCycleRow {
  dwbNo: string;
  docketDate: string;
  customerCode: string;
  customerName: string;
  billingBranch: string;
  origin: string;
  destination: string;
  deliveryDate: string;
  deliveryDays: number;
  deliveryAvg: number;
  podSendDate: string;
  podReceiveDate: string;
  podDays: number;
  podAvg: number;
  billDate: string;
  billSubmitDate: string;
  billDays: number;
  billAvg: number;
  paymentReceiveDate: string;
  totalDaysTillSubmission: number;
  paymentDays: number;
  paymentAvg: number;
}
