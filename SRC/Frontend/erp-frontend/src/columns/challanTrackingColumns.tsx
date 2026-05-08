import { TableColumn } from "@/interfaces/table";

export interface ChallanTrackingRow {
  ORGN_ZONE: string;
  DEST_ZONE: string;
  ROUTE: string;
  Challan_TCS_DATE: string;
  TCS_TYPE: string;
  VENDOR_BROKER_NAME: string;
  HIRE_BY: string | null;
  VEHICLE_NO: string;
  VEHICLE_TYPE: string;
  FROM_BRN: string;
  VIA: string | null;
  TO_BRN: string;
  TCS_NO: string | null;
  CHALLAN_NO: string | null;
  HIRE_AMT: number;
  VEHICLE_CAPACITY: number;
  CHALLAN_TCS_WEIGHT: number;
  TCS_REMARKS: string | null;
  WEIGHT_LOSS: number;
  COST_PER_KG: number;
  REMARKS: string | null;
  Distance: number;
}

function formatDecimal(value: any): string {
  if (value == null || value === "") return "0.00";
  const num = Number(value);
  return Number.isFinite(num) ? num.toFixed(2) : "0.00";
}

export const challanTrackingColumns: TableColumn<ChallanTrackingRow>[] = [
  {
    key: "ORGN_ZONE",
    header: "Origin Zone",
  },
  {
    key: "DEST_ZONE",
    header: "Dest Zone",
  },
  {
    key: "ROUTE",
    header: "Route",
  },
  {
    key: "Challan_TCS_DATE",
    header: "Challan/TCS Date",
  },
  {
    key: "TCS_TYPE",
    header: "TCS Type",
  },
  {
    key: "VENDOR_BROKER_NAME",
    header: "Vendor/Broker Name",
  },
  {
    key: "HIRE_BY",
    header: "Hire By",
  },
  {
    key: "VEHICLE_NO",
    header: "Vehicle No",
  },
  {
    key: "VEHICLE_TYPE",
    header: "Vehicle Type",
  },
  {
    key: "FROM_BRN",
    header: "From Branch",
  },
  {
    key: "VIA",
    header: "Via",
  },
  {
    key: "TO_BRN",
    header: "To Branch",
  },
  {
    key: "TCS_NO",
    header: "TCS No",
  },
  {
    key: "CHALLAN_NO",
    header: "Challan No",
  },
  {
    key: "HIRE_AMT",
    header: "Hire Amount",
    align: "right",
    render: (value) => formatDecimal(value),
  },
  {
    key: "VEHICLE_CAPACITY",
    header: "Vehicle Capacity",
    align: "right",
    render: (value) => formatDecimal(value),
  },
  {
    key: "CHALLAN_TCS_WEIGHT",
    header: "Challan/TCS Weight",
    align: "right",
    render: (value) => formatDecimal(value),
  },
  {
    key: "TCS_REMARKS",
    header: "TCS Remarks",
  },
  {
    key: "WEIGHT_LOSS",
    header: "Weight Loss",
    align: "right",
    render: (value) => formatDecimal(value),
  },
  {
    key: "COST_PER_KG",
    header: "Cost Per KG",
    align: "right",
    render: (value) => formatDecimal(value),
  },
  {
    key: "REMARKS",
    header: "Remarks",
  },
  {
    key: "Distance",
    header: "Distance",
    align: "right",
    render: (value) => formatDecimal(value),
  },
];
