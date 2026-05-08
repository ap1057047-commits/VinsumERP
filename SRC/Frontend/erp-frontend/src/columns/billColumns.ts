// billColumns.ts
import { BillRow } from "@/interfaces/bill";
import { TableColumn } from "@/interfaces/table";

export const billColumns: TableColumn<BillRow>[] = [
  {
    key: "dkt_No",
    header: "Dkt No",
    sortable: true,
    filterable: true,
  },
  {
    key: "dkt_date",
    header: "Dkt Date",
    sortable: true,
  },
  {
    key: "origin",
    header: "Origin",
    filterable: true,
  },
  {
    key: "destination",
    header: "Destination",
    filterable: true,
  },
  {
    key: "cNor_Name",
    header: "CNor Name",
    filterable: true,
  },
  {
    key: "cNee_Name",
    header: "CNee Name",
    filterable: true,
  },
  {
    key: "actualweight",
    header: "Actual Weight",
    sortable: true,
    align: "right",
  },
  {
    key: "chargablE_WEIGHT",
    header: "Chargeable Weight",
    sortable: true,
    align: "right",
  },
];
