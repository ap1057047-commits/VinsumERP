import {
  Challan,
  DocketRow,
  LocalDocketRow,
  PartDocketRow,
  PendingSupplementaryRow,
  PickupDocket,
  SupplementaryDocket,
} from "@/interfaces/challan";

export async function searchChallan(challanNo: string): Promise<Challan> {
  console.log("API PLACEHOLDER: search challan", challanNo);

  return {
    challanNo: Number(challanNo),
    challanDate: "12-Feb-2025",
    origin: "CCP",
    destination: "BNG",
    mode: "ROAD",
    vehicleNo: "HR37E6809",
    pcs: 120,
    weight: 560.5,
    dockets: [
      {
        dwbNo: 123456,
        date: "11-Feb-2025",
        origin: "CCP",
        destination: "BNG",
        consignor: "ABC LTD",
        consignee: "XYZ LTD",
        mode: "FTL",
        pcs: 10,
        weight: 50,
        short: 0,
        extra: 0,
        remark: "",
        checked: true,
      },
    ],
  };
}

export async function receiveChallan(_: any) {
  console.log("API PLACEHOLDER: receive challan");
  return { success: true };
}

export async function fetchChallanDockets(): Promise<DocketRow[]> {
  return [
    {
      dwbNo: "55094868",
      date: "16-Dec-2025",
      origin: "DWS",
      destination: "GGCO",
      consignor: "VE COMMERCIAL",
      consignee: "CNH INDIA",
      mode: "ROAD",
      pcs: 12,
      weight: 156,
    },
  ];
}

export async function fetchPendingSupplementary(): Promise<
  PendingSupplementaryRow[]
> {
  return [
    {
      docket: "55094868",
      previousChallanNo: "1186493",
      fromBranch: "GGCO",
      toBranch: "DWS",
      pcs: 2,
    },
  ];
}

export async function fetchVehicles(): Promise<string[]> {
  return ["HR37E6809", "HR55AB1234"];
}

export async function fetchFleets(): Promise<string[]> {
  return ["12345 > GGCO > GGN", "12346 > GGCO > DEL"];
}

export async function fetchBranches(): Promise<string[]> {
  return ["GGCO > GURGAON CORP", "DEL > DELHI"];
}

export async function fetchLocalDockets(): Promise<LocalDocketRow[]> {
  return [
    {
      docketNo: "55094868",
      origin: "GGCO",
      destination: "GGN",
      consignor: "ABC INDUSTRIES",
      consignee: "XYZ LTD",
      pcs: 5,
      weight: 120,
      expired: true,
    },
    {
      docketNo: "55094869",
      origin: "GGCO",
      destination: "DEL",
      consignor: "TATA MOTORS",
      consignee: "RETAIL HUB",
      pcs: 3,
      weight: 80,
    },
  ];
}

export async function fetchPartDockets(): Promise<PartDocketRow[]> {
  return [
    {
      docketNo: "55094868",
      origin: "GGCO",
      destination: "DEL",
      consignor: "ABC INDUSTRIES",
      consignee: "XYZ LTD",
      pcs: 5,
      weight: 120,
      expired: true,
    },
    {
      docketNo: "55094869",
      origin: "GGCO",
      destination: "BOM",
      consignor: "TATA MOTORS",
      consignee: "RETAIL HUB",
      pcs: 3,
      weight: 80,
    },
  ];
}

export async function fetchPickupDockets(): Promise<PickupDocket[]> {
  return [
    {
      docketNo: "55094868",
      origin: "GGCO",
      destination: "DEL",
      consignor: "TATA MOTORS",
      consignee: "RETAIL HUB",
      pcs: 4,
      weight: 96,
    },
  ];
}

export async function fetchSupplementaryDockets(): Promise<
  SupplementaryDocket[]
> {
  return [
    {
      docketNo: "56011234",
      origin: "GGCO",
      destination: "DEL",
      consignor: "TATA MOTORS",
      consignee: "RETAIL HUB",
      pcs: 3,
      weight: 72,
      ewayExpired: true,
    },
  ];
}
