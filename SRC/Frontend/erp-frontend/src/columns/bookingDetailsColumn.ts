// columns/bookingDetailsColumns.ts
import { TableColumn } from "@/interfaces/table";
import { BookingDetailsRow } from "@/interfaces/bookingDetails";

export const bookingDetailsColumns: TableColumn<BookingDetailsRow>[] = [
  {
    key: "newZone",
    header: "Zone",
    sortable: true,
    filterable: true,
  },
  {
    key: "branchCode",
    header: "Branch",
    sortable: true,
    filterable: true,
  },
  {
    key: "productCode",
    header: "Product",
    sortable: true,
    filterable: true,
  },
  {
    key: "totalDkt",
    header: "Total Dockets",
    sortable: true,
    align: "right",
  },
  {
    key: "totalWt",
    header: "Total Weight",
    sortable: true,
    align: "right",
    render: (value) => Number(value).toFixed(2),
  },
];
