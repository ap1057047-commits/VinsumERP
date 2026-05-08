import { BalanceSheetData } from "@/interfaces/balanceSheet";

export async function fetchBalanceSheet(): Promise<BalanceSheetData> {
  return {
    companyName: "Vinsum Axpress India Pvt. Ltd.",
    uptoDate: "31/Dec/2025",

    liabilities: [
      {
        title: "Capital Account",
        total: "0.00 (Dr)",
        rows: [
          { name: "Share Capital - K R Sharma", amount: "0.00 (Dr)" },
          { name: "Share Capital - Vinod Sharma", amount: "0.00 (Dr)" },
          { name: "Reserves & Surplus", amount: "0.00 (Dr)" },
        ],
      },
    ],

    assets: [
      {
        title: "Fixed Assets",
        total: "0.00 (Dr)",
        rows: [
          { name: "COMPUTER & PERIPHERALS", amount: "0.00 (Dr)" },
          { name: "Vehicle Light Motor", amount: "0.00 (Dr)" },
          { name: "Vehicles Heavy Vehicles", amount: "0.00 (Dr)" },
        ],
      },
    ],
  };
}
