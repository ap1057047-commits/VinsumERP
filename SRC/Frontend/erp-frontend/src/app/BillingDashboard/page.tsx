"use client";
import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import {
  Card,
  CardContent,
  Typography,
  Box,
  Container,
} from "@mui/material";
import Grid from "@mui/material/Grid";
import DashboardIcon from "@mui/icons-material/Dashboard";
import AttachMoneyIcon from "@mui/icons-material/AttachMoney";
import LocalShippingIcon from "@mui/icons-material/LocalShipping";
import CheckCircleIcon from "@mui/icons-material/CheckCircle";
import WarningIcon from "@mui/icons-material/Warning";

import Loader from "@/components/Uiparts/Loader";
import api from "@/lib/api";

// Metric type
type Metric = {
  count: number;
  amount: number;
  asOfDate: string;
};

// Dashboard summary
type DashboardData = {
  totalUnbilled: Metric;
  undeliveredUnbilled: Metric;
  deliveredUnbilled: Metric;
};

// Map empCode to header text (like hdr1018, hdr1214 etc.)
const headers: Record<string, string> = {
  "1018":
    "THIS BELOW UN-BILLED-SHIPMENTS ONLY FOR CCP TO ALL CCP-PLANT (OUTGOING OR INCOMING)",
  "1214":
    "THIS BELOW UN-BILLED-SHIPMENTS ONLY FOR CCP TO (DWR,AMD AND SND) (OUTGOING OR INCOMING)",
  "61409":
    "THIS BELOW UN-BILLED-SHIPMENTS ONLY FOR CCP TO DWR (OUTGOING OR INCOMING)",
  "61344":
    "THIS BELOW UN-BILLED-SHIPMENTS ONLY FOR CCP TO RDP (OUTGOING OR INCOMING)",
  "61446":
    "THIS BELOW UN-BILLED-SHIPMENTS ONLY FOR CCP TO LKO (OUTGOING OR INCOMING)",
  "60385":
    "THIS BELOW UN-BILLED-SHIPMENTS ONLY FOR CCP TO JSP (OUTGOING OR INCOMING)",
};

export default function BillingDashboardPage() {
  const [loading, setLoading] = useState(false);
  const [data, setData] = useState<DashboardData | null>(null);
  const [ccpMessages, setCcpMessages] = useState<any>(null);
  const [userCode, setUserCode] = useState<string>("1018"); // mock, replace with session/auth
  const [error, setError] = useState<string>("");

  // Fetch dashboard + CCP messages
  const fetchDashboard = async () => {
    setLoading(true);
    setError("");
    try {
      // Summary
      const res = await api.get("/BillingDashboard/dashboard-data");
      setData(res.data);

      // CCP shipments only for specific empCodes
      if (headers[userCode]) {
        const ccpRes = await api.get(
          "/BillingDashboard/ccp-unbilled-shipments",
          { params: { empCode: userCode } }
        );
        setCcpMessages(ccpRes.data || null);
      }
    } catch (err) {
      console.error("Error fetching billing dashboard", err);
      setError("Failed to fetch dashboard data");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchDashboard();
  }, []);

  // Render one metric card
  const renderMetric = (
    title: string,
    metric: Metric,
    icon: React.ReactNode,
    color: string,
    bgColor: string
  ) => (
    <Grid item xs={12} sm={6} md={4}>
      <Card
        elevation={2}
        sx={{
          borderRadius: 1.5,
          borderLeft: `4px solid ${color}`,
          transition: "transform 0.2s, box-shadow 0.2s",
          "&:hover": {
            transform: "translateY(-4px)",
            boxShadow: "0 8px 16px rgba(0,0,0,0.1)",
          },
        }}
      >
        <CardContent sx={{ p: 2 }}>
          <Box sx={{ display: "flex", alignItems: "center", mb: 1.5 }}>
            <Box
              sx={{
                width: 40,
                height: 40,
                borderRadius: "8px",
                display: "flex",
                alignItems: "center",
                justifyContent: "center",
                backgroundColor: bgColor,
                mr: 1.5,
              }}
            >
              {icon}
            </Box>
            <Typography
              variant="subtitle2"
              fontWeight="600"
              color="#333"
              sx={{ fontSize: "0.9rem" }}
            >
              {title}
            </Typography>
          </Box>
          <Box sx={{ ml: 0.5 }}>
            <Box sx={{ mb: 1 }}>
              <Typography variant="body2" color="text.secondary" sx={{ fontSize: "0.75rem" }}>
                Count
              </Typography>
              <Typography variant="h6" fontWeight="700" color="#2c3e50">
                {metric.count.toLocaleString("en-IN")}
              </Typography>
            </Box>
            <Box sx={{ mb: 1 }}>
              <Typography variant="body2" color="text.secondary" sx={{ fontSize: "0.75rem" }}>
                Amount
              </Typography>
              <Typography variant="h6" fontWeight="700" sx={{ color }}>
                ₹{metric.amount.toLocaleString("en-IN")}
              </Typography>
            </Box>
            <Box>
              <Typography variant="body2" color="text.secondary" sx={{ fontSize: "0.75rem" }}>
                As of Date
              </Typography>
              <Typography variant="body2" fontWeight="600" color="#6c757d">
                {metric.asOfDate}
              </Typography>
            </Box>
          </Box>
        </CardContent>
      </Card>
    </Grid>
  );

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
            <DashboardIcon sx={{ fontSize: 22, color: "#667eea" }} />
            Billing Dashboard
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
            Overview of billing metrics and un-billed shipments
          </Typography>
        </Box>

        {/* Error Message */}
        {error && (
          <Card
            elevation={2}
            sx={{
              mb: 2,
              borderRadius: 1.5,
              borderLeft: "4px solid #ef4444",
            }}
          >
            <CardContent sx={{ p: 2 }}>
              <Typography
                variant="body2"
                sx={{
                  color: "#ef4444",
                  fontWeight: 600,
                }}
              >
                {error}
              </Typography>
            </CardContent>
          </Card>
        )}

        {/* Blinker style for CCP messages */}
        <style jsx>{`
          @keyframes blinker {
            50% {
              opacity: 0;
            }
          }
          .blink-animation {
            animation: blinker 1s linear infinite;
          }
        `}</style>

        {/* Summary Metrics */}
        {data ? (
          <Grid container spacing={2} sx={{ mb: 2 }}>
            {renderMetric(
              "Total Un-Billed",
              data.totalUnbilled,
              <AttachMoneyIcon sx={{ fontSize: 22, color: "#667eea" }} />,
              "#667eea",
              "#f0f4ff"
            )}
            {renderMetric(
              "Un-Delivered Un-Billed",
              data.undeliveredUnbilled,
              <LocalShippingIcon sx={{ fontSize: 22, color: "#f59e0b" }} />,
              "#f59e0b",
              "#fffbeb"
            )}
            {renderMetric(
              "Delivered Un-Billed",
              data.deliveredUnbilled,
              <CheckCircleIcon sx={{ fontSize: 22, color: "#10b981" }} />,
              "#10b981",
              "#f0fdf4"
            )}
          </Grid>
        ) : (
          !loading && (
            <Card elevation={2} sx={{ borderRadius: 1.5, p: 4, textAlign: "center", mb: 2 }}>
              <Typography variant="body1" color="text.secondary">
                No dashboard data available
              </Typography>
            </Card>
          )
        )}

        {/* CCP Headers + Messages */}
        {headers[userCode] && (
          <Card
            elevation={2}
            sx={{
              mb: 2,
              borderRadius: 1.5,
              borderTop: "3px solid #3b82f6",
            }}
          >
            <CardContent sx={{ p: 2 }}>
              <Box sx={{ display: "flex", alignItems: "flex-start", gap: 1 }}>
                <WarningIcon sx={{ fontSize: 20, color: "#3b82f6", mt: 0.5 }} />
                <Typography
                  variant="subtitle1"
                  fontWeight="600"
                  sx={{
                    color: "#3b82f6",
                    fontSize: "0.95rem",
                  }}
                >
                  {headers[userCode]}
                </Typography>
              </Box>
            </CardContent>
          </Card>
        )}

        {/* CCP Messages - Blinking alerts */}
        {ccpMessages?.resultSetA?.message && (
          <Card
            elevation={2}
            sx={{
              mb: 2,
              borderRadius: 1.5,
              borderLeft: "4px solid #ef4444",
            }}
            className="blink-animation"
          >
            <CardContent sx={{ p: 2 }}>
              <Typography
                variant="body1"
                fontWeight="600"
                sx={{
                  color: "#ef4444",
                  textAlign: "center",
                }}
              >
                {ccpMessages.resultSetA.message}
              </Typography>
            </CardContent>
          </Card>
        )}

        {ccpMessages?.resultSetB?.message && (
          <Card
            elevation={2}
            sx={{
              mb: 2,
              borderRadius: 1.5,
              borderLeft: "4px solid #ef4444",
            }}
            className="blink-animation"
          >
            <CardContent sx={{ p: 2 }}>
              <Typography
                variant="body1"
                fontWeight="600"
                sx={{
                  color: "#ef4444",
                  textAlign: "center",
                }}
              >
                {ccpMessages.resultSetB.message}
              </Typography>
            </CardContent>
          </Card>
        )}

        {ccpMessages?.resultSetC?.message && (
          <Card
            elevation={2}
            sx={{
              mb: 2,
              borderRadius: 1.5,
              borderLeft: "4px solid #ef4444",
            }}
            className="blink-animation"
          >
            <CardContent sx={{ p: 2 }}>
              <Typography
                variant="body1"
                fontWeight="600"
                sx={{
                  color: "#ef4444",
                  textAlign: "center",
                }}
              >
                {ccpMessages.resultSetC.message}
              </Typography>
            </CardContent>
          </Card>
        )}
      </Container>
      {loading && <Loader />}
    </DashboardLayout>
  );
}
