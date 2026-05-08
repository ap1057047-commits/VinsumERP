export interface AttendanceApproval {
  App_No: number;
  UserName: string;
  Department: string;
  intime: string;
  outtime: string;
  Reason: string;
  L1_Approved_Code: string;
  L1_Approved_Status: string;
  L2_Approved_Code: string;
  L2_Approved_Status: string;
  actions: any;
}

export interface AttendanceReport {
  appNo: number;
  date: string;
  userName: string;
  department: string;
  timeIn: string;
  timeOut: string;
  reason: string;
  l1Status: string;
  l2Status: string;
}
