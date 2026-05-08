export interface Docket {
  dwbNo: number;
  date: string;
  origin: string;
  destination: string;
  consignor: string;
  consignee: string;
  mode: string;
  pcs: number;
  weight: number;
  short: number;
  extra: number;
  remark: string;
  checked: boolean;
}

export interface DocketRow {
  dwbNo: string;
  date: string;
  origin: string;
  destination: string;
  consignor: string;
  consignee: string;
  mode: string;
  pcs: number;
  weight: number;
}

export interface Challan {
  challanNo: number;
  challanDate: string;
  origin: string;
  destination: string;
  mode: string;
  vehicleNo: string;
  pcs: number;
  weight: number;
  dockets: Docket[];
}

export interface PendingSupplementaryRow {
  docket: string;
  previousChallanNo: string;
  fromBranch: string;
  toBranch: string;
  pcs: number;
}

export interface EmptyChallanFormData {
  vehicleNo: string;
  fleetNo: string;
  fromBranch: string;
  toBranch: string;
  remarks: string;
}

export interface LocalDocketRow {
  docketNo: string;
  origin: string;
  destination: string;
  consignor: string;
  consignee: string;
  pcs: number;
  weight: number;
  expired?: boolean;
}

export interface PartDocketRow {
  docketNo: string;
  origin: string;
  destination: string;
  consignor: string;
  consignee: string;
  pcs: number;
  weight: number;
  expired?: boolean;
}

export interface PickupDocket {
  docketNo: string;
  origin: string;
  destination: string;
  consignor: string;
  consignee: string;
  pcs: number;
  weight: number;
}

export interface SupplementaryDocket {
  docketNo: string;
  origin: string;
  destination: string;
  consignor: string;
  consignee: string;
  pcs: number;
  weight: number;
  ewayExpired?: boolean;
}
