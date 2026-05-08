"use client";
import { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import { profileSchema } from "@/components/Form/validation";
import { MainLayout } from "@/components/Layout/MainLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import styles from "./style.module.css";
import { Grid, Modal, Box, Typography } from "@mui/material";
import CustomSearchInput from "@/components/Uiparts/Search";
import Loader from "@/components/Uiparts/Loader";
import { useAppSelector } from "@/store/hooks";
import Banner from "@/components/Uiparts/Banner";
import Link from "next/link";

interface UserProfile {
  emplid: string;
  username: string;
  emailid: string;
  mobile_no: string;
  birthdayalert?: string;
  department?: string;
}

interface MenuItem {
  text: string;
  formUrl: string;
}

const modalStyle = {
  position: "absolute" as const,
  top: "50%",
  left: "50%",
  transform: "translate(-50%, -50%)",
  width: 400,
  bgcolor: "background.paper",
  borderRadius: 2,
  boxShadow: 24,
  p: 4,
};

// 🗂️ Static Menu List (temporary, instead of API)
const staticMenuData: MenuItem[] = [
  { text: "Add-1019", formUrl: "Add-1019" },
  { text: "AdminBranchRequirement", formUrl: "AdminBranchRequirement" },
  {
    text: "AdminBranchRequirementApproval",
    formUrl: "AdminBranchRequirementApproval",
  },
  { text: "AdminWaterBillPanIndia", formUrl: "AdminWaterBillPanIndia" },
  { text: "BankStatement", formUrl: "BankStatement" },
  { text: "Billdispatch", formUrl: "Billdispatch" },
  { text: "BillingDashboard", formUrl: "BillingDashboard" },
  { text: "BookingReports", formUrl: "BookingReports" },
  { text: "BookingReportZone", formUrl: "BookingReportZone" },
  { text: "BranchAccess", formUrl: "BranchAccess" },
  { text: "CcpBarCode", formUrl: "CcpBarCode" },
  { text: "CcpBillDetail", formUrl: "CcpBillDetail" },
  { text: "CcpDocketPrint", formUrl: "CcpDocketPrint" },
  { text: "CCPTaxInvPrint", formUrl: "CCPTaxInvPrint" },
  { text: "Challan_del_IT", formUrl: "Challan_del_IT" },
  { text: "Challan_Update_IT", formUrl: "Challan_Update_IT" },
  { text: "ChangePassword", formUrl: "ChangePassword" },
  { text: "CLNRECUpdateSE", formUrl: "CLNRECUpdateSE" },
  { text: "CollectionAge", formUrl: "CollectionAge" },
  { text: "CommingStockReport", formUrl: "CommingStockReport" },
  { text: "ContraEntry", formUrl: "ContraEntry" },
  {
    text: "CustomerBookingRecieptReport",
    formUrl: "CustomerBookingRecieptReport",
  },
  { text: "dashboard", formUrl: "dashboard" },
  { text: "Deps_Report", formUrl: "Deps_Report" },
  { text: "DKTDeliverShow", formUrl: "DKTDeliverShow" },
  { text: "DocketDeleteOpr", formUrl: "DocketDeleteOpr" },
  { text: "DocketMaterial", formUrl: "DocketMaterial" },
  { text: "DocketRelIssue", formUrl: "DocketRelIssue" },
  { text: "DocketUpdationReport", formUrl: "DocketUpdationReport" },
  { text: "DressAssignApproval", formUrl: "DressAssignApproval" },
  { text: "Drs", formUrl: "Drs" },
  { text: "DWBUpdate_IT", formUrl: "DWBUpdate_IT" },
  { text: "Dwd", formUrl: "Dwd" },
  { text: "EmpDressCode", formUrl: "EmpDressCode" },
  { text: "EmployeeWisePendingPOD", formUrl: "EmployeeWisePendingPOD" },
  { text: "FleetReportForClnCreate", formUrl: "FleetReportForClnCreate" },
  { text: "FleetReport", formUrl: "FleetReport" },
  { text: "focDcoPrint", formUrl: "focDcoPrint" },
  { text: "frm_Foreman_mst", formUrl: "frm_Foreman_mst" },
  { text: "frmBillWriteOff", formUrl: "frmBillWriteOff" },
  { text: "frmBrokerApproval", formUrl: "frmBrokerApproval" },
  { text: "frmChallanInFleetReport", formUrl: "frmChallanInFleetReport" },
  { text: "frmConnectivityReport", formUrl: "frmConnectivityReport" },
  { text: "frmConvenienceApproval", formUrl: "frmConvenienceApproval" },
  {
    text: "frmCreditDashboard_Brn_And_Zn",
    formUrl: "frmCreditDashboard_Brn_And_Zn",
  },
  { text: "frmCsCodeIT", formUrl: "frmCsCodeIT" },
  {
    text: "frmCustomerAdviseAndRemarks",
    formUrl: "frmCustomerAdviseAndRemarks",
  },
  { text: "frmDocketPrint_New", formUrl: "frmDocketPrint_New" },
  { text: "frmDocketUpdate", formUrl: "frmDocketUpdate" },
  { text: "frmDummyFleet", formUrl: "frmDummyFleet" },
  { text: "frmDwbDataUpload", formUrl: "frmDwbDataUpload" },
  { text: "frmExistingTryEntry", formUrl: "frmExistingTryEntry" },
  { text: "frmFleetDailyReport", formUrl: "frmFleetDailyReport" },
  {
    text: "frmKRAActualDataNewMultipleselection",
    formUrl: "frmKRAActualDataNewMultipleselection",
  },
  { text: "frmKRARemarks", formUrl: "frmKRARemarks" },
  { text: "frmMiscAgeWise", formUrl: "frmMiscAgeWise" },
  { text: "frmMiscAgeWiseSir", formUrl: "frmMiscAgeWiseSir" },
  { text: "frmOtherBillingPartyChange", formUrl: "frmOtherBillingPartyChange" },
  { text: "frmPackagingChallan", formUrl: "frmPackagingChallan" },
  { text: "frmPackagingStockRegister", formUrl: "frmPackagingStockRegister" },
  { text: "frmPendingDRSList", formUrl: "frmPendingDRSList" },
  { text: "frmPODDownload", formUrl: "frmPODDownload" },
  { text: "frmpoddownloadbybill", formUrl: "frmpoddownloadbybill" },
  { text: "frmRemovedItfromChallan", formUrl: "frmRemovedItfromChallan" },
  {
    text: "frmTcsAmountAndAdvanceChange",
    formUrl: "frmTcsAmountAndAdvanceChange",
  },
  { text: "frmTCSdispatchRpt", formUrl: "frmTCSdispatchRpt" },
  { text: "frmTcsPodStatus", formUrl: "frmTcsPodStatus" },
  { text: "frmTCSPrintAndReport", formUrl: "frmTCSPrintAndReport" },
  { text: "frmTCSUpdateOpr", formUrl: "frmTCSUpdateOpr" },
  { text: "FrmTyrePurchaseReport", formUrl: "FrmTyrePurchaseReport" },
  { text: "FrmUserConveyanceReport", formUrl: "FrmUserConveyanceReport" },
  { text: "frmVehicleTrackingStatus", formUrl: "frmVehicleTrackingStatus" },
  {
    text: "fromGenerateEwayBillFromDocket",
    formUrl: "fromGenerateEwayBillFromDocket",
  },
  { text: "GSTBillRegister", formUrl: "GSTBillRegister" },
  { text: "InterBranchFundTransfer", formUrl: "InterBranchFundTransfer" },
  { text: "InvUpdateOpr", formUrl: "InvUpdateOpr" },
  { text: "JVPRINT", formUrl: "JVPRINT" },
  { text: "JVPRINTView", formUrl: "JVPRINTView" },
  { text: "Kantaweightupdate", formUrl: "Kantaweightupdate" },
  { text: "Ledger_1", formUrl: "Ledger_1" },
  { text: "LedgerCustomer", formUrl: "LedgerCustomer" },
  { text: "LiabilityEntry", formUrl: "LiabilityEntry" },
  { text: "LoadingSheet", formUrl: "LoadingSheet" },
  { text: "LOAReport", formUrl: "LOAReport" },
  { text: "login", formUrl: "login" },
  { text: "LoginForm", formUrl: "LoginForm" },
  { text: "MacAddress", formUrl: "MacAddress" },
  { text: "Menuitem", formUrl: "Menuitem" },
  { text: "NBCBillUpdate", formUrl: "NBCBillUpdate" },
  { text: "OutstandingAge_Kyb", formUrl: "OutstandingAge_Kyb" },
  { text: "OwnVehicalexp", formUrl: "OwnVehicalexp" },
  { text: "PaidReports", formUrl: "PaidReports" },
  { text: "PartMaster", formUrl: "PartMaster" },
  { text: "PodUploadPending", formUrl: "PodUploadPending" },
  {
    text: "PrintChallanacknowledgement",
    formUrl: "PrintChallanacknowledgement",
  },
  { text: "PrintLoa", formUrl: "PrintLoa" },
  { text: "RejectVoucher", formUrl: "RejectVoucher" },
  { text: "RentEntery", formUrl: "RentEntery" },
  { text: "reports", formUrl: "reports" },
  { text: "rptPODUploadPending", formUrl: "rptPODUploadPending" },
  { text: "rptTMLBillingReport", formUrl: "rptTMLBillingReport" },
  { text: "rptEInvoiceRegister", formUrl: "rptEInvoiceRegister" },
  { text: "StationaryAllocation", formUrl: "StationaryAllocation" },
  { text: "StationaryReport", formUrl: "StationaryReport" },
  { text: "StationaryStock", formUrl: "StationaryStock" },
  { text: "stock", formUrl: "stock" },
  { text: "SupplierPage", formUrl: "SupplierPage" },
  { text: "TCS_DISPATCH", formUrl: "TCS_DISPATCH" },
  { text: "Test", formUrl: "Test" },
  { text: "ThirdBranchPODDispatch", formUrl: "ThirdBranchPODDispatch" },
  { text: "TmlBillingReport", formUrl: "TmlBillingReport" },
  { text: "TyreAttachDetachRprt", formUrl: "TyreAttachDetachRprt" },
  { text: "UploadFiletoServer", formUrl: "UploadFiletoServer" },
  { text: "UploadFleetExpDtl", formUrl: "UploadFleetExpDtl" },
  { text: "UserContactdetail", formUrl: "UserContactdetail" },
  { text: "VehicalExpensesReport", formUrl: "VehicalExpensesReport" },
  { text: "VoucherPrintAccount", formUrl: "VoucherPrintAccount" },
  { text: "WeeklyWeightLoss", formUrl: "WeeklyWeightLoss" },
];

export default function Menuitem() {
  const [profile, setProfile] = useState<UserProfile | null>(null);
  const [showUpdateModal, setShowUpdateModal] = useState(false);
  const [showBirthdayModal, setShowBirthdayModal] = useState(false);
  const [menuQuery, setMenuQuery] = useState("");
  const [menuResults, setMenuResults] = useState<MenuItem[]>([]);
  const [loading, setLoading] = useState(false);
  const { user } = useAppSelector((state) => state.auth);
  const [bannerMsg, setBannerMsg] = useState<string | null>(null);
  const [bannerType, setBannerType] = useState<"success" | "error" | undefined>(
    undefined
  );

  const userCode = user?.branches?.map((branch) => branch?.code) || [];

  useEffect(() => {
    async function loadProfile() {
      setLoading(true);
      setBannerMsg(null);
      try {
        if (userCode) {
          const res = await fetch(
            `${process.env.NEXT_PUBLIC_BASE_URL}ProfileMenu/profile?userCode=${userCode}`
          );
          const data = await res.json();
          if (data.success) {
            const user = data.data;
            setProfile({
              emplid: user.emplid,
              username: user.userName,
              emailid: user.emailID || "",
              mobile_no: user.mobilE_NO || "",
              birthdayalert: user.birthdayalert,
              department: user.department,
            });
            if (!user.emailID || !user.mobilE_NO) {
              setShowUpdateModal(true);
            }
            if (user.birthdayalert === "Y") {
              setShowBirthdayModal(true);
            }
            setBannerMsg("Profile loaded successfully");
            setBannerType("success");
          } else {
            setBannerMsg(data.message || "Failed to fetch profile");
            setBannerType("error");
          }
        }
      } catch (err) {
        setBannerMsg("Something went wrong. Please try again later.");
        setBannerType("error");
      }
      setLoading(false);
    }
    loadProfile();
  }, []);

  // 🔍 Commented out dynamic API search logic
  /*
  useEffect(() => {
    if (!menuQuery) {
      setMenuResults([]);
      return;
    }
    const timeout = setTimeout(async () => {
      try {
        const res = await fetch(
          `${process.env.NEXT_PUBLIC_BASE_URL}ProfileMenu/menu/search?q=${menuQuery}`
        );
        const data = await res.json();
        if (data.success) setMenuResults(data.data);
      } catch (err) {
        console.error("Menu search error:", err);
      }
    }, 300);
    return () => clearTimeout(timeout);
  }, [menuQuery]);
  */

  // 🧩 Static search logic (filter from static data)
  useEffect(() => {
    if (!menuQuery.trim()) {
      setMenuResults([]);
      return;
    }
    const filtered = staticMenuData?.filter((m) =>
      m.text.toLowerCase().includes(menuQuery.toLowerCase())
    );
    setMenuResults(filtered);
  }, [menuQuery]);

  return (
    <MainLayout
      heading={`Welcome, ${profile?.username || "User"}`}
      className={styles.MenuLayout}
    >
      {bannerMsg && <Banner message={bannerMsg} type={bannerType} />}
      <div className="p-1 sm:p-4 md:p-6 lg:p-1 shadow-soft">
        <Grid
          className={styles.form}
          container
          rowSpacing={1}
          columnSpacing={{ xs: 1, sm: 2, md: 1 }}
        >
          {loading ? (
            <Loader />
          ) : (
            <>
              {/* 🎂 Birthday Modal */}
              <Modal
                open={showBirthdayModal}
                onClose={() => setShowBirthdayModal(false)}
              >
                <Box sx={modalStyle}>
                  <Typography variant="h6" component="h2">
                    🎉 Happy Birthday!
                  </Typography>
                  <Typography sx={{ mt: 3, mb: 3 }}>
                    {profile?.username}, we wish you a wonderful year ahead!
                  </Typography>
                  <Grid container>
                    <Grid size={{ xs: 12, sm: 12, md: 12 }}>
                      <div className={styles.Reset_btn}>
                        <CustomButton
                          onClick={() => setShowBirthdayModal(false)}
                          variant="contained"
                          sizes="medium"
                        >
                          Close
                        </CustomButton>
                      </div>
                    </Grid>
                  </Grid>
                </Box>
              </Modal>

              {/* ✏️ Update Profile Modal */}
              <Modal
                open={showUpdateModal}
                onClose={() => setShowUpdateModal(false)}
              >
                <Box sx={{ ...modalStyle, width: 500, marginBottom: "16px" }}>
                  <Typography
                    sx={{ marginBottom: "16px" }}
                    variant="h6"
                    component="h5"
                  >
                    Update Profile
                  </Typography>
                  {profile && (
                    <Formik
                      enableReinitialize
                      initialValues={{
                        emailid: profile.emailid || "",
                        mobile_no: profile.mobile_no || "",
                      }}
                      validationSchema={profileSchema}
                      onSubmit={async (
                        values,
                        { setSubmitting, setErrors }
                      ) => {
                        try {
                          const res = await fetch(
                            `${process.env.NEXT_PUBLIC_BASE_URL}ProfileMenu/profile`,
                            {
                              method: "POST",
                              headers: { "Content-Type": "application/json" },
                              body: JSON.stringify({
                                userCode,
                                email: values.emailid,
                                mobile: values.mobile_no,
                              }),
                            }
                          );
                          const data = await res.json();
                          if (data.success) {
                            setProfile({
                              ...profile,
                              emailid: values.emailid,
                              mobile_no: values.mobile_no,
                            });
                            setShowUpdateModal(false);
                          } else {
                            setErrors({ emailid: data.message });
                          }
                        } catch (err) {
                          console.error("Save profile error:", err);
                        }
                        setSubmitting(false);
                      }}
                    >
                      {({ isSubmitting }) => (
                        <Form>
                          <Grid container rowSpacing={3}>
                            <Grid size={{ xs: 12 }}>
                              <div className={styles.input_div}>
                                <FieldLabel>Email</FieldLabel>
                                <CustomInput
                                  name="emailid"
                                  placeholder="Email"
                                  sizes="medium"
                                  type="email"
                                />
                              </div>
                            </Grid>
                            <Grid size={{ xs: 12 }}>
                              <div className={styles.input_div}>
                                <FieldLabel>Phone No</FieldLabel>
                                <CustomInput
                                  sizes="medium"
                                  name="mobile_no"
                                  placeholder="Phone No"
                                  type="text"
                                />
                              </div>
                            </Grid>
                            <Grid size={{ xs: 6 }}>
                              <CustomButton
                                sizes="medium"
                                type="submit"
                                disabled={isSubmitting}
                              >
                                Submit
                              </CustomButton>
                            </Grid>
                            <Grid size={{ xs: 6 }}>
                              <CustomButton
                                variant="contained"
                                sizes="medium"
                                onClick={() => setShowUpdateModal(false)}
                              >
                                Cancel
                              </CustomButton>
                            </Grid>
                          </Grid>
                        </Form>
                      )}
                    </Formik>
                  )}
                </Box>
              </Modal>

              {/* 🔍 Menu Search */}
              <Grid size={{ xs: 12 }}>
                <div className={styles.input_div}>
                  <FieldLabel>Search Menu</FieldLabel>
                  <CustomSearchInput
                    name=""
                    sizes="medium"
                    value={menuQuery}
                    onChange={(e) => setMenuQuery(e.target.value)}
                    placeholder="Search Menu..."
                  />
                  {menuResults.length > 0 && (
                    <ul className={styles.searchResults}>
                      {menuResults.map((m, idx) => (
                        <li key={idx}>
                          <Link
                            href={`/${m.formUrl}`}
                            className={styles.menuLink}
                          >
                            {m.text}
                          </Link>
                        </li>
                      ))}
                    </ul>
                  )}
                </div>
              </Grid>
            </>
          )}
        </Grid>
      </div>
    </MainLayout>
  );
}
