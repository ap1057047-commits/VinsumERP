"use client";
import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import DashboardLayout from "@/components/DashboardLayout";
import { Card, CardContent, Typography, Box, Container } from "@mui/material";
import Grid from "@mui/material/Grid";
import SaveIcon from "@mui/icons-material/Save";
import TireRepairIcon from "@mui/icons-material/Build";
import Loader from "@/components/Uiparts/Loader";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import api from "@/lib/api";

const schema = Yup.object({
  vehicleNo: Yup.string().required("Vehicle Number is required"),
  tyreNo: Yup.string().required("Tyre Number is required"),
  action: Yup.string().required("Action is required"),
  actionDate: Yup.string().required("Action Date is required"),
});

export default function TyreAttachDetach() {
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState<{ type: string; text: string } | null>(null);

  const handleSubmit = async (values: any) => {
    setLoading(true);
    setMessage(null);
    try {
      const res = await api.post("/Vehicle/tyre-action", values);
      setMessage({ type: "success", text: res.data.message || "Tyre action saved successfully!" });
    } catch (error: any) {
      setMessage({ type: "error", text: error.response?.data?.message || "Error saving tyre action" });
    } finally {
      setLoading(false);
    }
  };

  const actionOptions = [
    { value: "ATTACH", label: "Attach" },
    { value: "DETACH", label: "Detach" },
  ];

  return (
    <DashboardLayout>
      <Container maxWidth="xl">
        <Card className="mt-4">
          <CardContent>
            <Typography variant="h6" className="mb-4 flex items-center">
              <TireRepairIcon className="mr-2" />
              Tyre Attach/Detach
            </Typography>
            <Formik initialValues={{ vehicleNo: "", tyreNo: "", action: "", actionDate: "" }} validationSchema={schema} onSubmit={handleSubmit}>
              {({ handleSubmit, resetForm }) => (
                <Form onSubmit={handleSubmit}>
                  <Grid container spacing={3}>
                    <Grid item xs={12} sm={6} md={3}><CustomInput name="vehicleNo" label="Vehicle Number" /></Grid>
                    <Grid item xs={12} sm={6} md={3}><CustomInput name="tyreNo" label="Tyre Number" /></Grid>
                    <Grid item xs={12} sm={6} md={3}><CustomSelect name="action" label="Action" options={actionOptions} /></Grid>
                    <Grid item xs={12} sm={6} md={3}><CustomDatePicker name="actionDate" label="Action Date" /></Grid>
                    <Grid item xs={12} className="flex gap-2">
                      <button type="submit" className="flex items-center px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700" disabled={loading}>
                        {loading ? <Loader /> : <SaveIcon className="mr-2" />}
                        Save
                      </button>
                      <button type="button" onClick={() => resetForm()} className="flex items-center px-4 py-2 bg-gray-300 text-gray-800 rounded-md hover:bg-gray-400" disabled={loading}>
                        Reset
                      </button>
                    </Grid>
                  </Grid>
                </Form>
              )}
            </Formik>
            {message && <Box className="mt-4"><Typography color={message.type === "success" ? "primary" : "error"}>{message.text}</Typography></Box>}
          </CardContent>
        </Card>
      </Container>
    </DashboardLayout>
  );
}

