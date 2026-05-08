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
import DeleteIcon from "@mui/icons-material/Delete";
import SearchIcon from "@mui/icons-material/Search";
import RestartAltIcon from "@mui/icons-material/RestartAlt";
import LocalShippingIcon from "@mui/icons-material/LocalShipping";

import Loader from "@/components/Uiparts/Loader";
import api from "@/lib/api";

interface ChallanData {
  challanNo: string;
  challanDate: string;
  challanType: string;
  mode: string;
  fromBranch: string;
  toBranch: string;
  weight: number;
  packages: number;
  status: string;
  vehicleNo: string;
  tcsNo: string;
  tcsWeight: number;
}

const schema = Yup.object().shape({
  challanNo: Yup.string()
    .required("Please enter Challan Number")
    .min(3, "Minimum 3 characters required")
    .matches(/^[A-Za-z0-9]+$/, "Only letters and numbers allowed"),
});

export default function ChallanDeletePage() {
  const [loading, setLoading] = useState(false);
  const [challan, setChallan] = useState<ChallanData | null>(null);
  const [message, setMessage] = useState("");

  const handleSearch = async (challanNo: string) => {
    if (!challanNo) {
      setMessage("Please enter a valid challan number.");
      return;
    }
    setLoading(true);
    setMessage("");
    try {
      const res = await api.get(`ChallanDeleteIT/challan/${challanNo}`);
      if (res.data && res.data.challanNo) {
        setChallan(res.data);
      } else {
        setChallan(null);
        setMessage("No challan found for this number.");
      }
    } catch {
      setMessage("Failed to fetch challan details.");
      setChallan(null);
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async () => {
    if (!challan) return;
    if (challan.status !== "Intransit") {
      setMessage("Only Intransit challans can be deleted.");
      return;
    }
    setLoading(true);
    setMessage("");
    try {
      await api.delete(`ChallanDeleteIT/challan/${challan.challanNo}`);
      setMessage("Challan deleted successfully");
      setChallan(null);
    } catch {
      setMessage("Failed to delete challan");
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
            <DeleteIcon sx={{ fontSize: 22, color: "#667eea" }} />
            Delete Challan (IT)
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
            Search and delete in-transit challans
          </Typography>
        </Box>

        {/* Message Display */}
        {message && (
          <Card
            elevation={2}
            sx={{
              mb: 2,
              borderRadius: 1.5,
              borderLeft: message.includes("success") || message.includes("successfully") || message.includes("deleted")
                ? "4px solid #10b981" 
                : "4px solid #ef4444",
            }}
          >
            <CardContent sx={{ p: 2 }}>
              <Typography
                variant="body2"
                sx={{
                  color: message.includes("success") || message.includes("successfully") || message.includes("deleted")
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
          initialValues={{ challanNo: "" }}
          validationSchema={schema}
          onSubmit={(values) => handleSearch(values.challanNo)}
        >
          {({ values, handleSubmit, setFieldValue }) => (
            <Form onSubmit={handleSubmit}>
              {/* Search Card */}
              <Card elevation={2} sx={{ mb: 2, borderRadius: 1.5 }}>
                <CardContent sx={{ p: 2 }}>
                  <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ mb: 2, fontSize: "0.95rem" }}>
                    Challan Search
                  </Typography>
                  <Grid container spacing={2}>
                    <Grid size={{ xs: 12, sm: 8, md: 9 }}>
                      <Typography
                        variant="subtitle2"
                        fontWeight="600"
                        sx={{ mb: 0.5, color: "#444", fontSize: "0.8rem" }}
                      >
                        Challan Number
                      </Typography>
                      <TextField
                        fullWidth
                        size="small"
                        name="challanNo"
                        value={values.challanNo}
                        placeholder="Enter Challan No"
                        onChange={(e: any) =>
                          setFieldValue("challanNo", e.target.value)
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
                            setFieldValue("challanNo", "");
                            setChallan(null);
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

              {challan && (
                <>
                  {/* Challan Details Card */}
                  <Card elevation={2} sx={{ mb: 2, borderRadius: 1.5, borderLeft: "4px solid #667eea" }}>
                    <CardContent sx={{ p: 2 }}>
                      <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ mb: 2, fontSize: "0.95rem" }}>
                        Challan Information
                      </Typography>
                      <Grid container spacing={2}>
                        {[
                          { label: "Challan No", value: challan.challanNo },
                          { label: "Date", value: challan.challanDate },
                          { label: "Type", value: challan.challanType },
                          { label: "Mode", value: challan.mode },
                          { label: "From Branch", value: challan.fromBranch },
                          { label: "To Branch", value: challan.toBranch },
                          { label: "Weight", value: challan.weight },
                          { label: "Packages", value: challan.packages },
                          { label: "Vehicle No", value: challan.vehicleNo },
                          { label: "TCS No", value: challan.tcsNo },
                          { label: "TCS Weight", value: challan.tcsWeight },
                          { label: "Status", value: challan.status },
                        ].map((f) => (
                          <Grid
                            key={f.label}
                            size={{ xs: 12, sm: 6, md: 3 }}
                          >
                            <Typography variant="body2" color="text.secondary" sx={{ fontSize: "0.75rem" }}>
                              {f.label}
                            </Typography>
                            <Typography 
                              variant="body1" 
                              fontWeight="600" 
                              color={f.label === "Status" && challan.status === "Intransit" ? "#10b981" : "#2c3e50"}
                            >
                              {String(f.value ?? "-")}
                            </Typography>
                          </Grid>
                        ))}
                      </Grid>
                    </CardContent>
                  </Card>

                  {/* Delete Action Card */}
                  <Card elevation={2} sx={{ borderRadius: 1.5, borderLeft: "4px solid #ef4444" }}>
                    <CardContent sx={{ p: 2 }}>
                      <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between", flexWrap: "wrap", gap: 2 }}>
                        <Box sx={{ display: "flex", alignItems: "center", gap: 1 }}>
                          <LocalShippingIcon sx={{ fontSize: 20, color: "#ef4444" }} />
                          <Typography variant="subtitle1" fontWeight="600" color="#333" sx={{ fontSize: "0.95rem" }}>
                            Delete Challan
                          </Typography>
                        </Box>
                        <button
                          type="button"
                          onClick={handleDelete}
                          disabled={challan.status !== "Intransit"}
                          className={`flex items-center justify-center gap-2 px-6 py-2.5 text-white text-sm font-medium rounded-md transition-colors duration-200 focus:outline-none focus:ring-2 focus:ring-offset-2 ${
                            challan.status === "Intransit"
                              ? "bg-red-600 hover:bg-red-700 focus:ring-red-500"
                              : "bg-gray-400 cursor-not-allowed"
                          }`}
                        >
                          <DeleteIcon sx={{ fontSize: 18 }} />
                          Delete Challan
                        </button>
                      </Box>
                      {challan.status !== "Intransit" && (
                        <Typography variant="body2" color="text.secondary" sx={{ mt: 1, fontSize: "0.75rem" }}>
                          Only challans with "Intransit" status can be deleted.
                        </Typography>
                      )}
                    </CardContent>
                  </Card>
                </>
              )}
            </Form>
          )}
        </Formik>

        {!challan && !loading && !message && (
          <Card elevation={2} sx={{ borderRadius: 1.5, p: 4, textAlign: "center" }}>
            <Typography variant="body1" color="text.secondary">
              Enter a Challan Number to search for details.
            </Typography>
          </Card>
        )}
      </Container>
      {loading && <Loader />}
    </DashboardLayout>
  );
}
