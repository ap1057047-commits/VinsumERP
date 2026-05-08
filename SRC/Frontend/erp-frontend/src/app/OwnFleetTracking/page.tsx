"use client";

import { API_BASE_URL } from "@/config/api";
import React, { useEffect, useState, useRef } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import Loader from "@/components/Uiparts/Loader";
import Banner from "@/components/Uiparts/Banner";
import styles from "@/components/Layout/style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import "./style.css";
import * as XLSX from "xlsx";

interface FleetLocation {
  [key: string]: string;
}

// Helper to convert camelCase or PascalCase to "Normal Header"
function toHeader(str: string) {
  return str
    .replace(/([A-Z])/g, " $1")
    .replace(/^./, (s) => s.toUpperCase())
    .trim();
}

const OwnFleetTracking: React.FC = () => {
  const tableRef = useRef<HTMLTableElement>(null);
  const [columns, setColumns] = useState<string[]>([]);
  const [rows, setRows] = useState<FleetLocation[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [apiStatus, setApiStatus] = useState<{ message: string; msgType: "info" | "success" | "error" } | null>(null);

  useEffect(() => {
    fetch(`${API_BASE_URL}Fleet/active-trips`)
      .then((res) => res.json())
      .then((data) => {
        if (data && data.length > 0) {
          setColumns(Object.keys(data[0]));
          setRows(data);
          setApiStatus({ message: "Data loaded successfully!", msgType: "success" });
        } else {
          setApiStatus({ message: "No Data Found.", msgType: "error" });
        }
        setLoading(false);
      })
      .catch(() => {
        setApiStatus({ message: "Error loading data.", msgType: "error" });
        setLoading(false);
      });
  }, []);

  const handleReload = () => {
    window.location.reload();
  };

  // Export table to Excel (using xlsx library)
  const handleExport = () => {
    if (!tableRef.current) return;
    const table = tableRef.current;

    // Convert table to worksheet
    const wb = XLSX.utils.book_new();
    const ws = XLSX.utils.table_to_sheet(table);
    XLSX.utils.book_append_sheet(wb, ws, "OwnFleetTracking");

    // Export to xlsx file
    XLSX.writeFile(wb, "OwnFleetTracking.xlsx");
  };

  return (
    <DashboardLayout>
      <div className="container" style={{ width: "100%" }}>
        <table className="tbl xGrid" style={{ width: "100%" }}>
          <tbody>
            <tr className="tblheader">
              <td style={{ textAlign: "center", fontWeight: "bold", fontSize: 20 }}>
                Own Fleet Tracking
              </td>
            </tr>
          </tbody>
        </table>
        <div className="row" style={{ textAlign: "right", marginBottom: 16 }}>
          <CustomButton
            size="large"
            type="button"
            className={styles.container_btn_file}
            onClick={handleReload} style={{ marginLeft: 16 }}>
            Refresh Data
          </CustomButton>
          <CustomButton
            size="large"
            type="button"
            className={styles.container_btn_file}
            onClick={handleExport} style={{ marginLeft: 16 }}>
            Export
          </CustomButton>
        </div>
        {apiStatus?.message && (
          <Banner message={apiStatus.message} type={apiStatus.msgType} />
        )}
        <div style={{ width: "100%", overflowX: "auto" }}>
          {loading ? (
            <Loader />
          ) : (
            <table ref={tableRef} className="fleet-table">
              <thead>
                <tr>
                  {columns.map((col) => (
                    <th key={col}>{toHeader(col)}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {rows.map((row, i) => (
                  <tr key={i}>
                    {columns.map((col) => (
                      <td key={col}>{row[col]}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </div>
    </DashboardLayout>
  );
};

export default OwnFleetTracking;