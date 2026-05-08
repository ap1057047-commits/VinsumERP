export interface SubLedger {
  SUB_LEDGER_ID?: string;
  SUB_LEDGER_TYPE: string;
  SUB_LEDGER_TYPE_DESC: string;
  STATUS: "" | "ACTIVE" | "INACTIVE";

  // originals (used to detect update)
  originalType?: string;
  originalTypeDesc?: string;
  originalStatus?: string;

  UPDATE_BY?: string;
  Update_Date?: string;
}
