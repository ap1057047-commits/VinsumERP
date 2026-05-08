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
  TextField,
} from "@mui/material";
import Grid from "@mui/material/Grid";
import ReceiptLongIcon from "@mui/icons-material/ReceiptLong";
import SearchIcon from "@mui/icons-material/Search";
import SaveIcon from "@mui/icons-material/Save";
import RestartAltIcon from "@mui/icons-material/RestartAlt";

import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import api from "@/lib/api";

interface LineItem {
  cnNo: string;
  cnDate: string;
  consignor: string;
  invoiceNo: string;
  partNo: string;
  itemQty: number;
  cbmPerPart: number;
  box: number;
  chargeableCbm: number;
  grnNo: string;
  detention: number;
  rate: number;
  totalFreightValue: number;
}

interface TaxInvoice {
  invoiceNo: string;
  branch: string;
  billDate: string;
  vendorCode: string;
  fromGstNo: string;
  toGstNo: string;
  sacCode: string;
  placeOfSupply: string;
  partyName: string;
  address: string;
  emailId: string;
  panNo: string;
  poNumber: string;
  discount: number;
  igst: number;
  totalAmount: number;
  ackNumber: string;
  ackDate: string;
  irn: string;
  lineItems: LineItem[];
}

const schema = Yup.object().shape({
  invoiceNo: Yup.string()
    .required("Invoice number is required")
    .matches(/^[A-Za-z0-9\-]+$/, "Invalid invoice number format"),
});

export default function CCPTaxInvoicePrintPage() {
  const [loading, setLoading] = useState(false);
  const [details, setDetails] = useState<TaxInvoice | null>(null);
  const [poNumber, setPoNumber] = useState("");
  const [message, setMessage] = useState<string>("");

  const fetchInvoice = async (invoiceNo: string) => {
    setLoading(true);
    setMessage("");
    try {
      const { data } = await api.get(
        `/CCPTaxInvoicePrint/tax-invoice/${invoiceNo}?billType=FTL`
      );
      setDetails(data);
      setPoNumber(data.poNumber || "");
      setMessage("");
    } catch (error: any) {
      const errorMessage = error?.response?.data?.message || error?.message || "Failed to fetch invoice details";
      setMessage(errorMessage);
      setDetails(null);
    } finally {
      setLoading(false);
    }
  };

  const handleUpdatePO = async (invoiceNo: string) => {
    if (!poNumber) {
      setMessage("Please enter a PO Number before updating");
      return;
    }
    setLoading(true);
    setMessage("");
    try {
      await api.put(`/CCPTaxInvoicePrint/update-po/${invoiceNo}`, poNumber, {
        headers: { "Content-Type": "application/json" },
      });
      setMessage("PO Number updated successfully");
      fetchInvoice(invoiceNo);
    } catch {
      setMessage("Failed to update PO Number");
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
            <ReceiptLongIcon sx={{ fontSize: 22, color: "#667eea" }} />
            CCP Tax Invoice Print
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
            View and print CCP tax invoice details
          </Typography>
        </Box>

        {/* Message Display */}
        {message && (
          <Card
            elevation={2}
            sx={{
              mb: 2,
              borderRadius: 1.5,
              borderLeft: message.includes("success") || message.includes("successfully") || message.includes("updated")
                ? "4px solid #10b981" 
                : "4px solid #ef4444",
            }}
          >
            <CardContent sx={{ p: 2 }}>
              <Typography
                variant="body2"
                sx={{
                  color: message.includes("success") || message.includes("successfully") || message.includes("updated")
                    ? "#10b981" 
                    : "#ef4444",
                  fontWeight: 600,
                }}
              >
                {message}
              </Typography>
            </CardContent>
          </Card>
        )}

        <Formik
          initialValues={{ invoiceNo: "" }}
          validationSchema={schema}
          onSubmit={(values) => fetchInvoice(values.invoiceNo)}
        >
          {({ handleSubmit, values, setFieldValue, resetForm }) => (
            <Form onSubmit={handleSubmit}>
              {/* Search Card */}
              <Card elevation={2} sx={{ mb: 2, borderRadius: 1.5 }}>
                <CardContent sx={{ p: 2 }}>
                  <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ mb: 2, fontSize: "0.95rem" }}>
                    Invoice Search
                  </Typography>
                  <Grid container spacing={2}>
                    <Grid size={{ xs: 12, sm: 8, md: 9 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        Invoice Number
                      </Typography>
                      <TextField
                        fullWidth
                        size="small"
                        name="invoiceNo"
                        placeholder="Enter Invoice No"
                        value={values.invoiceNo}
                        onChange={(e: any) =>
                          setFieldValue("invoiceNo", e.target.value)
                        }
                      />
                    </Grid>

                    <Grid size={{ xs: 12, sm: 4, md: 3 }}>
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
                          Search
                        </button>
                        <button
                          type="button"
                          onClick={() => {
                            resetForm();
                            setDetails(null);
                            setPoNumber("");
                            setMessage("");
                          }}
                          className="flex items-center justify-center gap-2 flex-1 px-4 py-2 bg-gray-600 hover:bg-gray-700 text-white text-sm font-medium rounded-md transition-colors duration-200 focus:outline-none focus:ring-2 focus:ring-gray-500 focus:ring-offset-2"
                        >
                          <RestartAltIcon sx={{ fontSize: 18 }} />
                          Reset
                        </button>
                      </Box>
                    </Grid>
                  </Grid>
                </CardContent>
              </Card>

              {details && (
                <>
                  {/* Invoice Details Card */}
                  <Card elevation={2} sx={{ mb: 2, borderRadius: 1.5, borderLeft: "4px solid #667eea" }}>
                    <CardContent sx={{ p: 2 }}>
                      <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ mb: 2, fontSize: "0.95rem" }}>
                        Invoice Information
                      </Typography>
                      <Grid container spacing={2}>
                        {[
                          { label: "Invoice No", value: details.invoiceNo },
                          { label: "Branch", value: details.branch },
                          { label: "Bill Date", value: details.billDate },
                          { label: "Vendor Code", value: details.vendorCode },
                          { label: "From GST No", value: details.fromGstNo },
                          { label: "To GST No", value: details.toGstNo },
                          { label: "SAC Code", value: details.sacCode },
                          {
                            label: "Place of Supply",
                            value: details.placeOfSupply,
                          },
                          { label: "Party Name", value: details.partyName },
                          { label: "Address", value: details.address },
                          { label: "Email ID", value: details.emailId },
                          { label: "PAN No", value: details.panNo },
                          { label: "Discount", value: details.discount },
                          { label: "IGST", value: details.igst },
                          { label: "Total Amount", value: details.totalAmount },
                          { label: "Ack Number", value: details.ackNumber },
                          { label: "Ack Date", value: details.ackDate },
                          { label: "IRN", value: details.irn },
                        ].map((f, i) => (
                          <Grid
                            key={i}
                            size={{ xs: 12, sm: 6, md: 3 }}
                          >
                            <Typography variant="body2" color="text.secondary" sx={{ fontSize: "0.75rem" }}>
                              {f.label}
                            </Typography>
                            <Typography variant="body1" fontWeight="600" color="#2c3e50">
                              {String(f.value || "-")}
                            </Typography>
                          </Grid>
                        ))}
                      </Grid>
                    </CardContent>
                  </Card>

                  {/* PO Number Update Card */}
                  <Card elevation={2} sx={{ mb: 2, borderRadius: 1.5 }}>
                    <CardContent sx={{ p: 2 }}>
                      <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ mb: 2, fontSize: "0.95rem" }}>
                        Update PO Number
                      </Typography>
                      <Grid container spacing={2}>
                        <Grid size={{ xs: 12, sm: 9, md: 10 }}>
                          <Typography
                            variant="subtitle2"
                            fontWeight="600"
                            sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                          >
                            PO Number
                          </Typography>
                          <TextField
                            fullWidth
                            size="small"
                            name="poNumber"
                            value={poNumber}
                            onChange={(e: any) => setPoNumber(e.target.value)}
                            placeholder="Enter PO Number"
                          />
                        </Grid>
                        <Grid size={{ xs: 12, sm: 3, md: 2 }}>
                          <Typography
                            variant="subtitle2"
                            fontWeight="600"
                            sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                          >
                            &nbsp;
                          </Typography>
                          <button
                            type="button"
                            onClick={() => handleUpdatePO(details.invoiceNo)}
                            className="flex items-center justify-center gap-2 w-full px-4 py-2 bg-green-600 hover:bg-green-700 text-white text-sm font-medium rounded-md transition-colors duration-200 focus:outline-none focus:ring-2 focus:ring-green-500 focus:ring-offset-2"
                          >
                            <SaveIcon sx={{ fontSize: 18 }} />
                            Update PO
                          </button>
                        </Grid>
                      </Grid>
                    </CardContent>
                  </Card>

                  {/* Line Items Table */}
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
                        <ReceiptLongIcon sx={{ fontSize: 20, color: "#667eea" }} />
                        <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ fontSize: "0.95rem" }}>
                          Line Items
                        </Typography>
                      </Box>
                      <Box sx={{ p: 1.5 }}>
                        <Datatabel
                          Rowdata={details.lineItems.map((l) => ({
                            CN_No: l.cnNo,
                            CN_Date: l.cnDate,
                            Consignor: l.consignor,
                            Invoice_No: l.invoiceNo,
                            Part_No: l.partNo,
                            Quantity: l.itemQty,
                            CBM_Per_Part: l.cbmPerPart,
                            Box: l.box,
                            Chargeable_CBM: l.chargeableCbm,
                            GRN_No: l.grnNo,
                            Detention: l.detention,
                            Rate: l.rate,
                            Total_Freight_Value: l.totalFreightValue,
                          }))}
                        />
                      </Box>
                    </CardContent>
                  </Card>
                </>
              )}
            </Form>
          )}
        </Formik>

        {!details && !loading && !message && (
          <Card elevation={2} sx={{ borderRadius: 1.5, p: 4, textAlign: "center" }}>
            <Typography variant="body1" color="text.secondary">
              Enter an Invoice Number to view tax invoice details.
            </Typography>
          </Card>
        )}
      </Container>
      {loading && <Loader />}
    </DashboardLayout>
  );
}
