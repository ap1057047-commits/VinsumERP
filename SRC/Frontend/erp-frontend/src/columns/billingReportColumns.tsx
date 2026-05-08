import { TableColumn } from "@/interfaces/table";

export interface BillingReportRow {
  Bill_No: string;
  COMPANY: string;
  BILL_TYPE: string;
  Bill_Date: string;
  CUSTOMER_NAME: string;
  BL_AMT_WTHOUT_GST: number;
  GSTAMT: number;
  Bill_AMT_WTH_GST: number;
  CreditNote_Date: string | null;
  CreditNote_Deduction: number;
  MR_AMOUNT: number;
  BILLING_AMT: number;
}

const formatAmount = (value: any): string => {
  if (value === null || value === undefined || value === "") return "0.00";
  const num = typeof value === "number" ? value : parseFloat(value);
  return isNaN(num) ? "0.00" : num.toFixed(2);
};

export const billingReportColumns: TableColumn<BillingReportRow>[] = [
  { key: "Bill_No", header: "Invoice Number", align: "center" },
  { key: "COMPANY", header: "Company", align: "center" },
  { key: "BILL_TYPE", header: "Bill Type", align: "center" },
  { key: "Bill_Date", header: "Invoice Date", align: "center" },
  { key: "CUSTOMER_NAME", header: "Customer Name", align: "center" },
  {
    key: "BL_AMT_WTHOUT_GST",
    header: "Invoice Amount",
    align: "right",
  },
  {
    key: "GSTAMT",
    header: "GST Amount",
    align: "right",
  },
  {
    key: "Bill_AMT_WTH_GST",
    header: "Invoice Amount_GST",
    align: "right",
  },
  { key: "CreditNote_Date", header: "CR_Note Date", align: "center" },
  {
    key: "CreditNote_Deduction",
    header: "CR_Note Amount",
    align: "right",
  },
  {
    key: "MR_AMOUNT",
    header: "MR Amount",
    align: "right",
  },
  {
    key: "BILLING_AMT",
    header: "Billing Amount",
    align: "right",
  },
];
