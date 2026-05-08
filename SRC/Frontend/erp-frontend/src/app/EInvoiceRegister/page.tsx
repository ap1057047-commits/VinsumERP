"use client";
import React, { useState } from "react";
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
import SearchIcon from "@mui/icons-material/Search";
import DownloadIcon from "@mui/icons-material/Download";
import DescriptionIcon from "@mui/icons-material/Description";

import Loader from "@/components/Uiparts/Loader";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import api from "@/lib/api";
import { API_BASE_URL } from "@/config/api";

const schema = Yup.object({
  fromDate: Yup.string().required("From Date is required"),
  toDate: Yup.string()
    .required("To Date is required")
    .test(
      "after-fromDate",
      "To Date must be after From Date",
      function (value) {
        const { fromDate } = this.parent;
        return !fromDate || !value || new Date(value) >= new Date(fromDate);
      }
    ),
});

export default function EInvoiceRegisterPage() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [message, setMessage] = useState<string>("");

  const handleSubmit = async (values: any) => {
    setLoading(true);
    setMessage("");
    try {
      const res = await api.get("/EInvoiceRegister/register", {
        params: { fromDate: values.fromDate, toDate: values.toDate }
      });
      setRows(res.data?.data || res.data || []);
      if ((res.data || []).length === 0) {
        setMessage("No E-Invoice records found for the selected date range.");
      }
    } catch (error: any) {
      setMessage(error.response?.data?.message || "An error occurred while fetching E-Invoice data.");
    } finally {
      setLoading(false);
    }
  };

  const handleExportExcel = async (values: any) => {
    try {
      setLoading(true);
      const res = await api.get("/EInvoiceRegister/export-excel", {
        params: {
          fromDate: values.fromDate,
          toDate: values.toDate
        },
        responseType: 'blob'
      });
      
      const blob = new Blob([res.data], { 
        type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' 
      });
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = `EInvoiceRegister_${values.fromDate}_${values.toDate}.xlsx`;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      window.URL.revokeObjectURL(url);
    } catch (error: any) {
      setMessage(error.response?.data?.message || "Error exporting to Excel");
    } finally {
      setLoading(false);
    }
  };

  const handleExportCsv = async (values: any) => {
    try {
      setLoading(true);
      const res = await api.get("/EInvoiceRegister/export-csv", {
        params: {
          fromDate: values.fromDate,
          toDate: values.toDate
        },
        responseType: 'blob'
      });
      
      const blob = new Blob([res.data], { type: 'text/csv' });
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = `EInvoiceRegister_${values.fromDate}_${values.toDate}.csv`;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      window.URL.revokeObjectURL(url);
    } catch (error: any) {
      setMessage(error.response?.data?.message || "Error exporting to CSV");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <Container maxWidth="xl">
        <Card className="mt-4">
          <CardContent>
            <Typography variant="h6" className="mb-4 flex items-center">
              <DescriptionIcon className="mr-2" />
              E-Invoice Register
            </Typography>
            <Formik
              initialValues={{ fromDate: "", toDate: "" }}
              validationSchema={schema}
              onSubmit={handleSubmit}
            >
              {({ handleSubmit, resetForm, values }) => (
                <Form onSubmit={handleSubmit}>
                  <Grid container spacing={3}>
                    <Grid item xs={12} sm={6} md={4}>
                      <CustomDatePicker name="fromDate" label="From Date" />
                    </Grid>
                    <Grid item xs={12} sm={6} md={4}>
                      <CustomDatePicker name="toDate" label="To Date" />
                    </Grid>
                    <Grid item xs={12} className="flex gap-2">
                      <button
                        type="submit"
                        className="flex items-center px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2"
                        disabled={loading}
                      >
                        {loading ? <Loader /> : <SearchIcon className="mr-2" />}
                        Show Report
                      </button>
                      <button
                        type="button"
                        onClick={() => resetForm()}
                        className="flex items-center px-4 py-2 bg-gray-300 text-gray-800 rounded-md hover:bg-gray-400 focus:outline-none focus:ring-2 focus:ring-gray-500 focus:ring-offset-2"
                        disabled={loading}
                      >
                        Reset
                      </button>
                      <button
                        type="button"
                        onClick={() => handleExportExcel(values)}
                        className="flex items-center px-4 py-2 bg-green-600 text-white rounded-md hover:bg-green-700 focus:outline-none focus:ring-2 focus:ring-green-500 focus:ring-offset-2"
                        disabled={loading || rows.length === 0}
                      >
                        <DownloadIcon className="mr-2" />
                        Export to Excel
                      </button>
                      <button
                        type="button"
                        onClick={() => handleExportCsv(values)}
                        className="flex items-center px-4 py-2 bg-purple-600 text-white rounded-md hover:bg-purple-700 focus:outline-none focus:ring-2 focus:ring-purple-500 focus:ring-offset-2"
                        disabled={loading || rows.length === 0}
                      >
                        <DownloadIcon className="mr-2" />
                        Export to CSV
                      </button>
                    </Grid>
                  </Grid>
                </Form>
              )}
            </Formik>
            {message && (
              <Box className="mt-4">
                <Typography color="error">{message}</Typography>
              </Box>
            )}
            {rows.length > 0 && (
              <Box className="mt-4">
                <Datatabel Rowdata={rows} />
              </Box>
            )}
          </CardContent>
        </Card>
      </Container>
    </DashboardLayout>
  );
}

