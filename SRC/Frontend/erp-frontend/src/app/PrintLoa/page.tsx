"use client";
import React, { useState, useRef } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import DashboardLayout from "@/components/DashboardLayout";
import { Card, CardContent, Typography, Box, Container, Divider, Paper } from "@mui/material";
import Grid from "@mui/material/Grid";
import PrintIcon from "@mui/icons-material/Print";
import DescriptionIcon from "@mui/icons-material/Description";
import Loader from "@/components/Uiparts/Loader";
import CustomInput from "@/components/Uiparts/CustomInput";
import api from "@/lib/api";

const schema = Yup.object({
  loaNumber: Yup.string().required("LOA Number is required"),
});

interface LoaData {
  loaNumber: string;
  loaDate: string;
  vehicleNo: string;
  driverName: string;
  origin: string;
  destination: string;
  validFrom: string;
  validTo: string;
  authorizedBy: string;
}

export default function PrintLoa() {
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState<string>("");
  const [loaData, setLoaData] = useState<LoaData | null>(null);
  const printRef = useRef<HTMLDivElement>(null);

  const handleSubmit = async (values: any) => {
    setLoading(true);
    setMessage("");
    try {
      const res = await api.get(`/Print/loa/${values.loaNumber}`);
      setLoaData(res.data);
      setMessage("LOA data retrieved successfully!");
    } catch (error: any) {
      setMessage(error.response?.data?.message || "An error occurred.");
      setLoaData(null);
    } finally {
      setLoading(false);
    }
  };

  const handlePrint = () => {
    if (printRef.current) {
      const printContent = printRef.current.innerHTML;
      const printWindow = window.open("", "", "width=800,height=600");
      if (printWindow) {
        printWindow.document.write(`
          <html>
            <head>
              <title>Letter of Authorization - ${loaData?.loaNumber}</title>
              <style>
                body { font-family: Arial, sans-serif; padding: 40px; }
                .header { text-align: center; margin-bottom: 30px; }
                .header h1 { color: #1976d2; margin: 0; }
                .header h2 { color: #666; margin: 5px 0; font-weight: normal; }
                .content { margin-top: 20px; }
                .field { margin: 15px 0; display: flex; }
                .field-label { font-weight: bold; width: 150px; color: #555; }
                .field-value { flex: 1; }
                .divider { border-top: 2px solid #e0e0e0; margin: 20px 0; }
                .section-title { font-weight: bold; color: #1976d2; margin: 20px 0 10px 0; font-size: 16px; }
                .footer { margin-top: 50px; text-align: center; color: #999; font-size: 12px; }
                @media print {
                  body { padding: 20px; }
                }
              </style>
            </head>
            <body>
              ${printContent}
            </body>
          </html>
        `);
        printWindow.document.close();
        printWindow.print();
      }
    }
  };

  return (
    <DashboardLayout>
      <Container maxWidth="xl">
        <Card className="mt-4">
          <CardContent>
            <Typography variant="h6" className="mb-4 flex items-center">
              <DescriptionIcon className="mr-2" />
              Print LOA
            </Typography>
            <Formik initialValues={{ loaNumber: "" }} validationSchema={schema} onSubmit={handleSubmit}>
              {({ handleSubmit, resetForm }) => (
                <Form onSubmit={handleSubmit}>
                  <Grid container spacing={3}>
                    <Grid item xs={12} sm={6} md={4}>
                      <CustomInput name="loaNumber" label="LOA Number" />
                    </Grid>
                    <Grid item xs={12} className="flex gap-2">
                      <button 
                        type="submit" 
                        className="flex items-center px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700" 
                        disabled={loading}
                      >
                        {loading ? <Loader /> : <DescriptionIcon className="mr-2" />}
                        Get LOA
                      </button>
                      <button 
                        type="button" 
                        onClick={() => { resetForm(); setLoaData(null); setMessage(""); }} 
                        className="flex items-center px-4 py-2 bg-gray-300 text-gray-800 rounded-md hover:bg-gray-400" 
                        disabled={loading}
                      >
                        Reset
                      </button>
                    </Grid>
                  </Grid>
                </Form>
              )}
            </Formik>
            {message && (
              <Box className="mt-4">
                <Typography color={message.includes("successfully") ? "success.main" : "error"}>
                  {message}
                </Typography>
              </Box>
            )}
          </CardContent>
        </Card>

        {loaData && (
          <Card className="mt-4 border-l-4 border-blue-600">
            <CardContent>
              <div ref={printRef}>
                <div className="header">
                  <Typography variant="h4" className="font-bold text-blue-600">
                    VINSUM AXPRESS INDIA PVT LTD
                  </Typography>
                  <Typography variant="h5" className="mt-2">
                    LETTER OF AUTHORIZATION (LOA)
                  </Typography>
                </div>

                <Divider className="my-4" />

                <div className="content">
                  <div className="section-title">
                    <Typography variant="subtitle1" className="font-bold text-blue-600 mb-2">
                      LOA Information
                    </Typography>
                  </div>
                  
                  <Grid container spacing={2}>
                    <Grid item xs={12} sm={6}>
                      <Box className="field">
                        <Typography className="field-label font-semibold text-gray-600">
                          LOA Number:
                        </Typography>
                        <Typography className="field-value">
                          {loaData.loaNumber}
                        </Typography>
                      </Box>
                    </Grid>
                    
                    <Grid item xs={12} sm={6}>
                      <Box className="field">
                        <Typography className="field-label font-semibold text-gray-600">
                          LOA Date:
                        </Typography>
                        <Typography className="field-value">
                          {loaData.loaDate}
                        </Typography>
                      </Box>
                    </Grid>
                  </Grid>

                  <Divider className="my-3" />

                  <div className="section-title">
                    <Typography variant="subtitle1" className="font-bold text-blue-600 mb-2">
                      Vehicle & Driver Details
                    </Typography>
                  </div>
                  
                  <Grid container spacing={2}>
                    <Grid item xs={12} sm={6}>
                      <Box className="field">
                        <Typography className="field-label font-semibold text-gray-600">
                          Vehicle Number:
                        </Typography>
                        <Typography className="field-value">
                          {loaData.vehicleNo}
                        </Typography>
                      </Box>
                    </Grid>
                    
                    <Grid item xs={12} sm={6}>
                      <Box className="field">
                        <Typography className="field-label font-semibold text-gray-600">
                          Driver Name:
                        </Typography>
                        <Typography className="field-value">
                          {loaData.driverName}
                        </Typography>
                      </Box>
                    </Grid>
                  </Grid>

                  <Divider className="my-3" />

                  <div className="section-title">
                    <Typography variant="subtitle1" className="font-bold text-blue-600 mb-2">
                      Route Information
                    </Typography>
                  </div>
                  
                  <Grid container spacing={2}>
                    <Grid item xs={12} sm={6}>
                      <Box className="field">
                        <Typography className="field-label font-semibold text-gray-600">
                          Origin:
                        </Typography>
                        <Typography className="field-value">
                          {loaData.origin}
                        </Typography>
                      </Box>
                    </Grid>
                    
                    <Grid item xs={12} sm={6}>
                      <Box className="field">
                        <Typography className="field-label font-semibold text-gray-600">
                          Destination:
                        </Typography>
                        <Typography className="field-value">
                          {loaData.destination}
                        </Typography>
                      </Box>
                    </Grid>
                  </Grid>

                  <Divider className="my-3" />

                  <div className="section-title">
                    <Typography variant="subtitle1" className="font-bold text-blue-600 mb-2">
                      Validity Period
                    </Typography>
                  </div>
                  
                  <Grid container spacing={2}>
                    <Grid item xs={12} sm={6}>
                      <Box className="field">
                        <Typography className="field-label font-semibold text-gray-600">
                          Valid From:
                        </Typography>
                        <Typography className="field-value">
                          {loaData.validFrom}
                        </Typography>
                      </Box>
                    </Grid>
                    
                    <Grid item xs={12} sm={6}>
                      <Box className="field">
                        <Typography className="field-label font-semibold text-gray-600">
                          Valid To:
                        </Typography>
                        <Typography className="field-value">
                          {loaData.validTo}
                        </Typography>
                      </Box>
                    </Grid>
                  </Grid>

                  <Divider className="my-3" />

                  <Grid container spacing={2}>
                    <Grid item xs={12}>
                      <Box className="field">
                        <Typography className="field-label font-semibold text-gray-600">
                          Authorized By:
                        </Typography>
                        <Typography className="field-value">
                          {loaData.authorizedBy}
                        </Typography>
                      </Box>
                    </Grid>
                  </Grid>

                  <div className="footer">
                    <Typography variant="caption" className="text-gray-500">
                      This is a system-generated Letter of Authorization from VINSUM AXPRESS INDIA PVT LTD
                    </Typography>
                  </div>
                </div>
              </div>

              <Box className="mt-4 flex gap-2 no-print">
                <button 
                  onClick={handlePrint}
                  className="flex items-center px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700"
                >
                  <PrintIcon className="mr-2" />
                  Print LOA
                </button>
              </Box>
            </CardContent>
          </Card>
        )}
      </Container>
    </DashboardLayout>
  );
}

