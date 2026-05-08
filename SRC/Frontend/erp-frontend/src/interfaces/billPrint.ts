export interface BillItem {
  docket_No_: string;
  book_Date: string;
  from: string;
  to: string;
  mode: string;
  weight: number;
  rate: number;
  freight: number;
  sub_Total: number;
  hamali: number;
  fuel_Ch_: number;
  coll_Ch_: number;
  del_Ch_: number;
  dkt_Ch_: number;
  misc_Ch_: number;
  w_H_Ch_: number;
  rov: number;
  foD_COD: number;
}

export interface BillHeaderInfo {
  billNo?: string;
  billDate?: string;
  billBranch?: string;
  customerName?: string;
  customerCode?: string;
  address?: string;
  city?: string;
  totalAmount?: number;
  stax?: number;
  sbtax?: number;
  kktax?: number;
  billAmount?: number;
}

export interface PaymentItem {
  mR_Branch: string;
  mR_No_: string;
  mR_Date: string;
  adjustment_Date: string;
  invoice_Amount: number;
  adjustment_Amount: number;
  total_Deduction: number;
  vcH_No_: string;
  vcH_Date: string;
}
