"use client";
import React, { useState } from "react";
import { 
  Card, 
  CardContent, 
  Typography, 
  Box, 
  Alert,
  Grid
} from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Search, RefreshCw, Truck, Package, AlertCircle } from "lucide-react";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import DashboardLayout from "@/components/DashboardLayout";
import api from "@/lib/api";

const schema = Yup.object({
  challanNo: Yup.string()
    .required("Challan number is required")
    .matches(/^[A-Za-z0-9-]+$/, "Invalid Challan Number"),
  mode: Yup.string().required("Mode is required"),
  toBranch: Yup.string().required("To Branch is required"),
  vehicleNo: Yup.string()
    .required("Vehicle number is required")
    .matches(/^[A-Z0-9-]{5,15}$/, "Invalid Vehicle Number format"),
  status: Yup.string().required("Status is required"),
});

export default function ChallanUpdateIT() {
  const [loading, setLoading] = useState(false);
  const [details, setDetails] = useState<any>(null);
  const [branches, setBranches] = useState<{ label: string; value: string }[]>(
    []
  );
  const [vehicles, setVehicles] = useState<{ label: string; value: string }[]>(
    []
  );
  const [message, setMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const fetchChallan = async (challanNo: string, setFieldValue: any) => {
    if (!challanNo) {
      setMessage({ type: 'error', text: 'Please enter a Challan Number' });
      return;
    }
    setLoading(true);
    setMessage(null);
    try {
      const res = await api.get(`/ChallanUpdateIT/challan/${challanNo}`);
      const data = res.data;
      setDetails(data);

      // ✅ Prefill values in formik
      Object.keys(data).forEach((key) => {
        setFieldValue(key, data[key]);
      });

      const branchRes = await api.get("/ChallanUpdateIT/branches", {
        params: {
          tcsNo: data?.tcsNo || "",
          fromBranch: data?.fromBranch || "",
        },
      });
      const mappedBranches = branchRes.data?.map((b: any) => ({
        label: b.branchName,
        value: b.branchCode,
      }));
      setBranches(mappedBranches || []);
      setMessage({ type: 'success', text: 'Challan details loaded successfully' });
    } catch {
      setMessage({ type: 'error', text: 'No challan found for this number' });
      setDetails(null);
    } finally {
      setLoading(false);
    }
  };

  const handleVehicleSearch = async (term: string) => {
    if (!term || term.length < 2) {
      setVehicles([]);
      return;
    }
    try {
      const res = await api.get("/ChallanUpdateIT/vehicles", {
        params: { searchTerm: term },
      });
      const mapped = res.data?.map((v: any) => ({
        label: v.vehicleNo,
        value: v.vehicleNo,
      }));
      setVehicles(mapped || []);
    } catch {
      setVehicles([]);
    }
  };

  const handleUpdate = async (values: any, resetForm: any) => {
    if (!values.challanNo) {
      setMessage({ type: 'error', text: 'Please search a challan first' });
      return;
    }

    const normalizeText = (input: unknown) =>
      input === undefined || input === null ? null : input.toString().trim() || null;

    const payload = {
      challanNo: normalizeText(values.challanNo),
      challanDate: normalizeText(values.challanDate),
      fromBranch: normalizeText(values.fromBranch),
      toBranch: normalizeText(values.toBranch),
      challanType: normalizeText(values.challanType),
      mode: normalizeText(values.mode),
      vehicleNo: normalizeText(values.vehicleNo),
      tcsNo: normalizeText(values.tcsNo),
      packages: normalizeText(values.packages),
      weight: normalizeText(values.weight),
      status: normalizeText(values.status),
    };

    setLoading(true);
    setMessage(null);
    try {
      const res = await api.put(
        `/ChallanUpdateIT/challan/${values.challanNo}`,
        payload
      );
      if (res.status === 200) {
        setMessage({ type: 'success', text: 'Challan updated successfully' });
        resetForm();
        setDetails(null);
        setVehicles([]);
        setBranches([]);
      }
    } catch (err: any) {
      setMessage({ type: 'error', text: 'Failed to update challan' });
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      {loading && <Loader />}
      <Box className="p-6 max-w-7xl mx-auto">
        {/* Header */}
        <Box className="mb-6">
          <Box className="flex items-center gap-2 mb-2">
            <RefreshCw className="h-6 w-6 text-blue-600" />
            <Typography variant="h5" className="font-bold text-gray-900">
              Update Challan (IT)
            </Typography>
          </Box>
          <Typography variant="body2" className="text-gray-600">
            Search and update challan information
          </Typography>
        </Box>

        {/* Message Display */}
        {message && (
          <Alert severity={message.type} className="mb-4" onClose={() => setMessage(null)}>
            {message.text}
          </Alert>
        )}

        <Formik
          initialValues={{
            challanNo: "",
            challanDate: "",
            challanType: "",
            fromBranch: "",
            toBranch: "",
            mode: "",
            vehicleNo: "",
            tcsNo: "",
            packages: "",
            weight: "",
            status: "",
          }}
          validationSchema={schema}
          onSubmit={(values, { resetForm }) => handleUpdate(values, resetForm)}
          enableReinitialize
        >
          {({ values, setFieldValue, handleSubmit, errors, touched }) => (
            <Form onSubmit={handleSubmit}>
              {/* Search Card */}
              <Card className="mb-6">
                <CardContent>
                  <Box className="flex items-center gap-2 mb-4">
                    <Search className="h-5 w-5 text-gray-600" />
                    <Typography variant="h6" className="font-semibold">
                      Search Challan
                    </Typography>
                  </Box>
                  
                  <Grid container spacing={2} alignItems="center">
                    <Grid item xs={12} sm={10} md={10}>
                      <FieldLabel>Challan No</FieldLabel>
                      <CustomInput
                        name="challanNo"
                        placeholder="Enter Challan No"
                        value={values.challanNo}
                        onChange={(e: any) =>
                          setFieldValue("challanNo", e.target.value)
                        }
                      />
                      {errors.challanNo && touched.challanNo && (
                        <Typography variant="caption" color="error" className="mt-1">
                          {errors.challanNo}
                        </Typography>
                      )}
                    </Grid>

                    <Grid item xs={12} sm={2} md={2}>
                      <Box className="flex">
                        <button
                          type="button"
                          onClick={() =>
                            fetchChallan(values.challanNo, setFieldValue)
                          }
                          className="w-full px-4 h-10 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors flex items-center justify-center gap-2"
                        >
                          <Search className="h-4 w-4" />
                          Search
                        </button>
                      </Box>
                    </Grid>
                  </Grid>
                </CardContent>
              </Card>

              {details && (
                <Card>
                  <CardContent>
                    <Box className="flex items-center gap-2 mb-4">
                      <Truck className="h-5 w-5 text-green-600" />
                      <Typography variant="h6" className="font-semibold">
                        Challan Details
                      </Typography>
                    </Box>
                    
                    <Grid container spacing={3}>
                      <Grid item xs={12} sm={6} md={4}>
                        <FieldLabel>Challan Date</FieldLabel>
                        <CustomInput
                          name="challanDate"
                          value={values.challanDate}
                          disabled
                        />
                      </Grid>

                      <Grid item xs={12} sm={6} md={4}>
                        <FieldLabel>Challan Type</FieldLabel>
                        <CustomInput
                          name="challanType"
                          value={values.challanType}
                          disabled
                        />
                      </Grid>

                      <Grid item xs={12} sm={6} md={4}>
                        <FieldLabel>Mode</FieldLabel>
                        <CustomSelect
                          name="mode"
                          value={values.mode}
                          placeholder="Select Mode"
                          options={[
                            { label: "ROAD", value: "ROAD" },
                            { label: "AIR", value: "AIR" },
                            { label: "TRAIN", value: "TRAIN" },
                          ]}
                        />
                        {errors.mode && touched.mode && (
                          <Typography variant="caption" color="error" className="mt-1">
                            {errors.mode}
                          </Typography>
                        )}
                      </Grid>

                      <Grid item xs={12} sm={6} md={4}>
                        <FieldLabel>From Branch</FieldLabel>
                        <CustomInput
                          name="fromBranch"
                          value={values.fromBranch}
                          disabled
                        />
                      </Grid>

                      <Grid item xs={12} sm={6} md={4}>
                        <FieldLabel>To Branch</FieldLabel>
                        <CustomSelect
                          name="toBranch"
                          value={values.toBranch}
                          placeholder="Select Branch"
                          options={branches}
                        />
                        {errors.toBranch && touched.toBranch && (
                          <Typography variant="caption" color="error" className="mt-1">
                            {errors.toBranch}
                          </Typography>
                        )}
                      </Grid>

                      <Grid item xs={12} sm={6} md={4}>
                        <Box style={{ position: 'relative' }}>
                          <FieldLabel>Vehicle No</FieldLabel>
                          <CustomInput
                            name="vehicleNo"
                            value={values.vehicleNo || ""}
                            placeholder="Search Vehicle"
                            onChange={(e: any) => {
                              const term = e.target.value;
                              setFieldValue("vehicleNo", term);
                              handleVehicleSearch(term);
                            }}
                          />
                          {vehicles.length > 0 && (
                            <Box
                              sx={{
                                position: 'absolute',
                                top: '100%',
                                left: 0,
                                right: 0,
                                backgroundColor: 'white',
                                border: '1px solid #e0e0e0',
                                borderRadius: '4px',
                                maxHeight: '200px',
                                overflowY: 'auto',
                                zIndex: 1000,
                                boxShadow: '0 4px 6px rgba(0,0,0,0.1)',
                              }}
                            >
                              {vehicles.map((v, idx) => (
                                <Box
                                  key={idx}
                                  onClick={() => {
                                    setFieldValue("vehicleNo", v.value);
                                    setVehicles([]);
                                  }}
                                  sx={{
                                    padding: '8px 12px',
                                    cursor: 'pointer',
                                    '&:hover': {
                                      backgroundColor: '#f5f5f5',
                                    },
                                  }}
                                >
                                  {v.label}
                                </Box>
                              ))}
                            </Box>
                          )}
                          {errors.vehicleNo && touched.vehicleNo && (
                            <Typography variant="caption" color="error" className="mt-1">
                              {errors.vehicleNo}
                            </Typography>
                          )}
                        </Box>
                      </Grid>

                      <Grid item xs={12} sm={6} md={4}>
                        <FieldLabel>TCS No</FieldLabel>
                        <CustomInput
                          name="tcsNo"
                          value={values.tcsNo}
                          disabled
                        />
                      </Grid>

                      <Grid item xs={12} sm={6} md={4}>
                        <FieldLabel>Status</FieldLabel>
                        <CustomSelect
                          name="status"
                          value={values.status}
                          placeholder="Select Status"
                          options={[
                            { label: "Intransit", value: "Intransit" },
                            { label: "Delivered", value: "Delivered" },
                          ]}
                        />
                        {errors.status && touched.status && (
                          <Typography variant="caption" color="error" className="mt-1">
                            {errors.status}
                          </Typography>
                        )}
                      </Grid>
                    </Grid>

                    <Box className="flex justify-end mt-6">
                      <button
                        type="submit"
                        className="px-6 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors flex items-center gap-2"
                      >
                        <RefreshCw className="h-4 w-4" />
                        Update Challan
                      </button>
                    </Box>
                  </CardContent>
                </Card>
              )}
            </Form>
          )}
        </Formik>
      </Box>
    </DashboardLayout>
  );
}
