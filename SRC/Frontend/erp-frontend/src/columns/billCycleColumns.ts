// billCycleColumns.ts
import { TableColumn } from "@/interfaces/table";
import { BillCycleRow } from "@/interfaces/billCycle";

export const billCycleColumns: TableColumn<BillCycleRow>[] = [
  { key: "dwbNo", header: "Dwbno" },
  { key: "docketDate", header: "Docket Date" },
  { key: "customerCode", header: "Customer Code" },
  { key: "customerName", header: "Customer Name" },
  { key: "billingBranch", header: "Billing Branch" },
  { key: "origin", header: "Origin" },
  { key: "destination", header: "Destination" },
  { key: "deliveryDate", header: "Delivery Date" },

  {
    key: "deliveryDays",
    header: "Days",
    align: "right",
  },
  {
    key: "deliveryAvg",
    header: "Avg",
    align: "right",
  },

  { key: "podSendDate", header: "Pod Send" },
  { key: "podReceiveDate", header: "Pod Receive" },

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
  { key: "billSubmitDate", header: "Bill Submit" },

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

  { key: "paymentReceiveDate", header: "Payment Receive" },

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
