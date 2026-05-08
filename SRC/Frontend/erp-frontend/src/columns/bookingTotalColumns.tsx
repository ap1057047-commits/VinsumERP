import { TableColumn } from "@/interfaces/table";

export interface BookingTotalRow {
  Company: string;
  Docket_Count: number;
  Booking_Amount: number;
}

const formatAmount = (value: any): string => {
  if (value === null || value === undefined || value === "") return "0.00";
  const num = typeof value === "number" ? value : parseFloat(value);
  return isNaN(num) ? "0.00" : num.toFixed(2);
};

export const bookingTotalColumns: TableColumn<BookingTotalRow>[] = [
  { key: "Company", header: "Company", align: "center" },
  {
    key: "Docket_Count",
    header: "Total Docket No",
    align: "right",
  },
  {
    key: "Booking_Amount",
    header: "Total Booking Amount",
    align: "right",
    // render: (row) => formatAmount(row.Booking_Amount),
  },
];
