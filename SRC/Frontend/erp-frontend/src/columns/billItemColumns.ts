// billItemColumns.ts
import { TableColumn } from "@/interfaces/table";
import { BillItem } from "@/interfaces/billPrint";

export const billItemColumns: TableColumn<BillItem>[] = [
  {
    key: "docket_No_",
    header: "Docket No.",
  },
  {
    key: "book_Date",
    header: "Book Date",
  },
  {
    key: "from",
    header: "From",
  },
  {
    key: "to",
    header: "To",
  },
  {
    key: "mode",
    header: "Mode",
  },
  {
    key: "weight",
    header: "Weight",
  },
  {
    key: "rate",
    header: "Rate",
  },
  {
    key: "freight",
    header: "Freight",
  },
  {
    key: "rov",
    header: "ROV",
  },
  {
    key: "foD_COD",
    header: "FOD/COD",
  },
  {
    key: "fuel_Ch_",
    header: "Fuel Ch.",
  },
  {
    key: "coll_Ch_",
    header: "Coll. ch.",
  },
  {
    key: "del_Ch_",
    header: "Del. ch.",
  },
  {
    key: "hamali",
    header: "Hamali",
  },
  {
    key: "dkt_Ch_",
    header: "Dkt. Ch.",
  },
  {
    key: "misc_Ch_",
    header: "Misc Ch.",
  },
  {
    key: "w_H_Ch_",
    header: "W/H Ch.",
  },
  {
    key: "sub_Total",
    header: "Sub Total"
  },
];
