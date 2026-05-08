// awbDocketColumns.ts
import { TableColumn } from "@/interfaces/table";
import { AWBDocket } from "@/interfaces/awb";

export const awbDocketColumns: TableColumn<AWBDocket>[] = [
  { key: "challanNo", header: "Challan No" },
  { key: "date", header: "Date" },
  { key: "mode", header: "Mode" },
  { key: "type", header: "Type" },
  { key: "tcsNo", header: "TCS No" },
  { key: "zone", header: "ZONE" },
  { key: "origin", header: "Origin" },
  { key: "dest", header: "Dest" },
  { key: "awbNo", header: "AWB No" },
  { key: "flightNo", header: "Flight No" },
  { key: "remark", header: "Remark" },
  { key: "status", header: "Status" },
  { key: "dwbNo", header: "DWB No" },
  { key: "dktOrigin", header: "Dkt. Origin" },
  { key: "dktDest", header: "Dkt. Dest" },

  {
    key: "weight",
    header: "Act. Wt",
    align: "right",
  },
  {
    key: "pkg",
    header: "Pkg",
    align: "right",
  },
  {
    key: "qty",
    header: "Qty",
    align: "right",
  },

  { key: "shipperName", header: "C/nor Name" },
  { key: "consigneeName", header: "C/nee Name" },
  { key: "billCustName", header: "Bill Cust Name" },
];
