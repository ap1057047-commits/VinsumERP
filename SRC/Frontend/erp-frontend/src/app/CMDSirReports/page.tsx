"use client";

import React, { useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";
import api from "@/lib/api";

type Row = Record<string, string>;

const reportTypes = [
  { value: "", label: "Select Report" },
  { value: "OAW", label: "Outstanding Aging Wise" },
  { value: "USAW", label: "Unsubmitted Aging Wise" },
  { value: "SOAW", label: "Submitted Aging Wise" },
  { value: "DUBAW", label: "Delivered Unbilled Aging Wise" },
  { value: "UDUNBAW", label: "Undelivered Unbilled Aging Wise" },
  { value: "UBDRAW", label: "Unbilled Dockets Detail" },
  { value: "CAW", label: "Collection Aging Wise" },
  { value: "LDF", label: "Late Docket Formation" },
  { value: "CDAO", label: "Connect Delay at Origin" },
];

const CMDSirReportsPage = () => {
  const [reportType, setReportType] = useState("");
  const [rows, setRows] = useState<Row[]>([]);
  const [columns, setColumns] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const handleShow = async () => {
    setMessage("");
    setLoading(true);

    try {
      if (!reportType) {
        setMessage("Please Select Report Type !");
        return;
      }

      const res = await api.get("/reports/cmd-sir", {
        params: { type: reportType },
      });

      if (res.data.rows.length === 0) {
        setMessage("-- No Data Found --");
        setRows([]);
        setColumns([]);
        return;
      }

      setColumns(res.data.columns);
      setRows(res.data.rows);
    } catch (err) {
      console.error(err);
      setMessage("Error while fetching report !");
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async () => {
    setMessage("");
    setLoading(true);

    try {
      if (!reportType) {
        setMessage("Please Select Report Type !");
        return;
      }

      const res = await api.get(
        "/reports/cmd-sir/export",
        {
          params: { type: reportType },
          responseType: "blob",
        }
      );

      const blob = new Blob([res.data], {
        type: "application/vnd.ms-excel",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = `${reportType}_Report.xlsx`;
      a.click();
      window.URL.revokeObjectURL(url);
    } catch (err) {
      console.error(err);
      setMessage("Failed to export report !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>CMD / SIR Reports</h2>

        {message && (
          <div className={styles.message}>
            {message}
          </div>
        )}

        <div className={styles.filterRow}>
          <div>
            <FieldLabel>Report Type</FieldLabel>
            <select
              value={reportType}
              onChange={(e) => setReportType(e.target.value)}
              className={styles.dropdown}
            >
              {reportTypes.map((r) => (
                <option key={r.value} value={r.value}>
                  {r.label}
                </option>
              ))}
            </select>
          </div>

          <div className={styles.buttonRow}>
            <CustomButton onClick={handleShow}>
              Show
            </CustomButton>
            <CustomButton onClick={handleExport}>
              Export to Excel
            </CustomButton>
          </div>
        </div>

        {rows.length > 0 && (
          <div className={styles.tableWrapper}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {columns.map((c) => (
                    <th key={c}>{c.replaceAll("_", " ")}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {rows.map((r, idx) => (
                  <tr key={idx}>
                    {columns.map((c) => (
                      <td key={c}>{r[c]}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default CMDSirReportsPage;
