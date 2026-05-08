"use client";
import React, { useState, useEffect } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import DashboardLayout from "@/components/DashboardLayout";
import {
  Card,
  CardContent,
  Typography,
  Box,
  Container,
} from "@mui/material";
import Grid from "@mui/material/Grid";
import AccountBalanceIcon from "@mui/icons-material/AccountBalance";
import SearchIcon from "@mui/icons-material/Search";
import DownloadIcon from "@mui/icons-material/Download";

import Loader from "@/components/Uiparts/Loader";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import api from "@/lib/api";

type BankRow = {
  branch: string;
  docDate: string;
  docType: string;
  docNo: string;
  chequeNo: string;
  chequeDate: string;
  accountDesc: string;
  debitAmount: number;
  creditAmount: number;
  narration: string;
};

const schema = Yup.object({
  fromDate: Yup.string().required("From Date is required"),
  toDate: Yup.string().required("To Date is required"),
  accountCode: Yup.string().required("Account Code is required"),
  accountNo: Yup.string().required("Account No is required"),
});

export default function BankStatementPage() {
  const [loading, setLoading] = useState(false);
  const [accountCodes, setAccountCodes] = useState<
    { label: string; value: string }[]
  >([]);
  const [accountNos, setAccountNos] = useState<
    { label: string; value: string }[]
  >([]);
  const [rows, setRows] = useState<BankRow[]>([]);
  const [message, setMessage] = useState<string>("");

  // Fetch Account Codes
  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("/BankStatement/account-codes");
        const mapped = res.data?.map((a: any) => ({
          label: `${a.accountCode} - ${a.accountName?.trim?.() || ""}`,
          value: a.accountCode,
        }));
        setAccountCodes(mapped || []);
      } catch (err) {
        console.error("Error fetching account codes", err);
      }
    })();
  }, []);

  // Fetch Account Nos when code selected
  const fetchAccountNos = async (accountCode: string) => {
    try {
      setAccountNos([]);
      if (!accountCode) return;
      const res = await api.get(`/BankStatement/account-numbers/${accountCode}`);
      const mapped = res.data?.map((a: any) => ({
        label: a.accountNo,
        value: a.accountNo,
      }));
      setAccountNos(mapped || []);
    } catch (err) {
      console.error("Error fetching account numbers", err);
    }
  };

  // Fetch Report
  const fetchReport = async (values: any) => {
    setLoading(true);
    setMessage("");
    try {
      const res = await api.get("/BankStatement/statement", { params: values });
      const payload = res.data || {};
      const statementRows = payload.rows || payload.transactions || [];
      setRows(statementRows);
      if (statementRows.length === 0) {
        setMessage("No records found for the selected filters.");
      } else {
        setMessage("Statement loaded successfully.");
      }
    } catch (error: any) {
      const errorMsg = error?.response?.data?.message || "Failed to fetch bank statement.";
      setMessage(errorMsg);
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  // Export Excel
  const exportExcel = async (values: any) => {
    try {
      const res = await api.get("/BankStatement/export", {
        params: values,
        responseType: "blob",
      });
      const blob = new Blob([res.data], {
        type: "application/vnd.ms-excel",
      });
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute(
        "download",
        `BankStatement_${values.fromDate}_${values.toDate}.xls`
      );
      document.body.appendChild(link);
      link.click();
      link.remove();
      setMessage("Statement exported successfully");
    } catch {
      setMessage("Export failed");
    }
  };

  return (
    <DashboardLayout>
      <Container maxWidth="xl" sx={{ py: 1.5 }}>
        {/* Page Title */}
        <Box sx={{ mb: 1.5 }}>
          <Typography
            variant="h6"
            fontWeight="600"
            sx={{
              color: "#2c3e50",
              display: "flex",
              alignItems: "center",
              gap: 1,
              fontSize: "1.1rem",
            }}
          >
            <AccountBalanceIcon sx={{ fontSize: 22, color: "#667eea" }} />
            Bank Statement
          </Typography>
          <Typography
            variant="body2"
            sx={{
              color: "#6c757d",
              mt: 0.25,
              ml: 3.5,
              fontSize: "0.75rem",
            }}
          >
            View and export bank account statements
          </Typography>
        </Box>

        {/* Message Display */}
        {message && (
          <Card
            elevation={2}
            sx={{
              mb: 2,
              borderRadius: 1.5,
              borderLeft: message.includes("success") || message.includes("exported") ? "4px solid #10b981" : "4px solid #ef4444",
            }}
          >
            <CardContent sx={{ p: 2 }}>
              <Typography
                variant="body2"
                sx={{
                  color: message.includes("success") || message.includes("exported") ? "#10b981" : "#ef4444",
                  fontWeight: 600,
                }}
              >
                {message}
              </Typography>
            </CardContent>
          </Card>
        )}

        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            accountCode: "",
            accountNo: "",
          }}
          validationSchema={schema}
          onSubmit={async (values) => {
            await fetchReport(values);
          }}
        >
          {({ handleSubmit, values, setFieldValue }) => (
            <Form onSubmit={handleSubmit}>
              {/* Filter Card */}
              <Card elevation={2} sx={{ mb: 2, borderRadius: 1.5 }}>
                <CardContent sx={{ p: 2 }}>
                  <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ mb: 2, fontSize: "0.95rem" }}>
                    Statement Filters
                  </Typography>
                  <Grid container spacing={2}>
                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        From Date
                      </Typography>
                      <CustomDatePicker name="fromDate" />
                </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        To Date
                      </Typography>
                      <CustomDatePicker name="toDate" />
                </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        Account Code
                      </Typography>
                      <CustomSelect
                        name="accountCode"
                        options={accountCodes}
                        placeholder="Select Account Code"
                        onChange={(val) => {
                          setFieldValue("accountCode", val);
                          setFieldValue("accountNo", "");
                          fetchAccountNos(val);
                        }}
                      />
                </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        Account No
                      </Typography>
                      <CustomSelect
                        name="accountNo"
                        options={accountNos}
                        placeholder="Select Account No"
                        onChange={(val) => setFieldValue("accountNo", val)}
                      />
                </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        &nbsp;
                      </Typography>
                      <button
                        type="submit"
                        className="flex items-center justify-center gap-2 w-full px-4 py-2 bg-blue-600 hover:bg-blue-700 text-white text-sm font-medium rounded-md transition-colors duration-200 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2"
                      >
                        <SearchIcon sx={{ fontSize: 18 }} />
                        Show
                      </button>
                </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        &nbsp;
                      </Typography>
                      <button
                      type="button"
                      onClick={async () => {
                        await exportExcel(values);
                      }}
                        className="flex items-center justify-center gap-2 w-full px-4 py-2 bg-green-600 hover:bg-green-700 text-white text-sm font-medium rounded-md transition-colors duration-200 focus:outline-none focus:ring-2 focus:ring-green-500 focus:ring-offset-2"
                    >
                        <DownloadIcon sx={{ fontSize: 18 }} />
                      Export
                      </button>
                </Grid>
              </Grid>
                </CardContent>
              </Card>
            </Form>
          )}
        </Formik>

        {/* Bank Statement Table */}
        {rows.length > 0 && (
          <Card elevation={2} sx={{ borderRadius: 1.5, borderTop: "3px solid #667eea" }}>
            <CardContent sx={{ p: 0 }}>
              <Box
                sx={{
                  background: "linear-gradient(to right, #f8f9fa, #e9ecef)",
                  p: 1.5,
                  display: "flex",
                  alignItems: "center",
                  gap: 1,
                }}
              >
                <AccountBalanceIcon sx={{ fontSize: 20, color: "#667eea" }} />
                <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ fontSize: "0.95rem" }}>
                  Bank Statement
                </Typography>
              </Box>
              <Box sx={{ p: 1.5 }}>
                <Datatabel Rowdata={rows} />
              </Box>
            </CardContent>
          </Card>
        )}

        {rows.length === 0 && !loading && (
          <Card elevation={2} sx={{ borderRadius: 1.5, p: 4, textAlign: "center" }}>
            <Typography variant="body1" color="text.secondary">
              Please select filters and click Show to view the bank statement.
            </Typography>
          </Card>
        )}
      </Container>
      {loading && <Loader />}
    </DashboardLayout>
  );
}
