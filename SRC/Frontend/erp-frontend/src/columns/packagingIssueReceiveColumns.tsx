import { TableColumn } from "@/interfaces/table";

export interface PackagingIssueReceiveRow {
  DWBNO: string;
  DWB_DATE: string;
  QTY: number;
  CNEE_DETAIL: string;
  BRANCH_NAME: string;
  Product_Detail: string;
}

export const packagingIssueReceiveColumns: TableColumn<PackagingIssueReceiveRow>[] =
  [
    { key: "DWBNO", header: "Invoice No", align: "center" },
    { key: "DWB_DATE", header: "Invoice Date", align: "center" },
    { key: "QTY", header: "Quantity", align: "center" },
    { key: "Product_Detail", header: "Product Detail", align: "left" },
    { key: "BRANCH_NAME", header: "Location", align: "center" },
    { key: "CNEE_DETAIL", header: "Customer", align: "left" },
  ];

export interface ProductDetailRow {
  Product_Type: string;
  Product_Desc: string;
  Quantity: number;
  LBH: string;
}

export const productDetailColumns: TableColumn<ProductDetailRow>[] = [
  { key: "Product_Type", header: "Product Type", align: "left" },
  { key: "Product_Desc", header: "Product Desc.", align: "left" },
  { key: "Quantity", header: "Quantity", align: "center" },
  { key: "LBH", header: "L * B * H", align: "center" },
];
