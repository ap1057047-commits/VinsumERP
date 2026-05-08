export interface LedgerItem {
  name: string;
  amount: string; // "0.00 (Dr)"
}

export interface LedgerGroup {
  title: string;
  total: string;
  rows: LedgerItem[];
}

export interface BalanceSheetData {
  companyName: string;
  uptoDate: string;
  liabilities: LedgerGroup[];
  assets: LedgerGroup[];
}
