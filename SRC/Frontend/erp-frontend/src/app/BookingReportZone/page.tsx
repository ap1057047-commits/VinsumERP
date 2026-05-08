"use client";
import React, { useEffect, useState } from "react";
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
import AssessmentIcon from "@mui/icons-material/Assessment";
import SearchIcon from "@mui/icons-material/Search";
import DownloadIcon from "@mui/icons-material/Download";

import Loader from "@/components/Uiparts/Loader";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import api from "@/lib/api";

type Option = { label: string; value: string };
type Row = Record<string, any>;
type FormValues = {
  zone: string;
  reportType: string;
};

const schema = Yup.object({
  zone: Yup.string().required("Zone is required"),
  reportType: Yup.string().required("Report type is required"),
});

export default function BookingReportZonePage() {
  const [loading, setLoading] = useState(false);
  const [zones, setZones] = useState<Option[]>([]);
  const [reportTypes] = useState<Option[]>([
    { label: "Summary Report", value: "summary" },
    { label: "Detail Report", value: "detail" },
  ]);
  const [rows, setRows] = useState<Row[]>([]);
  const [message, setMessage] = useState<string>("");

  // Fetch available zones
  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("BookingReportZone/zones");
        const mapped = res.data?.map((val: any) => ({
          label: val?.zone,
          value: val?.zone,
        }));
        setZones([{ label: "ALL", value: "" }, ...(mapped || [])]);
      } catch (err) {
        console.error("Error fetching zones", err);
      }
    })();
  }, []);

  // Show report in table
  const showReport = async (values: FormValues) => {
    setLoading(true);
    setMessage("");
    try {
      const res = await api.get("BookingReportZone/report", { params: values });
      setRows(res.data?.data || []);
      if ((res.data?.data || []).length === 0) {
        setMessage("No data found for the selected filters");
      }
    } catch (err) {
      setMessage("Failed to fetch report");
    } finally {
      setLoading(false);
    }
  };

  // Export Excel
  const exportExcel = async (values: FormValues) => {
    setLoading(true);
    setMessage("");
    try {
      const res = await api.get("BookingReportZone/export", {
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
        `BookingReport_${values.zone || "ALL"}_${values.reportType}.xls`
      );
      document.body.appendChild(link);
      link.click();
      link.remove();
      setMessage("Report exported successfully");
    } catch {
      setMessage("Export failed");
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
            <AssessmentIcon sx={{ fontSize: 22, color: "#667eea" }} />
            Booking Report Zone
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
            Generate zone-wise booking reports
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

        {/* Filter Card */}
        <Formik<FormValues>
          initialValues={{ zone: "", reportType: "" }}
          validationSchema={schema}
          onSubmit={async (values) => {
            await showReport(values);
          }}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit}>
              <Card elevation={2} sx={{ mb: 2, borderRadius: 1.5 }}>
                <CardContent sx={{ p: 2 }}>
                  <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ mb: 2, fontSize: "0.95rem" }}>
                    Report Filters
                  </Typography>
                  <Grid container spacing={2}>
                    {/* Zone Dropdown */}
                    <Grid size={{ xs: 12, sm: 6, md: 4 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        Zone
                      </Typography>
                      <CustomSelect 
                        name="zone" 
                        options={zones}
                        placeholder="Select Zone"
                      />
                    </Grid>

                    {/* Report Type Dropdown */}
                    <Grid size={{ xs: 12, sm: 6, md: 4 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        Report Type
                      </Typography>
                      <CustomSelect
                        name="reportType"
                        options={reportTypes}
                        placeholder="Select Report Type"
                      />
                    </Grid>

                    {/* Action Buttons */}
                    <Grid size={{ xs: 12, sm: 12, md: 4 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        Actions
                      </Typography>
                      <Box sx={{ display: "flex", gap: 1 }}>
                        <button
                          type="submit"
                          className="flex items-center justify-center gap-2 flex-1 px-4 py-2 bg-blue-600 hover:bg-blue-700 text-white text-sm font-medium rounded-md transition-colors duration-200 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2"
                        >
                          <SearchIcon sx={{ fontSize: 18 }} />
                          Show
                        </button>
                        <button
                          type="button"
                          onClick={async () => await exportExcel(values)}
                          className="flex items-center justify-center gap-2 flex-1 px-4 py-2 bg-green-600 hover:bg-green-700 text-white text-sm font-medium rounded-md transition-colors duration-200 focus:outline-none focus:ring-2 focus:ring-green-500 focus:ring-offset-2"
                        >
                          <DownloadIcon sx={{ fontSize: 18 }} />
                          Export
                        </button>
                      </Box>
                    </Grid>
                  </Grid>
                </CardContent>
              </Card>
            </Form>
          )}
        </Formik>

        {/* Report Table */}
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
                <AssessmentIcon sx={{ fontSize: 20, color: "#667eea" }} />
                <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ fontSize: "0.95rem" }}>
                  Report Preview
                </Typography>
              </Box>
              <Box sx={{ p: 1.5 }}>
                <Datatabel Rowdata={rows} />
              </Box>
            </CardContent>
          </Card>
        )}

        {rows.length === 0 && !loading && !message && (
          <Card elevation={2} sx={{ borderRadius: 1.5, p: 4, textAlign: "center" }}>
            <Typography variant="body1" color="text.secondary">
              Select zone and report type to generate the report.
            </Typography>
          </Card>
        )}
      </Container>
      {loading && <Loader />}
    </DashboardLayout>
  );
}
