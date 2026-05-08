import { TableColumn } from "@/interfaces/table";

export interface PackagingTransferInRow {
  UID: string;
  Request_No: string;
  Challan_No: string;
  OUT_DATE: string;
  Part_Name: string;
  FROM_CUSTOMER: string;
  TO_CUSTOMER: string;
  GrnNumber?: string;
  GrnDate?: string;
}

export const packagingTransferInColumns: TableColumn<PackagingTransferInRow>[] =
  [
    { key: "Request_No", header: "Request No", align: "center" },
    { key: "Challan_No", header: "Challan/Invoice No", align: "center" },
    { key: "OUT_DATE", header: "Out Date", align: "center" },
    { key: "Part_Name", header: "Part Name", align: "left" },
    { key: "FROM_CUSTOMER", header: "From Customer", align: "left" },
    { key: "TO_CUSTOMER", header: "To Customer", align: "left" },
  ];
