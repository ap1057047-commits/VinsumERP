// billItemColumns.ts
import { TableColumn } from "@/interfaces/table";
import { PaymentItem } from "@/interfaces/billPrint";

export const paymentColumns: TableColumn<PaymentItem>[] = [
  {
    key: "mR_Branch",
    header: "MR Branch",
  },
  {
    key: "mR_No_",
    header: "MR No.",
  },
  {
    key: "mR_Date",
    header: "MR Date",
  },
  {
    key: "adjustment_Date",
    header: "Adjustment Date",
  },
  {
    key: "invoice_Amount",
    header: "Invoice Amount",
  },
  {
    key: "adjustment_Amount",
    header: "Adjustment Amount",
  },
  {
    key: "total_Deduction",
    header: "Total Deduction",
  },
  {
    key: "vcH_No_",
    header: "VCH No.",
  },
  {
    key: "vcH_Date",
    header: "VCH Date",
  }
];
