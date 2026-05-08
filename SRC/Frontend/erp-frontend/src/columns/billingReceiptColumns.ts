import { TableColumn } from "@/interfaces/table";

export const billingReceiptColumns: TableColumn<any>[] = [
  { key: "branch", header: "Invoice Branch" },
  { key: "groupinvnumber", header: "Invoice Number" },
  { key: "branchinvnumber", header: "Old Bill Number" },
  { key: "InvoiceDate", header: "Invoice Date" },
  { key: "customercode", header: "Customer Code" },
  { key: "CUSTOMERNAME", header: "Customer Name" },
  { key: "BillAmount", header: "Invoice Amount", align: "right" },
  { key: "tax1", header: "Service Tax", align: "right" },
  { key: "tax2", header: "KK Cess", align: "right" },
  { key: "tax3", header: "SB Cess", align: "right" },
  { key: "totalamount", header: "Grand Total", align: "right" },
  { key: "Submission_Date", header: "Submission Date" },
  { key: "Status", header: "Payment Status" },
];
