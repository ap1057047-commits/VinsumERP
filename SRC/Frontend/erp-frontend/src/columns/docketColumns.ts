// docketColumns.ts
import { TableColumn } from "@/interfaces/table";
import { DocketRow } from "@/interfaces/challan";

export const docketColumns: TableColumn<any>[] = [
  { key: "zone", header: "Zone" }, 
  { key: "clN_NO", header: "CLN No" },
  { key: "veH_NO", header: "VEH NO" },
  { key: "clN_DT", header: "CLN DT" },
  { key: "frombrn", header: "FROMBRN" },
  { key: "tobrn", header: "TOBRN" },
  { key: "clN_WT", header: "CLN WT" },
  { key: "dwbno", header: "DWB No" },
];
