"use client";

import React, { useState } from "react";

import DashboardLayout from "@/components/DashboardLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";
import api from "@/lib/api";

const AppraisalReportPage = () => {
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const handleExport = async () => {
    setMessage("");
    setLoading(true);

    try {
      const res = await api.get(
        "hrms/appraisal-report/export",
        { responseType: "blob" }
      );

      const blob = new Blob([res.data], {
        type: "application/vnd.ms-excel",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "Report_Hr_Details.xlsx";
      a.click();

      window.URL.revokeObjectURL(url);
    } catch (err: any) {
      const apiMessage =
        err?.response?.data?.message ||
        "Validation : No Data Found To Export !";

      setMessage(apiMessage);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>
          Employee Appraisal Report
        </h2>

        {/* divMsg equivalent */}
        {message && (
          <div className={styles.message}>
            {message}
          </div>
        )}

        <CustomButton onClick={handleExport} disabled={loading}>
          Export to Excel
        </CustomButton>

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default AppraisalReportPage;
