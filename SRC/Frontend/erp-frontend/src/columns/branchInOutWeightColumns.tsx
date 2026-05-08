// manifestWeightColumns.ts
import { TableColumn } from "@/interfaces/table";

export interface BranchInOutWeightRow {
  Zone: string;
  Branch: string;
  InWeight: number | null;
  OutWeight: number | null;
}

function formatWeight(value: any): string {
  if (value == null) return "0.00";
  if (typeof value === "object" && Object.keys(value).length === 0)
    return "0.00";
  const num = Number(value);
  return Number.isFinite(num) ? num.toFixed(2) : "0.00";
}

export const branchInOutWeightColumns: TableColumn<BranchInOutWeightRow>[] = [
  {
    key: "Zone",
    header: "Zone",
  },
  {
    key: "Branch",
    header: "Branch",
  },
  {
    key: "InWeight",
    header: "In Weight (MT)",
    align: "right",
    render: (value) => formatWeight(value),
  },
  {
    key: "OutWeight",
    header: "Out Weight (MT)",
    align: "right",
    render: (value) => formatWeight(value),
  },
];
