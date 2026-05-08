export type FilterType =
  | "ALL"
  | "Origin"
  | "DESTINATION"
  | "delivery_brn"
  | "SHIPPER_CODE"
  | "CONSIGNEE_CODE"
  | "PRODUCT_CODE"
  | "PAYMENT_TYPE";

export type MsgType = "info" | "success" | "error";

export interface BranchItem {
  Branch_Code: string;
  Branch: string;
}

export const FILTER_TYPES: { value: FilterType; label: string }[] = [
  { value: "ALL", label: "Summary" },
  { value: "Origin", label: "Origin" },
  { value: "DESTINATION", label: "Destination" },
  { value: "delivery_brn", label: "Delivery Branch" },
  { value: "SHIPPER_CODE", label: "Consignor" },
  { value: "CONSIGNEE_CODE", label: "Consignee" },
  { value: "PRODUCT_CODE", label: "Mode" },
  { value: "PAYMENT_TYPE", label: "Basis" },
];

export type FormValues = {
  selectedZones: string[];
  selectedBranches: string[];
  filterType: FilterType;
  subType: string;
  fromDate: string;
  toDate: string;
  customer: string;
};

type ServerFilterType =
  | "ALL"
  | "ORIGIN"
  | "DESTINATION"
  | "DELIVERY_BRANCH"
  | "SHIPPER_CODE"
  | "CONSIGNEE_CODE"
  | "PRODUCT_CODE"
  | "PAYMENT_TYPE";

const FILTER_TYPE_MAP: Record<FilterType, ServerFilterType> = {
  ALL: "ALL",
  Origin: "ORIGIN",
  DESTINATION: "DESTINATION",
  delivery_brn: "DELIVERY_BRANCH",
  SHIPPER_CODE: "SHIPPER_CODE",
  CONSIGNEE_CODE: "CONSIGNEE_CODE",
  PRODUCT_CODE: "PRODUCT_CODE",
  PAYMENT_TYPE: "PAYMENT_TYPE",
};

export const toServerFilterType = (ft: FilterType): ServerFilterType =>
  FILTER_TYPE_MAP[ft];
