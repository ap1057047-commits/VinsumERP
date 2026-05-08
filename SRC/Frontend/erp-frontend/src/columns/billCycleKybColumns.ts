// billCycleKybColumns.ts
import { TableColumn } from "@/interfaces/table";
import { BillCycleKybRow } from "@/interfaces/billCycleKyb";

export const billCycleKybColumns: TableColumn<BillCycleKybRow>[] = [
  { key: "dwbNo", header: "Dwbno" },
  { key: "docketDate", header: "Docket Date" },
  { key: "customerCode", header: "Customer Code" },
  { key: "customerName", header: "Customer Name" },
  { key: "billingBranch", header: "Billing Branch" },
  { key: "origin", header: "Origin" },
  { key: "destination", header: "Destination" },
  { key: "deliveryDate", header: "Delivery Date" },

  {
    key: "days",
    header: "Days",
    align: "right",
  },
  {
    key: "avg",
    header: "Avg",
    align: "right",
  },

  { key: "podSend", header: "Pod Send" },
  { key: "podReceive", header: "Pod Receive" },

  {
    key: "podDays",
    header: "Days1",
    align: "right",
  },
  {
    key: "podAvg",
    header: "Avg1",
    align: "right",
  },

  { key: "billDate", header: "Bill Date" },
  { key: "billSubmit", header: "Bill Submit" },

  {
    key: "billDays",
    header: "Days2",
    align: "right",
  },
  {
    key: "billAvg",
    header: "Avg2",
    align: "right",
  },

  { key: "paymentReceive", header: "Payment Receive" },

  {
    key: "totalDaysTillSubmission",
    header: "Total days till bill submission",
    align: "right",
  },
  {
    key: "paymentDays",
    header: "Days (Bill submit - Payment receive)",
    align: "right",
  },
  {
    key: "paymentAvg",
    header: "Avg3",
    align: "right",
  },
];
