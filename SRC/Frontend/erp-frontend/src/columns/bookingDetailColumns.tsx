import { TableColumn } from "@/interfaces/table";

export interface BookingDetailRow {
  Company: string;
  Docket_No: string;
  Docket_date: string;
  Basis: string;
  Mode: string;
  Booking_Amount: number;
}

const formatAmount = (value: any): string => {
  if (value === null || value === undefined || value === "") return "0.00";
  const num = typeof value === "number" ? value : parseFloat(value);
  return isNaN(num) ? "0.00" : num.toFixed(2);
};

export const bookingDetailColumns: TableColumn<BookingDetailRow>[] = [
  { key: "Company", header: "Company", align: "center" },
  { key: "Docket_No", header: "Docket No", align: "center" },
  { key: "Docket_date", header: "Docket Date", align: "center" },
  { key: "Basis", header: "Basis", align: "center" },
  { key: "Mode", header: "Mode", align: "center" },
  {
    key: "Booking_Amount",
    header: "Booking Amount",
    align: "right",
  },
];
