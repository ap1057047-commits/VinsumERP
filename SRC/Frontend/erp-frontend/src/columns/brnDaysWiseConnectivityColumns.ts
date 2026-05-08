import { TableColumn } from "@/interfaces/table";

export interface BrnDaysWiseConnectivityRow {
  ZONE: string;
  BRANCH: string;
  "TOTAL DOCKETS (TODAY)": number;
  "TOTAL WEIGHT (TODAY)": number;
  "TOTAL DISPATCH DOCKETS (TODAY)": number;
  "TOTAL DISPATCH WEIGHT (TODAY)": number;
  "TOTAL DOCKETS(PREVIOUS DAY)": number;
  "TOTAL WEIGHT (PREVIOUS DAY)": number;
}

export const brnDaysWiseConnectivityColumns: TableColumn<BrnDaysWiseConnectivityRow>[] =
  [
    { key: "ZONE", header: "Zone" },
    { key: "BRANCH", header: "Branch" },
    {
      key: "TOTAL DOCKETS (TODAY)",
      header: "Total Dockets (Today)",
      align: "right",
    },
    {
      key: "TOTAL WEIGHT (TODAY)",
      header: "Total Weight (Today)",
      align: "right",
    },
    {
      key: "TOTAL DISPATCH DOCKETS (TODAY)",
      header: "Total Dispatch Dockets (Today)",
      align: "right",
    },
    {
      key: "TOTAL DISPATCH WEIGHT (TODAY)",
      header: "Total Dispatch Weight (Today)",
      align: "right",
    },
    {
      key: "TOTAL DOCKETS(PREVIOUS DAY)",
      header: "Total Dockets (Previous Day)",
      align: "right",
    },
    {
      key: "TOTAL WEIGHT (PREVIOUS DAY)",
      header: "Total Weight (Previous Day)",
      align: "right",
    },
  ];
