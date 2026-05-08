// "use client";

// import React, { useEffect, useState } from "react";
// import { Formik, Form } from "formik";
// import Grid from "@mui/material/Grid";
// import Paper from "@mui/material/Paper";
// import Typography from "@mui/material/Typography";

// import DashboardLayout from "@/components/DashboardLayout";
// import FieldLabel from "@/components/Uiparts/FieldLabel";
// import CustomInput from "@/components/Uiparts/CustomInput";
// import CustomSelect from "@/components/Uiparts/CustomSelect";
// import CustomButton from "@/components/Uiparts/CustomButton/Button";
// import Banner from "@/components/Uiparts/Banner";
// import Loader from "@/components/Uiparts/Loader";

// import { API_BASE_URL } from "@/config/api";

// type EmployeeInfo = {
//   businessUnit: string;
//   firstName: string;
//   middleName: string;
//   lastName: string;
//   employeeCode: string;
// };

// type FormValues = {
//   loanType: string;
//   remarks: string;
//   ifsc: string;
//   bankName: string;
//   bankBranch: string;
//   accountNumber: string;
//   amount: string;
//   document: File | null;
// };

// const INITIAL_VALUES: FormValues = {
//   loanType: "",
//   remarks: "",
//   ifsc: "",
//   bankName: "",
//   bankBranch: "",
//   accountNumber: "",
//   amount: "",
//   document: null,
// };

// export default function LoanApplicationPage() {
//   const [employee, setEmployee] = useState<EmployeeInfo | null>(null);
//   const [loading, setLoading] = useState(false);
//   const [banner, setBanner] = useState<{
//     message: string;
//     type: "success" | "error" | "info";
//   } | null>(null);

//   /* 🔹 Fetch logged-in employee details */
//   useEffect(() => {
//     const fetchEmployee = async () => {
//       try {
//         setLoading(true);
//         const res = await fetch(`${API_BASE_URL}employee/me`, {
//           credentials: "include",
//         });
//         if (!res.ok) throw new Error("Failed to load employee details");
//         const data = await res.json();
//         setEmployee(data);
//       } catch (err: any) {
//         setBanner({
//           message: err?.message || "Unable to fetch employee details",
//           type: "error",
//         });
//       } finally {
//         setLoading(false);
//       }
//     };
//     fetchEmployee();
//   }, []);
//   const fetchBankByIFSC = async (
//   ifsc: string,
//   setFieldValue: any
// ) => {
//   if (ifsc.length !== 11) {
//     setFieldValue("bankName", "");
//     setFieldValue("bankBranch", "");
//     return;
//   }

//   try {
//     const res = await fetch(`https://ifsc.razorpay.com/${ifsc}`);
//     if (!res.ok) throw new Error("Invalid IFSC");

//     const data = await res.json();

//     setFieldValue("bankName", data.BANK || "");
//     setFieldValue("bankBranch", data.BRANCH || "");
//   } catch {
//     setFieldValue("bankName", "");
//     setFieldValue("bankBranch", "");
//   }
// };


//   return (
//     <DashboardLayout>
//       <div className="p-6">
//         <Typography variant="h6" sx={{ mb: 2 }}>
//           Loan Application (2.2.1)
//         </Typography>

//         {banner && <Banner message={banner.message} type={banner.type} />}
//         {loading && <Loader />}

//         <Formik
//           initialValues={INITIAL_VALUES}
//           onSubmit={async (values, { setSubmitting, resetForm }) => {
//             try {
//               setLoading(true);
//               setBanner(null);

//               const formData = new FormData();
//               Object.entries(values).forEach(([key, value]) => {
//                 if (value !== null) {
//                   formData.append(key, value as any);
//                 }
//               });

//               const res = await fetch(
//                 `${API_BASE_URL}loan-application/submit`,
//                 {
//                   method: "POST",
//                   body: formData,
//                 }
//               );

//               if (!res.ok) throw new Error("Loan submission failed");

//               setBanner({
//                 message: "Loan application submitted successfully",
//                 type: "success",
//               });

//               resetForm();
//             } catch (err: any) {
//               setBanner({
//                 message: err?.message || "Submission error",
//                 type: "error",
//               });
//             } finally {
//               setLoading(false);
//               setSubmitting(false);
//             }
//           }}
//         >
//           {({ values, setFieldValue }) => (
//             <Form>
//               <Paper variant="outlined" sx={{ p: 2 }}>
//                 <Typography variant="subtitle1" sx={{ mb: 2 }}>
//                   Primary Information
//                 </Typography>

//                 {/* 🔹 Employee Details (Read Only) */}
//                 <Grid container spacing={2}>
//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>Business Unit</FieldLabel>
//                     <CustomInput
//   name="businessUnit"
//   value="Vinsum Axpress India Pvt. Ltd."
//   disabled
// />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>First Name</FieldLabel>
//                     <CustomInput
//                       name="firstName"
//                     //   value={employee?.firstName || ""}
//                     value = "Utkarsh"
//                       disabled
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>Middle Name</FieldLabel>
//                     <CustomInput
//                       name="middleName"
//                       value={employee?.middleName || ""}
//                       disabled
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>Last Name</FieldLabel>
//                     <CustomInput
//                       name="lastName"
//                     //   value={employee?.lastName || ""}
//                     value="Suryawanshi"
//                       disabled
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>Employee Code</FieldLabel>
//                     <CustomInput
//                       name="employeeCode"
//                     //   value={employee?.employeeCode || ""}
//                     value = "62308"
//                       disabled
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>Loan Type</FieldLabel>
//                     <CustomSelect
//                       name="loanType"
//                       value={values.loanType}
//                       options={[
//                         { label: "Select", value: "" }, 
//                         { label: "LOAN ADVANCE>AGAINST SALARY EMI", value: "LOAN ADVANCE>AGAINST SALARY EMI" },
//                         { label: "PENALTY>COMPANY PENALTY", value: "PENALTY>COMPANY PENALTY" },
//                         { label: "SALARY ADVANCE>AGAINST SALARY", value: "SALARY ADVANCE>AGAINST SALARY" },
//                       ]}
//                       onChange={(val: string) =>
//                         setFieldValue("loanType", val)
//                       }
//                     />
//                   </Grid>
//                 </Grid>

               

//                 <Grid container spacing={2} sx={{ mt: 1 }}>
//                   <Grid size={{ xs: 12 }}>
//                     <FieldLabel>Remarks / Purpose of Loan</FieldLabel>
//                    <CustomInput
//   name="remarks"
//   placeholder="Please enter at least 250 characters here describing your loan requirement."
//   value={values.remarks}
//   onChange={(e) =>
//     setFieldValue("remarks", e.target.value)
//   }
// />
//                   </Grid>
//                 </Grid>

                

//                 <Grid container spacing={2} sx={{ mt: 1 }}>
//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>IFSC Code</FieldLabel>
//                     <CustomInput
//   name="ifsc"
//   value={values.ifsc}
//   onChange={(e) => {
//     const val = e.target.value.toUpperCase();
//     setFieldValue("ifsc", val);
//     fetchBankByIFSC(val, setFieldValue);
//   }}
// />

//                   </Grid>

//                   <Grid size={{ xs: 12, md: 3 }}>
//                     <FieldLabel>Bank Name</FieldLabel>
//                     <CustomInput
//                       name="bankName"
//                       value={values.bankName}
//                       disabled
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 3 }}>
//                     <FieldLabel>Bank Branch</FieldLabel>
//                     <CustomInput
//                       name="bankBranch"
//                       value={values.bankBranch}
//                       disabled
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>Account Number</FieldLabel>
//                     <CustomInput
//                       name="accountNumber"
//                       value={values.accountNumber}
//                       onChange={(e) =>
//                         setFieldValue("accountNumber", e.target.value)
//                       }
//                     />
//                   </Grid>    

//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>Amount</FieldLabel>
//                     <CustomInput
//                       type="number"
//                       name="amount"
//                       value={values.amount}
//                       onChange={(e) =>
//                         setFieldValue("amount", e.target.value)
//                       }
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 4 }}>
//                     <FieldLabel>Upload Document</FieldLabel>
//                     <input
//                       type="file"
//                       onChange={(e) =>
//                         setFieldValue(
//                           "document",
//                           e.currentTarget.files?.[0] || null
//                         )
//                       }
//                     />
//                   </Grid>
//                 </Grid>

//                 {/* 🔹 Action Buttons */}
//                 <Grid
//                   container
//                   spacing={2}
//                   sx={{ mt: 3, justifyContent: "center" }}
//                 >
//                   <CustomButton type="submit">Submit</CustomButton>
//                   <CustomButton
//                     type="button"
//                     color="warning"
//                     onClick={() => window.location.reload()}
//                   >
//                     Clear
//                   </CustomButton>
//                 </Grid>
//               </Paper>
//             </Form>
//           )}
//         </Formik>
//       </div>
//     </DashboardLayout>
//   );
// }




// "use client";

// import React, { useEffect, useState } from "react";
// import { Formik, Form } from "formik";
// import Grid from "@mui/material/Grid";
// import Paper from "@mui/material/Paper";
// import Typography from "@mui/material/Typography";

// import DashboardLayout from "@/components/DashboardLayout";
// import FieldLabel from "@/components/Uiparts/FieldLabel";
// import CustomInput from "@/components/Uiparts/CustomInput";
// import CustomSelect from "@/components/Uiparts/CustomSelect";
// import CustomButton from "@/components/Uiparts/CustomButton/Button";
// import Banner from "@/components/Uiparts/Banner";
// import Loader from "@/components/Uiparts/Loader";
// import UploadFileIcon from "@mui/icons-material/UploadFile";


// import { API_BASE_URL } from "@/config/api";

// /* ---------------- TYPES ---------------- */

// type FormValues = {
//   loanType: string;
//   remarks: string;
//   ifsc: string;
//   bankName: string;
//   bankBranch: string;
//   accountNumber: string;
//   amount: string;
//   document: File | null;
// };

// const INITIAL_VALUES: FormValues = {
//   loanType: "",
//   remarks: "",
//   ifsc: "",
//   bankName: "",
//   bankBranch: "",
//   accountNumber: "",
//   amount: "",
//   document: null,
// };

// /* ---------------- COMPONENT ---------------- */

// export default function LoanApplicationPage() {
//   const [loading, setLoading] = useState(false);
//   const [banner, setBanner] = useState<{
//     message: string;
//     type: "success" | "error" | "info";
//   } | null>(null);

//   /* ---------- IFSC → BANK AUTO FETCH ---------- */
//   const fetchBankByIFSC = async (
//     ifsc: string,
//     setFieldValue: any
//   ) => {
//     if (ifsc.length !== 11) {
//       setFieldValue("bankName", "");
//       setFieldValue("bankBranch", "");
//       return;
//     }

//     try {
//       const res = await fetch(`https://ifsc.razorpay.com/${ifsc}`);
//       if (!res.ok) throw new Error("Invalid IFSC");

//       const data = await res.json();
//       setFieldValue("bankName", data.BANK || "");
//       setFieldValue("bankBranch", data.BRANCH || "");
//     } catch {
//       setFieldValue("bankName", "");
//       setFieldValue("bankBranch", "");
//     }
//   };

//   return (
//     <DashboardLayout>
//       <div className="p-6">

//         {/* ================= PAGE HEADER ================= */}
//         <Paper
//           elevation={1}
//           sx={{
//             mb: 2,
//             p: 2,
//             display: "flex",
//             justifyContent: "space-between",
//             alignItems: "center",
//             borderLeft: "5px solid #1976d2",
//           }}
//         >
//           <div>
//             <Typography variant="h6">Loan Application</Typography>
//             <Typography variant="caption" color="text.secondary">
//               Module Code: 2.2.1
//             </Typography>
//           </div>

//           <CustomButton size="small">Download User Manual</CustomButton>
//         </Paper>

//         {banner && <Banner message={banner.message} type={banner.type} />}
//         {loading && <Loader />}

//         {/* ================= FORM ================= */}
//         <Formik
//           initialValues={INITIAL_VALUES}
//           onSubmit={async (values, { resetForm }) => {
//             try {
//               setLoading(true);
//               setBanner(null);

//               const formData = new FormData();
//               Object.entries(values).forEach(([k, v]) => {
//                 if (v !== null) formData.append(k, v as any);
//               });

//               const res = await fetch(
//                 `${API_BASE_URL}loan-application/submit`,
//                 { method: "POST", body: formData }
//               );

//               if (!res.ok) throw new Error("Submission failed");

//               setBanner({
//                 message: "Loan application submitted successfully",
//                 type: "success",
//               });

//               resetForm();
//             } catch (err: any) {
//               setBanner({
//                 message: err?.message || "Submission error",
//                 type: "error",
//               });
//             } finally {
//               setLoading(false);
//             }
//           }}
//         >
//           {({ values, setFieldValue }) => (
//             <Form>

//               {/* ================= PRIMARY INFO ================= */}
//               <Paper
//                 variant="outlined"
//                 sx={{
//                   p: 2,
//                   borderRadius: 2,
//                   boxShadow: "0 2px 10px rgba(0,0,0,0.05)",
//                 }}
//               >
//                 <Typography
//                   variant="subtitle1"
//                   sx={{
//                     mb: 2,
//                     fontWeight: 600,
//                     borderBottom: "1px solid #e0e0e0",
//                     pb: 1,
//                   }}
//                 >
//                   Primary Information
//                 </Typography>

//                 {/* ---------- EMPLOYEE DETAILS ---------- */}
//                 <Paper
//                   variant="outlined"
//                   sx={{ p: 2, mb: 2, backgroundColor: "#f9fafb" }}
//                 >
//                   <Grid container spacing={2}>
//                     <Grid size={{ xs: 12, md: 2 }}>
//                       <FieldLabel>Business Unit</FieldLabel>
//                       <CustomInput
//                         name="businessUnit"
//                         value="Vinsum Axpress India Pvt. Ltd."
//                         disabled
//                       />
//                     </Grid>

//                     <Grid size={{ xs: 12, md: 2 }}>
//                       <FieldLabel>First Name</FieldLabel>
//                       <CustomInput name="firstName" value="Utkarsh" disabled />
//                     </Grid>

//                     <Grid size={{ xs: 12, md: 2 }}>
//                       <FieldLabel>Middle Name</FieldLabel>
//                       <CustomInput name="middleName" value="" disabled />
//                     </Grid>

//                     <Grid size={{ xs: 12, md: 2 }}>
//                       <FieldLabel>Last Name</FieldLabel>
//                       <CustomInput name="lastName" value="Suryawanshi" disabled />
//                     </Grid>

//                     <Grid size={{ xs: 12, md: 2 }}>
//                       <FieldLabel>Employee Code</FieldLabel>
//                       <CustomInput name="employeeCode" value="62308" disabled />
//                     </Grid>

//                     <Grid size={{ xs: 12, md: 2 }}>
//                       <FieldLabel>
//                         Loan Type <span style={{ color: "red" }}>*</span>
//                       </FieldLabel>
//                       <CustomSelect
//                         name="loanType"
//                         value={values.loanType}
//                         options={[
//                           { label: "Select", value: "" },
//                           {
//                             label: "LOAN ADVANCE > AGAINST SALARY EMI",
//                             value: "LOAN ADVANCE>AGAINST SALARY EMI",
//                           },
//                           {
//                             label: "PENALTY > COMPANY PENALTY",
//                             value: "PENALTY>COMPANY PENALTY",
//                           },
//                           {
//                             label: "SALARY ADVANCE > AGAINST SALARY",
//                             value: "SALARY ADVANCE>AGAINST SALARY",
//                           },
//                         ]}
//                         onChange={(v) => setFieldValue("loanType", v)}
//                       />
//                     </Grid>
//                   </Grid>
//                 </Paper>

//                 {/* ---------- REMARKS ---------- */}
//                 <Grid container spacing={2}>
//                   <Grid size={{ xs: 12 }}>
//                     <FieldLabel>Remarks / Purpose of Loan</FieldLabel>
//                     <CustomInput
//                       name="remarks"
//                       placeholder="Please enter at least 250 characters describing your loan requirement"
//                       value={values.remarks}
//                       onChange={(e) =>
//                         setFieldValue("remarks", e.target.value)
//                       }
//                     />
//                     <Typography variant="caption" color="text.secondary">
//                       Minimum 250 characters required
//                     </Typography>
//                   </Grid>
//                 </Grid>

//                 {/* ---------- BANK DETAILS ---------- */}
//                 <Grid container spacing={2} sx={{ mt: 1 }}>
//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>
//                       IFSC Code{" "}
//                       {/* <span style={{ color: "#1976d2" }}>
//                         (Auto fetch bank)
//                       </span> */}
//                     </FieldLabel>
//                     <CustomInput
//                       name="ifsc"
//                       value={values.ifsc}
//                       onChange={(e) => {
//                         const val = e.target.value.toUpperCase();
//                         setFieldValue("ifsc", val);
//                         fetchBankByIFSC(val, setFieldValue);
//                       }}
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 3 }}>
//                     <FieldLabel>Bank Name</FieldLabel>
//                     <CustomInput
//                       name="bankName"
//                       value={values.bankName}
//                       disabled
//                       style={{ backgroundColor: "#f1f3f4" }}
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 3 }}>
//                     <FieldLabel>Bank Branch</FieldLabel>
//                     <CustomInput
//                       name="bankBranch"
//                       value={values.bankBranch}
//                       disabled
//                       style={{ backgroundColor: "#f1f3f4" }}
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>Account Number</FieldLabel>
//                     <CustomInput
//                       name="accountNumber"
//                       value={values.accountNumber}
//                       onChange={(e) =>
//                         setFieldValue("accountNumber", e.target.value)
//                       }
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 2 }}>
//                     <FieldLabel>Amount</FieldLabel>
//                     <CustomInput
//                       type="number"
//                       name="amount"
//                       placeholder="₹ Amount"
//                       value={values.amount}
//                       onChange={(e) =>
//                         setFieldValue("amount", e.target.value)
//                       }
//                     />
//                   </Grid>

//                   <Grid size={{ xs: 12, md: 4 }}>
//                     {/* <FieldLabel>Upload Document</FieldLabel> */}
//                    <label htmlFor="loan-doc-upload">
//     <CustomButton
//       component="span"
//       startIcon={<UploadFileIcon />}
//     >
//       Upload File
//     </CustomButton>
//   </label>

//   <input
//     id="loan-doc-upload"
//     type="file"
//     hidden
//     onChange={(e) =>
//       setFieldValue(
//         "document",
//         e.currentTarget.files?.[0] || null
//       )
//     }
//   />

//   {values.document && (
//     <Typography variant="caption" sx={{ ml: 1 }}>
//       {values.document.name}
//     </Typography>
//   )}

//                   </Grid>
//                 </Grid>

//                 {/* ---------- FOOTER ACTIONS ---------- */}
//                 <Paper
//                   elevation={0}
//                   sx={{
//                     mt: 3,
//                     p: 2,
//                     display: "flex",
//                     justifyContent: "center",
//                     gap: 2,
//                     backgroundColor: "#fafafa",
//                     borderTop: "1px solid #e0e0e0",
//                   }}
//                 >
//                   <CustomButton type="submit" color="success">
//                     Submit
//                   </CustomButton>

//                   <CustomButton type="button" color="warning">
//                     Update
//                   </CustomButton>

//                   <CustomButton
//                     type="button"
//                     color="error"
//                     onClick={() => window.location.reload()}
//                   >
//                     Clear
//                   </CustomButton>
//                 </Paper>
//               </Paper>
//             </Form>
//           )}
//         </Formik>
//       </div>
//     </DashboardLayout>
//   );
// }




"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import Grid from "@mui/material/Grid";
import Paper from "@mui/material/Paper";
import Typography from "@mui/material/Typography";
import UploadFileIcon from "@mui/icons-material/UploadFile";

import DashboardLayout from "@/components/DashboardLayout";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Banner from "@/components/Uiparts/Banner";
import Loader from "@/components/Uiparts/Loader";

import { API_BASE_URL } from "@/config/api";

/* ---------------- TYPES ---------------- */

type FormValues = {
  loanType: string;
  remarks: string;
  ifsc: string;
  bankName: string;
  bankBranch: string;
  accountNumber: string;
  amount: string;
  document: File | null;
};

const INITIAL_VALUES: FormValues = {
  loanType: "NOTHING SELECTED",
  remarks: "",
  ifsc: "",
  bankName: "",
  bankBranch: "",
  accountNumber: "",
  amount: "",
  document: null,
};




export default function LoanApplicationPage() {
  const [loading, setLoading] = useState(false);
  const [banner, setBanner] = useState<{
    message: string;
    type: "success" | "error" | "info";
  } | null>(null);

  /* ---------- IFSC → BANK AUTO FETCH ---------- */
  const fetchBankByIFSC = async (ifsc: string, setFieldValue: any) => {
    if (ifsc.length !== 11) {
      setFieldValue("bankName", "");
      setFieldValue("bankBranch", "");
      return;
    }

    try {
      const res = await fetch(`https://ifsc.razorpay.com/${ifsc}`);
      if (!res.ok) throw new Error("Invalid IFSC");
      const data = await res.json();

      setFieldValue("bankName", data.BANK || "");
      setFieldValue("bankBranch", data.BRANCH || "");
    } catch {
      setFieldValue("bankName", "");
      setFieldValue("bankBranch", "");
    }
  };

  return (
    <DashboardLayout>
      <div className="p-6">

        {/* ================= HEADER ================= */}
        <Paper
          elevation={1}
          sx={{
            mb: 2,
            p: 2,
            display: "flex",
            justifyContent: "space-between",
            alignItems: "center",
            borderLeft: "5px solid #1976d2",
          }}
        >
          <div>
            <Typography variant="h6">Loan Application</Typography>
            <Typography variant="caption" color="text.secondary">
              Module Code: 2.2.1
            </Typography>
          </div>
          <CustomButton size="small">Download User Manual</CustomButton>
        </Paper>

        {banner && <Banner message={banner.message} type={banner.type} />}
        {loading && <Loader />}

        <Formik
          initialValues={INITIAL_VALUES}
          onSubmit={async (values, { resetForm }) => {
            try {
              setLoading(true);
              setBanner(null);

              const formData = new FormData();
              Object.entries(values).forEach(([k, v]) => {
                if (v !== null) formData.append(k, v as any);
              });

              const res = await fetch(
                `${API_BASE_URL}loan-application/submit`,
                { method: "POST", body: formData }
              );

              if (!res.ok) throw new Error("Submission failed");

              setBanner({
                message: "Loan application submitted successfully",
                type: "success",
              });

              resetForm();
            } catch (err: any) {
              setBanner({
                message: err?.message || "Submission error",
                type: "error",
              });
            } finally {
              setLoading(false);
            }
          }}
        >
          {({ values, setFieldValue }) => (
            <Form>

              {/* ================= PRIMARY INFORMATION ================= */}
              <Paper variant="outlined" sx={{ p: 2, mb: 3 }}>
                <Typography
                  variant="subtitle1"
                  sx={{ mb: 2, fontWeight: 600, borderBottom: "1px solid #e0e0e0", pb: 1 }}
                >
                  Primary Information
                </Typography>

                <Paper variant="outlined" sx={{ p: 2, backgroundColor: "#f9fafb" }}>
                  <Grid container spacing={2}>
                    <Grid size={{ xs: 12, md: 2 }}>
                      <FieldLabel>Business Unit</FieldLabel>
                      <CustomInput name="businessUnit" value="Vinsum Axpress India Pvt. Ltd." disabled />
                    </Grid>

                    <Grid size={{ xs: 12, md: 2 }}>
                      <FieldLabel>First Name</FieldLabel>
                      <CustomInput name="firstName" value="Virendra" disabled />
                    </Grid>

                    <Grid size={{ xs: 12, md: 2 }}>
                      <FieldLabel>Middle Name</FieldLabel>
                      <CustomInput name="middleName" value="Kumar" disabled />
                    </Grid>

                    <Grid size={{ xs: 12, md: 2 }}>
                      <FieldLabel>Last Name</FieldLabel>
                      <CustomInput name="lastName" value="Mishra" disabled />
                    </Grid>

                    <Grid size={{ xs: 12, md: 2 }}>
                      <FieldLabel>Employee Code</FieldLabel>
                      <CustomInput name="employeeCode" value="62199" disabled />
                    </Grid>

                    <Grid size={{ xs: 12, md: 2 }}>
                      <FieldLabel>
                        Loan Type <span style={{ color: "red" }}>*</span>
                      </FieldLabel>
                      <CustomSelect
                        name="loanType"
                        value={values.loanType}

                        options={[
                        
                          { label: "NOTHING SELECTED", value: "NOTHING SELECTED"},
                          { label: "LOAN ADVANCE > AGAINST SALARY EMI", value: "LOAN ADVANCE>AGAINST SALARY EMI" },
                          { label: "PENALTY > COMPANY PENALTY", value: "PENALTY>COMPANY PENALTY" },
                          { label: "SALARY ADVANCE > AGAINST SALARY", value: "SALARY ADVANCE>AGAINST SALARY" },
                        ]}
                        onChange={(v) => setFieldValue("loanType", v)}
                      />
                      
                    </Grid>
                  </Grid>
                </Paper>
              </Paper>

              {/* ================= REMARKS / PURPOSE ================= */}
              <Paper variant="outlined" sx={{ p: 2, mb: 3 }}>
                <Typography
                  variant="subtitle1"
                  sx={{ mb: 2, fontWeight: 600, borderBottom: "1px solid #e0e0e0", pb: 1 }}
                >
                  Remarks / Purpose of Loan
                </Typography>

        <CustomInput
  name="remarks"
  placeholder="Please enter at least 250 characters describing your loan requirement"
  value={values.remarks}
  onChange={(e) => setFieldValue("remarks", e.target.value)}
  style={{
    height: "120px",
  }}
/>

                <Typography variant="caption" color="text.secondary">
                  Minimum 250 characters required
                </Typography>
              </Paper>

              {/* ================= BANK DETAILS ================= */}
              <Paper variant="outlined" sx={{ p: 2 }}>
                <Typography
                  variant="subtitle1"
                  sx={{ mb: 2, fontWeight: 600, borderBottom: "1px solid #e0e0e0", pb: 1 }}
                >
                  Bank Details
                </Typography>

                <Grid container spacing={2}>
                  <Grid size={{ xs: 12, md: 2 }}>
                    <FieldLabel>IFSC Code</FieldLabel>
                    <CustomInput
                      name="ifsc"
                      value={values.ifsc}
                      onChange={(e) => {
                        const val = e.target.value.toUpperCase();
                        setFieldValue("ifsc", val);
                        fetchBankByIFSC(val, setFieldValue);
                      }}
                    />
                  </Grid>

                  <Grid size={{ xs: 12, md: 3 }}>
                    <FieldLabel>Bank Name</FieldLabel>
                    <CustomInput name="bankName" value={values.bankName} disabled />
                  </Grid>

                  <Grid size={{ xs: 12, md: 3 }}>
                    <FieldLabel>Bank Branch</FieldLabel>
                    <CustomInput name="bankBranch" value={values.bankBranch} disabled />
                  </Grid>

                  <Grid size={{ xs: 12, md: 2 }}>
                    <FieldLabel>Account Number</FieldLabel>
                    <CustomInput
                      name="accountNumber"
                      value={values.accountNumber}
                      onChange={(e) => setFieldValue("accountNumber", e.target.value)}
                    />
                  </Grid>

                  <Grid size={{ xs: 12, md: 2 }}>
                    <FieldLabel>Amount</FieldLabel>
                    <CustomInput
                      type="number"
                      name="amount"
                      value={values.amount}
                      onChange={(e) => setFieldValue("amount", e.target.value)}
                    />
                  </Grid>

                  <Grid size={{ xs: 12, md: 4 }}>
                    <FieldLabel>Upload Document</FieldLabel>
                    <label htmlFor="loan-doc-upload">
                      <CustomButton component="span" startIcon={<UploadFileIcon />}>
                        Upload File
                      </CustomButton>
                    </label>

                    <input
                      id="loan-doc-upload"
                      type="file"
                      hidden
                      onChange={(e) =>
                        setFieldValue("document", e.currentTarget.files?.[0] || null)
                      }
                    />

                    {values.document && (
                      <Typography variant="caption" sx={{ ml: 1 }}>
                        {values.document.name}
                      </Typography>
                    )}
                  </Grid>
                </Grid>
              </Paper>

              {/* ================= FOOTER ================= */}
              <Paper
                elevation={0}
                sx={{
                  mt: 3,
                  p: 2,
                  display: "flex",
                  justifyContent: "center",
                  gap: 2,
                  backgroundColor: "#fafafa",
                  borderTop: "1px solid #e0e0e0",
                }}
              >
                <CustomButton type="submit" color="success">Submit</CustomButton>
                <CustomButton type="button" color="warning">Update</CustomButton>
                <CustomButton type="button" color="error" onClick={() => window.location.reload()}>
                  Clear
                </CustomButton>
              </Paper>

            </Form>
          )}
        </Formik>
      </div>
    </DashboardLayout>
  );
}
