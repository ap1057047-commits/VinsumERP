export interface RentAgreement {
  branchCode: string;
  rentId: string;
  financialYear: string;
  ownerName: string;
  branchAddress: string;
  fromDate: string;
  toDate: string;
  status: string;
  rentAmount: number;
  advance: number;
  securityDeposit: number;
  type: string;
  area: number;
}
