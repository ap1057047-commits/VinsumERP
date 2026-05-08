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
  TextField,
} from "@mui/material";
import Grid from "@mui/material/Grid";
import ReceiptIcon from "@mui/icons-material/Receipt";
import SearchIcon from "@mui/icons-material/Search";
import PrintIcon from "@mui/icons-material/Print";

import Loader from "@/components/Uiparts/Loader";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import api from "@/lib/api";

type DispatchRow = {
  invoiceNo: string;
  branch: string;
  customerName: string;
  date: string;
  taxes: number;
  totalAmount: number;
};

const schema = Yup.object({
  date: Yup.string().required("Dispatch Date is required"),
  branch: Yup.string().required("Branch is required"),
});

export default function BillDispatchPrintPage() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<{ label: string; value: string }[]>(
    []
  );
  const [rows, setRows] = useState<DispatchRow[]>([]);
  const [summary, setSummary] = useState<any>(null);
  const [message, setMessage] = useState<string>("");
  const [dispatchNo, setDispatchNo] = useState<string>("");

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("BillDispatch/branches");
        const mapped = res.data?.map((b: any) => ({
          label: `${b.branchCode} - ${b.branchName}`,
          value: b.branchCode,
        }));
        setBranches(mapped || []);
      } catch (err) {
        console.error("Error fetching branches", err);
      }
    })();
  }, []);

  const fetchReport = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("BillDispatch/dispatch-details", { params: values });
      setSummary(res.data || null);
      setRows(res.data?.rows || []);
    } finally {
      setLoading(false);
    }
  };

  const fetchByDispatchNo = async (dispatchNo: string) => {
    if (!dispatchNo) {
      setMessage("Enter a Bill Dispatch No");
      return;
    }
    setLoading(true);
    setMessage("");
    try {
      const res = await api.get(`BillDispatch/dispatch-by-no/${dispatchNo}`);
      setSummary(res.data?.summary || null);
      setRows(res?.data?.invoices || []);
    } catch (err) {
      setMessage("Failed to fetch dispatch details");
    } finally {
      setLoading(false);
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
            <ReceiptIcon sx={{ fontSize: 22, color: "#667eea" }} />
            Bill Dispatch Print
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
            View and print bill dispatch reports
          </Typography>
        </Box>

        {/* Message Display */}
        {message && (
          <Card
            elevation={2}
            sx={{
              mb: 2,
              borderRadius: 1.5,
              borderLeft: message.includes("success") ? "4px solid #10b981" : "4px solid #ef4444",
            }}
          >
            <CardContent sx={{ p: 2 }}>
              <Typography
                variant="body2"
                sx={{
                  color: message.includes("success") ? "#10b981" : "#ef4444",
                  fontWeight: 600,
                }}
              >
                {message}
              </Typography>
            </CardContent>
          </Card>
        )}

        {/* Filter by Date and Branch */}
        <Formik
          initialValues={{
            date: "",
            branch: "",
          }}
          validationSchema={schema}
          onSubmit={async (values) => {
            await fetchReport(values);
          }}
        >
          {({ handleSubmit }) => (
            <Form onSubmit={handleSubmit}>
              <Card elevation={2} sx={{ mb: 2, borderRadius: 1.5 }}>
                <CardContent sx={{ p: 2 }}>
                  <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ mb: 2, fontSize: "0.95rem" }}>
                    Filter by Date & Branch
                  </Typography>
                  <Grid container spacing={2}>
                    <Grid size={{ xs: 12, sm: 6, md: 5 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        Dispatch Date
                      </Typography>
                      <CustomDatePicker name="date" />
                    </Grid>

                    <Grid size={{ xs: 12, sm: 6, md: 5 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        Branch
                      </Typography>
                      <CustomSelect
                        name="branch"
                        options={branches}
                        placeholder="Select Branch"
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
                  </Grid>
                </CardContent>
              </Card>
            </Form>
          )}
        </Formik>

        {/* Search by Dispatch No */}
        <Card elevation={2} sx={{ mb: 2, borderRadius: 1.5 }}>
          <CardContent sx={{ p: 2 }}>
            <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ mb: 2, fontSize: "0.95rem" }}>
              Search by Dispatch Number
            </Typography>
            <Grid container spacing={2}>
              <Grid size={{ xs: 12, sm: 6, md: 4 }}>
                <Typography
                  variant="subtitle2"
                  fontWeight="600"
                  sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                >
                  Bill Dispatch No
                </Typography>
                <TextField
                  fullWidth
                  size="small"
                  placeholder="Enter Dispatch No"
                  value={dispatchNo}
                  onChange={(e) => {
                    setDispatchNo(e.target.value);
                    if (e.target.value) {
                      fetchByDispatchNo(e.target.value);
                    }
                  }}
                />
              </Grid>
            </Grid>
          </CardContent>
        </Card>

        {/* Summary Info */}
        {summary && (
          <Card elevation={2} sx={{ mb: 2, borderRadius: 1.5, borderLeft: "4px solid #667eea" }}>
            <CardContent sx={{ p: 2 }}>
              <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ mb: 2, fontSize: "0.95rem" }}>
                Dispatch Summary
              </Typography>
              <Grid container spacing={2}>
                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <Typography variant="body2" color="text.secondary" sx={{ fontSize: "0.75rem" }}>
                    Date
                  </Typography>
                  <Typography variant="body1" fontWeight="600" color="#2c3e50">
                    {summary.date}
                  </Typography>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <Typography variant="body2" color="text.secondary" sx={{ fontSize: "0.75rem" }}>
                    Branch
                  </Typography>
                  <Typography variant="body1" fontWeight="600" color="#2c3e50">
                    {summary.branch}
                  </Typography>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <Typography variant="body2" color="text.secondary" sx={{ fontSize: "0.75rem" }}>
                    Total Value
                  </Typography>
                  <Typography variant="body1" fontWeight="600" color="#10b981">
                    {summary.totalAmount}
                  </Typography>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <Typography variant="body2" color="text.secondary" sx={{ fontSize: "0.75rem" }}>
                    Dispatch No
                  </Typography>
                  <Typography variant="body1" fontWeight="600" color="#2c3e50">
                    {summary.billDispatchNo}
                  </Typography>
                </Grid>
              </Grid>
            </CardContent>
          </Card>
        )}

        {/* Bill Dispatch Report Table */}
        {rows.length > 0 && (
          <Card elevation={2} sx={{ borderRadius: 1.5, borderTop: "3px solid #667eea" }}>
            <CardContent sx={{ p: 0 }}>
              <Box
                sx={{
                  background: "linear-gradient(to right, #f8f9fa, #e9ecef)",
                  p: 1.5,
                  display: "flex",
                  alignItems: "center",
                  justifyContent: "space-between",
                }}
              >
                <Box sx={{ display: "flex", alignItems: "center", gap: 1 }}>
                  <ReceiptIcon sx={{ fontSize: 20, color: "#667eea" }} />
                  <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ fontSize: "0.95rem" }}>
                    Bill Dispatch Report
                  </Typography>
                </Box>
                <button
                  onClick={() => window.print()}
                  className="flex items-center gap-1 px-3 py-1.5 bg-purple-600 hover:bg-purple-700 text-white text-xs font-medium rounded-md transition-colors duration-200"
                >
                  <PrintIcon sx={{ fontSize: 16 }} />
                  Print
                </button>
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
              Please select filters or enter a dispatch number to view the report.
            </Typography>
          </Card>
        )}
      </Container>
      {loading && <Loader />}
    </DashboardLayout>
  );
}
