import axios from "axios";

const API_BASE_URL =
  process.env.NEXT_PUBLIC_API_URL || "http://rapi.vinsumaxpress.com/api";

export const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    "Content-Type": "application/json",
  },
});

// Request interceptor to add JWT token
const getToken = () => {
  if (typeof window === "undefined") return null;
  return localStorage.getItem("accessToken");
};

api.interceptors.request.use(
  (config) => {
    const token = getToken();
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  },
);

// Response interceptor to handle token refresh
api.interceptors.response.use(
  (response) => response,
  async (error) => {
    console.error("AXIOS ERROR:", {
      message: error.message,
      url: error.config?.url,
      status: error.response?.status,
      data: error.response?.data,
    });
    const originalRequest = error.config;

    if (error.response?.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true;

      try {
        const refreshToken = localStorage.getItem("refreshToken");
        if (refreshToken) {
          // In a real app, you would call a refresh token endpoint
          // For now, we'll just redirect to login
          localStorage.removeItem("accessToken");
          localStorage.removeItem("refreshToken");
          window.location.href = "/login";
        }
      } catch {
        localStorage.removeItem("accessToken");
        localStorage.removeItem("refreshToken");
        window.location.href = "/login";
      }
    }

    return Promise.reject(error);
  },
);

// API endpoints
export const authAPI = {
  login: async (credentials: { username: string; password: string }) => {
    const res = await api.post("/auth/login", credentials);
    return res;
  },
  getCurrentUser: () => api.get("/auth/me"),
};

export const commonAPI = {
  getVehicles: (q: string) => api.get(`/common/vehicles?q=${q}`),
  getFleetNumbers: (vehicleNo: string, userBranch: string) =>
    api.get(
      `/common/fleet-numbers?vehicleNo=${vehicleNo}&userBranch=${userBranch}`,
    ),
  getBranches: () => api.get(`/common/branches`),
};

export const awbDocketAPI = {
  getBranches: () => api.get(`/AWBDocketReport/branches`),
  generateReport: (data: {
    fromDate: string;
    toDate: string;
    branch: string;
    exportToExcel?: boolean;
  }) =>
    api.post("/AWBDocketReport/generate", data, {
      responseType: data.exportToExcel ? "blob" : "json",
    }),
};

export const billCycleAPI = {
  generateReport: (data: {
    fromDate: string;
    toDate: string;
    exportToExcel?: boolean;
  }) =>
    api.post("/BillCycleReport/generate", data, {
      responseType: data.exportToExcel ? "blob" : "json",
    }),
};

export const brnConnectivityAPI = {
  getZones: (branchType: string, branch: string) =>
    api.get(
      `/BrnConnectivityData/GetZones?branchType=${branchType}&branch=${branch}`,
    ),
  getOriginBranchesByZone: (originZone: string) =>
    api.get(
      `/BrnConnectivityData/GetOriginBranchesByZone?originZone=${originZone}`,
    ),
  getDestinationBranchesByZone: (destinationZone: string) =>
    api.get(
      `/BrnConnectivityData/GetDestinationBranchesByZone?destinationZone=${destinationZone}`,
    ),
  getBrnConnectivityReport: (data: {
    fromDate: string;
    toDate: string;
    oZone?: string;
    dZone?: string;
    oBranches?: string[];
    dBranches?: string[];
    exportToExcel?: boolean;
  }) =>
    api.post(`/BrnConnectivityData/GetBrnConnectivityReport`, data, {
      responseType: data.exportToExcel ? "blob" : "json",
    }),
};

export const brnDaysWiseConnectivityAPI = {
  getData: () => api.get(`/BrnDaysWiseConnectivity/GetData`),
};

export const dailyBusinessAPI = {
  getReport: (params: {
    fromDate: string;
    toDate: string;
    finYear?: string;
    category?: string;
    branch?: string;
    zone?: string;
  }) => api.get(`/DailyBusinessReport/Report`, { params }),
  exportReport: (params: {
    fromDate: string;
    toDate: string;
    finYear?: string;
    category?: string;
    branch?: string;
    zone?: string;
  }) =>
    api.get(`/DailyBusinessReport/Export`, { params, responseType: "blob" }),
  getBranches: () => api.get(`/DailyBusinessReport/Branches`),
  getFinYears: () => api.get(`/DailyBusinessReport/FinYears`),
  getZones: () => api.get(`/DailyBusinessReport/Zones`),
};

export const ccpBillUploadAPI = {
  getCustomers: () => api.get(`/CcpBillUpload/Customers`),
  getPendingInvoices: (branch: string, customerFull: string) =>
    api.get(
      `/CcpBillUpload/PendingInvoices?branch=${encodeURIComponent(
        branch,
      )}&customerFull=${encodeURIComponent(customerFull)}`,
    ),
  upload: (data: any) => api.post(`/CcpBillUpload/Upload`, data),
};

export const ccpBillReportAPI = {
  getBranches: () => api.get(`/CcpBillReport/branches`),
  getBillingCustomers: (branch: string) =>
    api.get(
      `/CcpBillReport/billing-customers?branch=${encodeURIComponent(branch)}`,
    ),
  getReport: (body: {
    fromDate: string;
    toDate: string;
    branches?: string[];
    billingCustomers?: string[];
    exportToExcel?: boolean;
  }) =>
    api.post(
      `/CcpBillReport/report`,
      {
        FromDate: body.fromDate,
        ToDate: body.toDate,
        Branches: body.branches,
        BillingCustomers: body.billingCustomers,
        Export: body.exportToExcel,
      },
      { responseType: body.exportToExcel ? "blob" : "json" },
    ),
};

export const ccpDashboardAPI = {
  getMenu: () => api.get(`/CcpDashboard/Menu`),
  getBranches: () => api.get(`/CcpDashboard/Branches`),
  getMonthlyReport: (month: string, year: string, branch: string) =>
    api.get(
      `/CcpDashboard/MonthlyReport?month=${encodeURIComponent(
        month,
      )}&year=${encodeURIComponent(year)}&branch=${encodeURIComponent(branch)}`,
    ),
  getDayReport: (branch: string) =>
    api.get(`/CcpDashboard/DayReport?branch=${encodeURIComponent(branch)}`),
};

export const ccpShipmentAPI = {
  getPending: () => api.get(`/CcpShipment/Pending`),
  submit: (data: any) => api.post(`/CcpShipment/Submit`, data),
};

export const ccpDocketAPI = {
  getDwb: (dwbNo: string) =>
    api.get(`/CcpDocket/Dwb?dwbNo=${encodeURIComponent(dwbNo)}`),
  update: (data: any) => api.post(`/CcpDocket/Update`, data),
};

export const cofAPI = {
  getEntry: (cofNo: string) =>
    api.get(`/Cof/Entry?cofNo=${encodeURIComponent(cofNo)}`),
  save: (data: any) => api.post(`/Cof/Save`, data),
};

export const cofApprovalAPI = {
  getEntry: (cofNo: string, userCode: string) =>
    api.get(
      `/CofApproval/Entry?cofNo=${encodeURIComponent(
        cofNo,
      )}&userCode=${encodeURIComponent(userCode)}`,
    ),
  approve: (data: any) => api.post(`/CofApproval/Approve`, data),
  reject: (data: any) => api.post(`/CofApproval/Reject`, data),
};

export const bookingRegisterAPI = {
  searchCustomers: (prefixText: string, count = 10) =>
    api.get(
      `/BookingRegister/SearchCustomers?prefixText=${encodeURIComponent(
        prefixText,
      )}&count=${count}`,
    ),
  searchBranch: (prefixText: string, count = 10) =>
    api.get(
      `/BookingRegister/SearchBranch?prefixText=${encodeURIComponent(
        prefixText,
      )}&count=${count}`,
    ),
  getBookingRegister: (params: {
    fromDate: string;
    toDate: string;
    selectionColumn?: string;
    selectionValue?: string;
    reportType?: string;
  }) => api.get(`/BookingRegister/GetBookingRegister`, { params }),
  getSubtypeList: (selectionText: string) =>
    api.get(
      `/BookingRegister/GetSubtypeList?selectionText=${encodeURIComponent(
        selectionText,
      )}`,
    ),
};

export const billCycleKybApi = {
  generateKybReport: (data: {
    fromDate: string;
    toDate: string;
    zone: string;
    userBranch: string;
    exportToExcel?: boolean;
  }) =>
    api.post("/bill-cycle-kyb/generate", data, {
      responseType: data.exportToExcel ? "blob" : "json",
    }),
  getZones: (branch: string) =>
    api.get(`/bill-cycle-kyb/zones?branch=${encodeURIComponent(branch)}`),
};

export const billEnquiryAPI = {
  getBillEnquiryDetails: (billNo: string) =>
    api.get(`/BillEnquiry?billNo=${billNo}`),
};

export const billPrintAPI = {
  getOdBillPrintDetails: (billNo: string) =>
    api.get(`/bill_print/dockets/od?groupInvNumber=${billNo}`),
  getDwiBillPrintDetails: (billNo: string) =>
    api.get(`/bill_print/dockets/dwi?groupInvNumber=${billNo}`),
  getDwpBillPrintDetails: (billNo: string) =>
    api.get(`/bill_print/dockets/dwp?groupInvNumber=${billNo}`),
  getBillPrintPaymentInfo: (billNo: string) =>
    api.get(`/bill_print/payments?groupInvNumber=${billNo}`),
  getBillPrintHeaderInfo: (billNo: string) =>
    api.get(`/bill_print/header?billNo=${billNo}`),
};

export const updateBillFlowActionsAPI = {
  getBillFlowActions: (fromDate: string, toDate: string) =>
    api.get(
      `/Bill_FlowActionsUpdate/list?fromDate=${fromDate}&toDate=${toDate}`,
    ),
  updateBillFlowActions: (data: any) =>
    api.post("/Bill_FlowActionsUpdate/save", data),
};

export const challanAPI = {
  getPendingChallans: (branch: string) =>
    api.get(`/Add_1024/pending?branchCode=${branch}`),
};

export const receiveChallanAPi = {
  getChallanDetails: (challanNo: string, branch: string, userCode: string) =>
    api.get(
      `/Add_1025/search?challanNo=${challanNo}&branchCode=${branch}&userCode=${userCode}`,
    ),
  receiveChallan: (data: any) => api.post("/Add_1025/receive", data),
  unreceivedChallan: (branch: string) =>
    api.get(`/Add_1025/unreceived?branchCode=${branch}`),
};

export const milkRunInvoiceAPI = {
  getMilkRunInvoiceHeaderDetails: (billNo: string) =>
    api.get(`/bill-print-tm-mlk/header?billNo=${billNo}`),
  getMilkRunInvoiceLineItems: (billNo: string) =>
    api.get(`/bill-print-tm-mlk/line-items?billNo=${billNo}`),
};

export const bookingDetailsAPI = {
  getSummary: () => api.get("/booking-details/summary"),
};

export const discussionAPI = {
  getList: (dept?: string) =>
    api.get(
      `/DiscussionPoints/List${dept ? `?dept=${encodeURIComponent(dept)}` : ""}`,
    ),
  update: (items: any[]) => api.post(`/DiscussionPoints/Update`, items),
};

export const driverAPI = {
  getVehicles: () => api.get(`/DriverMaster/Vehicles`),
  getForemen: () => api.get(`/DriverMaster/Foremen`),
  getByDL: (dlNo: string, dob?: string) =>
    api.get(
      `/DriverMaster/GetByDL?dlNo=${encodeURIComponent(
        dlNo || "",
      )}&dob=${encodeURIComponent(dob || "")}`,
    ),
  getList: () => api.get(`/DriverMaster/List`),
  create: (data: any) => api.post(`/DriverMaster/Create`, data),
  update: (data: any) => api.put(`/DriverMaster/Update`, data),
  fetchAndInsertDL: (data: { DLNo: string; Dob: string }) =>
    api.post(`/DriverMaster/FetchAndInsertDL`, data),
};

export const billingReportAPI = {
  searchCustomers: (q: string) =>
    api.get(`/BillingReport/SearchCustomers?q=${encodeURIComponent(q)}`),
  searchBranch: (q: string) =>
    api.get(`/BillingReport/SearchBranch?q=${encodeURIComponent(q)}`),
  getReport: (body: {
    FromDate: string;
    ToDate: string;
    Type?: string;
    SearchText?: string;
  }) => api.post(`/BillingReport/GetReport`, body),
  getCooperBillDetail: (invoiceNumbers: number[]) =>
    api.post(`/BillingReport/GetCooperBillDetail`, {
      InvoiceNumbers: invoiceNumbers,
    }),
};

export const approvalAPI = {
  getApprovalReport: (body: { FromDate: string; ToDate: string }) =>
    api.post(`/Approval/GetApprovalReport`, body),
  approve: (payload: { AppNo: string; ModifiedBy?: string }) =>
    api.post(`/Approval/Approve`, payload),
  reject: (payload: { AppNo: string; ModifiedBy?: string }) =>
    api.post(`/Approval/Reject`, payload),
  getPending: () => api.get(`/Approval/Pending`),
};

export const branchExpenseAPI = {
  getReport: (type: string, from: string, to: string) =>
    api.get(
      `/BranchExpense/Report?type=${encodeURIComponent(
        type || "",
      )}&from=${encodeURIComponent(from || "")}&to=${encodeURIComponent(
        to || "",
      )}`,
    ),
  download: (srNo: string) =>
    api.get(`/BranchExpense/Download?srNo=${encodeURIComponent(srNo || "")}`, {
      responseType: "blob",
    }),
};

export const branchPaymentRequestAPI = {
  getBranches: () => api.get(`/BranchPaymentRequest/branches`),
  searchAccounts: (prefix: string, count = 10) =>
    api.get(
      `/BranchPaymentRequest/account-suggestions?prefix=${encodeURIComponent(
        prefix || "",
      )}&count=${count}`,
    ),
  searchVendors: (prefix: string, count = 10) =>
    api.get(
      `/BranchPaymentRequest/vendor-suggestions?prefix=${encodeURIComponent(
        prefix || "",
      )}&count=${count}`,
    ),
  saveRequest: (payload: any) =>
    api.post(`/BranchPaymentRequest/save`, payload),
};

export const branchInOutWeightAPI = {
  getReport: (
    fromDate: string,
    toDate: string,
    branchType: string,
    branch: string,
  ) =>
    api.get(
      `/BranchInOutWeight/Report?fromDate=${encodeURIComponent(
        fromDate || "",
      )}&toDate=${encodeURIComponent(
        toDate || "",
      )}&branchType=${encodeURIComponent(
        branchType || "",
      )}&branch=${encodeURIComponent(branch || "")}`,
    ),
};

export const branchPaymentAPI = {
  getZones: () => api.get(`/BranchPayment/Zones`),
  getBranches: (zone = "") =>
    api.get(`/BranchPayment/Branches`, { params: { zone } }),
  getPending: (zone = "", branch = "", from = "", to = "") =>
    api.get(`/BranchPayment/Pending`, {
      params: { zone, branch, from, to },
    }),
  approve: (payload: { requestNo: string; modifiedBy?: string }) =>
    api.post(`/BranchPayment/Approve`, payload),
  reject: (payload: { requestNo: string; modifiedBy?: string }) =>
    api.post(`/BranchPayment/Reject`, payload),
  getReport: (zone = "", branch = "", from = "", to = "") =>
    api.get(`/BranchPayment/Report`, { params: { zone, branch, from, to } }),
  exportReport: (zone = "", branch = "", from = "", to = "") =>
    api.get(`/BranchPayment/Export`, {
      params: { zone, branch, from, to },
      responseType: "blob",
    }),
};

export const challanTrackingAPI = {
  getReport: (fromDate: string, toDate: string) =>
    api.get(`/ChallanTracking/Report`, { params: { fromDate, toDate } }),
  exportReport: (fromDate: string, toDate: string) =>
    api.get(`/ChallanTracking/Export`, {
      params: { fromDate, toDate },
      responseType: "blob",
    }),
};

export const bookingServiceAPI = {
  getBookingServiceReport: (body: {
    FromDate: string;
    ToDate: string;
    ReportType: string;
    Origins?: string[];
    Destinations?: string[];
  }) => api.post(`/BookingService/GetBookingServiceReport`, body),
};

export const subLedgerAPI = {
  list: () => api.get(`/SubLedger/List`),
  save: (payload: any) => api.post(`/subledger/save`, payload),
};

export const accountScheduleAPI = {
  GetAccountNatures: () => api.get(`/AccountSchedule/GetAccountNatures`),
  getByNature: (nature: string) =>
    api.get(
      `/AccountSchedule/GetByNature?nature=${encodeURIComponent(nature)}`,
    ),
  getNewScheduleCode: (nature: string) =>
    api.get(
      `/AccountSchedule/GetNewScheduleCode?nature=${encodeURIComponent(nature)}`,
    ),
  save: (payload: any) => api.post(`/AccountSchedule/Save`, payload),
};

export const approvalHodAPI = {
  getReport: (userCode: string) =>
    api.get(
      `/ApprovalHod/GetApprovalHodReport?userCode=${encodeURIComponent(
        userCode,
      )}`,
    ),
};

export const agreementRentAPI = {
  getBranches: () => api.get(`/AgreementRent/GetBranches`),
  getRentIds: (branch: string) =>
    api.get(
      `/AgreementRent/GetRentIds?branch=${encodeURIComponent(branch || "")}`,
    ),
  getFinancialYears: () => api.get(`/AgreementRent/GetFinancialYears`),
  getBranchAddress: (branch: string) =>
    api.get(
      `/AgreementRent/GetBranchAddress?branch=${encodeURIComponent(
        branch || "",
      )}`,
    ),
  searchOwner: (q: string, branch: string) =>
    api.get(
      `/AgreementRent/SearchOwner?q=${encodeURIComponent(
        q,
      )}&branch=${encodeURIComponent(branch || "")}`,
    ),
  getRentDetail: (rentId: string) =>
    api.get(
      `/AgreementRent/GetRentDetail?rentId=${encodeURIComponent(rentId || "")}`,
    ),
  save: (payload: any) => api.post(`/AgreementRent/Save`, payload),
};

export const ccpChallanAPI = {
  getBranches: () => api.get(`/CcpChallanReport/branches`),
  getReport: (body: {
    fromDate: string;
    toDate: string;
    origins?: string[];
    destinations?: string[];
    challanType?: string;
    exportToExcel?: boolean;
  }) =>
    api.post(
      `/CcpChallanReport/report`,
      {
        FromDate: body.fromDate,
        ToDate: body.toDate,
        Origins: body.origins,
        Destinations: body.destinations,
        ChallanType: body.challanType,
        Export: body.exportToExcel,
      },
      { responseType: body.exportToExcel ? "blob" : "json" },
    ),
};

export const challanPendingAPI = {
  getZones: (branchType = "", branchCode = "") =>
    api.get(
      `/CcpChallanPending/zones?branchType=${encodeURIComponent(
        branchType,
      )}&branchCode=${encodeURIComponent(branchCode)}`,
    ),
  getSummary: (zone = "") =>
    api.get(`/CcpChallanPending/summary?zone=${encodeURIComponent(zone)}`),
  getManifest: (branch = "", manifestType = "") =>
    api.get(
      `/CcpChallanPending/manifest?branch=${encodeURIComponent(
        branch,
      )}&manifestType=${encodeURIComponent(manifestType)}`,
    ),
};

export const accountDetailAPI = {
  getBanks: () => api.get(`/AccountDetailReport/banks`),
  getAccounts: (bankCode: string) =>
    api.get(
      `/AccountDetailReport/accounts?bankCode=${encodeURIComponent(bankCode)}`,
    ),
  getReportTypes: (bankCode: string) =>
    api.get(
      `/AccountDetailReport/reportTypes?bankCode=${encodeURIComponent(
        bankCode,
      )}`,
    ),
  getData: (params: {
    date: string;
    bankAccount: string;
    reportType: string;
  }) =>
    api.get(
      `/AccountDetailReport/data?date=${encodeURIComponent(
        params.date,
      )}&bankAccount=${encodeURIComponent(
        params.bankAccount,
      )}&reportType=${encodeURIComponent(params.reportType)}`,
    ),
};

export const feedRouteAPI = {
  searchVehicles: (prefixText: string, count = 10) =>
    api.get(
      `/Vehicle/search?contextKey=MKT&prefixText=${encodeURIComponent(
        prefixText,
      )}&count=${count}`,
    ),
  getData: (params: { vehicleNo: string; fromDate: string; toDate: string }) =>
    api.get(
      `/FeedRouteReport/data?vehicleNo=${encodeURIComponent(
        params.vehicleNo,
      )}&fromDate=${encodeURIComponent(
        params.fromDate,
      )}&toDate=${encodeURIComponent(params.toDate)}`,
    ),
  checkTcs: (tcsNo: string) =>
    api.get(`/FeedRouteReport/check?tcsNo=${encodeURIComponent(tcsNo)}`),
};

export const daywiseConnectivityAPI = {
  getData: (payload: { Type: string; FromDate: string; ToDate: string }) =>
    api.post(`/DaywiseConnectivity/data`, payload),
};

export const tcsAPI = {
  getVendors: () => api.get(`/Tcs/Vendors`),
  getBranches: () => api.get(`/Tcs/Branches`),
  searchChallan: (challanNo: string) =>
    api.post(`/Tcs/SearchChallan`, { ChallanNo: challanNo }),
  saveAir: (payload: any) => api.post(`/Tcs/SaveAir`, { Payload: payload }),
  close: (payload: any) => api.post(`/Tcs/Close`, { Payload: payload }),
  getDeduction: (tcsNo: string) =>
    api.post(`/Tcs/GetDeduction`, { ChallanNo: tcsNo }),
};

export const tmlAPI = {
  getBillSummary: (body: { FromDate: string; ToDate: string }) =>
    api.post(`/Tml/BillSummary`, body),
  getSpdReport: (body: { BillNo: string }) => api.post(`/Tml/SPDReport`, body),
};

export const voucherAPI = {
  getUnApproved: (finYear: string, branch: string) =>
    api.get(
      `/Voucher/UnApproved?finYear=${encodeURIComponent(
        finYear,
      )}&branch=${encodeURIComponent(branch)}`,
    ),
};

export const uniformAPI = {
  save: (payload: {
    PoNo: string;
    PoDate: string;
    Items: Array<{ Size: string; FullSleeve: number; HalfSleeve: number }>;
  }) => api.post(`/Uniform/Save`, payload),
  getReport: () => api.get(`/Uniform/Report`),
};

export const salaryAPI = {
  getUnpaid: (
    year: string,
    month: string,
    branch: string,
    reportType: string,
  ) =>
    api.get(
      `/Salary/Unpaid?year=${encodeURIComponent(
        year,
      )}&month=${encodeURIComponent(month)}&branch=${encodeURIComponent(
        branch,
      )}&reportType=${encodeURIComponent(reportType)}`,
    ),
};

export const updationAPI = {
  searchVoucher: (criteria: any) =>
    api.post(`/Updation/SearchVoucher`, criteria),
  saveVoucher: (payload: any) => api.post(`/Updation/SaveVoucher`, payload),
};

export const marutiBillAPI = {
  getBills: () => api.get(`/MarutiBill/bills`),
  submit: (data: { billNo: string; invNo?: string; modifiedBy?: string }) =>
    api.post(`/MarutiBill/submit`, {
      BillNo: data.billNo,
      InvNo: data.invNo,
      ModifiedBy: data.modifiedBy,
    }),
};

export const clnForTcsAPI = {
  submit: (payload: {
    challanNumbers: string;
    type: string;
    createdBy?: string;
  }) =>
    api.post(`/ClnForTcs/Submit`, {
      ChallanNumbers: payload.challanNumbers,
      Type: payload.type,
      CreatedBy: payload.createdBy,
    }),
};

export const monthWiseBillAmountAPI = {
  getBillingReport: (month: string) =>
    api.get(
      `/MonthWiseBillAmount/BillingReport?month=${encodeURIComponent(month)}`,
    ),
  getBookingReport: (month: string) =>
    api.get(
      `/MonthWiseBillAmount/BookingReport?month=${encodeURIComponent(month)}`,
    ),
  getBookingDetailReport: (month: string) =>
    api.get(
      `/MonthWiseBillAmount/BookingDetailReport?month=${encodeURIComponent(
        month,
      )}`,
    ),
  getUnbilledDeliveredReport: () =>
    api.get(`/MonthWiseBillAmount/UnbilledDeliveredReport`),
  getTotalUnbilledReport: (month?: string) =>
    api.get(
      `/MonthWiseBillAmount/TotalUnbilledReport${
        month ? `?month=${encodeURIComponent(month)}` : ""
      }`,
    ),
  exportReport: (reportType: string, month?: string) =>
    api.get(
      `/MonthWiseBillAmount/Export?reportType=${encodeURIComponent(
        reportType,
      )}${month ? `&month=${encodeURIComponent(month)}` : ""}`,
      {
        responseType: "blob",
      },
    ),
};

export const packagingIssueReceiveAPI = {
  getCustomers: () => api.get(`/PackagingIssueReceive/Customers`),
  getInvoices: (customerId: string) =>
    api.get(
      `/PackagingIssueReceive/Invoices?customerId=${encodeURIComponent(
        customerId,
      )}`,
    ),
  getProductDetails: (dwbno: string) =>
    api.get(
      `/PackagingIssueReceive/ProductDetails?dwbno=${encodeURIComponent(dwbno)}`,
    ),
  submit: (payload: { dwbno: string; receivedBy?: string }) =>
    api.post(`/PackagingIssueReceive/Submit`, {
      Dwbno: payload.dwbno.toString(),
      ReceivedBy: payload.receivedBy,
    }),
};

export const packagingTransferInAPI = {
  getCustomers: () => api.get(`/PackagingTransferIn/Customers`),
  getInvoices: (customerId: string, fromDate: string, toDate: string) =>
    api.get(
      `/PackagingTransferIn/Invoices?customerId=${encodeURIComponent(
        customerId,
      )}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(
        toDate,
      )}`,
    ),
  submit: (
    entries: Array<{
      uid: string;
      requestNo: string;
      grnNumber: string;
      grnDate: string;
    }>,
  ) =>
    api.post(
      `/PackagingTransferIn/Submit`,
      entries.map((e) => ({
        Uid: e.uid,
        RequestNo: e.requestNo.toString(),
        GrnNumber: e.grnNumber,
        GrnDate: e.grnDate,
      })),
    ),
};

export const packagingWareHouseInAPI = {
  getCustomers: () => api.get(`/PackagingWareHouseIn/Customers`),
  getInvoices: (customerId: string, fromDate: string, toDate: string) =>
    api.get(
      `/PackagingWareHouseIn/Invoices?customerId=${encodeURIComponent(
        customerId,
      )}&fromDate=${encodeURIComponent(fromDate)}&toDate=${encodeURIComponent(
        toDate,
      )}`,
    ),
  submit: (
    entries: Array<{ requestNo: string; grnNumber: string; grnDate: string }>,
  ) =>
    api.post(
      `/PackagingWareHouseIn/Submit`,
      entries.map((e) => ({
        RequestNo: e.requestNo.toString(),
        GrnNumber: e.grnNumber,
        GrnDate: e.grnDate,
      })),
    ),
};

export const packagingWareHouseOutAPI = {
  getFromCustomers: () => api.get(`/PackagingWareHouseOut/FromCustomers`),
  getToCustomers: (fromCustomer: string) =>
    api.get(
      `/PackagingWareHouseOut/ToCustomers?fromCustomer=${encodeURIComponent(
        fromCustomer,
      )}`,
    ),
  getParts: (fromCustomer: string, toCustomer: string) =>
    api.get(
      `/PackagingWareHouseOut/Parts?fromCustomer=${encodeURIComponent(
        fromCustomer,
      )}&toCustomer=${encodeURIComponent(toCustomer)}`,
    ),
  getKitDetails: (flowId: string) =>
    api.get(
      `/PackagingWareHouseOut/KitDetails?flowId=${encodeURIComponent(flowId)}`,
    ),
  checkStock: (fromCustomer: string, flowId: string) =>
    api.get(
      `/PackagingWareHouseOut/CheckStock?fromCustomer=${encodeURIComponent(
        fromCustomer,
      )}&flowId=${encodeURIComponent(flowId)}`,
    ),
  submit: (payload: {
    fromCustomer: string;
    toCustomer: string;
    challanNo: string;
    outDate: string;
    parts: Array<{ partName: string; flowId: string; quantity: number }>;
  }) =>
    api.post(`/PackagingWareHouseOut/Submit`, {
      FromCustomer: payload.fromCustomer,
      ToCustomer: payload.toCustomer,
      ChallanNo: payload.challanNo,
      OutDate: payload.outDate,
      Parts: payload.parts.map((p) => ({
        PartName: p.partName,
        FlowId: p.flowId,
        Quantity: p.quantity,
      })),
    }),
};

export const vehicleTrackAPI = {
  save: (data: any) => api.post(`/VehicleTracking/Save`, data),
  searchVehicles: (q: string) =>
    api.get(`/vehicletracking/vehicles?prefix=${encodeURIComponent(q || "")}`),
  getBranches: () => commonAPI.getBranches(),
};

export const assignAPI = {
  getBranches: () => api.get(`/Assign/branches`),
  searchEmployees: (prefix: string) =>
    api.get(`/Assign/employees?prefix=${encodeURIComponent(prefix || "")}`),
  getBranchEntries: (branch: string) =>
    api.get(
      `/Assign/branch-entries?branch=${encodeURIComponent(branch || "")}`,
    ),
  saveBranch: (payload: { Branch: string; Employees: string[] }) =>
    api.post(`/Assign/save-branch`, payload),

  getDepartments: () => api.get(`/Assign/departments`),
  getDepartmentEntries: (department: string) =>
    api.get(
      `/Assign/department-entries?department=${encodeURIComponent(department || "")}`,
    ),
  searchDepartmentEmployees: (prefix: string) =>
    api.get(
      `/Assign/department-employees?prefix=${encodeURIComponent(prefix || "")}`,
    ),
  saveDepartment: (payload: {
    Department: string;
    DepartmentName?: string;
    Employees: string[];
  }) => api.post(`/Assign/save-department`, payload),
};

export const assignRoleAPI = {
  searchUsers: (prefix: string) =>
    api.get(`/AssignRole/users?prefix=${encodeURIComponent(prefix || "")}`),
  getUserEntries: (userCode: string) =>
    api.get(
      `/AssignRole/user-entries?userCode=${encodeURIComponent(userCode || "")}`,
    ),
  getBranches: () => api.get(`/AssignRole/branches`),
  getBranchEntries: (branch: string) =>
    api.get(
      `/AssignRole/branch-entries?branch=${encodeURIComponent(branch || "")}`,
    ),
  saveAssignRole: (payload: any) => api.post(`/AssignRole/save`, payload),
};

export default api;
