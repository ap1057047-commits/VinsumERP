"use client";

import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import api from "@/lib/api";
import styles from "./style.module.css";
import { useAppSelector } from "@/store/hooks";

export default function CustomerSobTrgt() {
  const [zones, setZones] = useState<{ text: string }[]>([]);
  const [selectedZone, setSelectedZone] = useState("");
  const [records, setRecords] = useState<any[]>([]);
  const [columns, setColumns] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");
  const { selectedBranchCode } = useAppSelector((s) => s.auth);

  useEffect(() => {
    loadZones();
  }, []);

  const loadZones = async () => {
    try {
      const res = await api.get(`/customer-sob-target/zones?branch=${selectedBranchCode}`);
      setZones(res.data || []);
    } catch (err) {
      console.error(err);
    }
  };

  const handleSearch = async () => {
    setLoading(true);
    setMessage("");
    setRecords([]);
    setColumns([]);

    if (!selectedZone) {
      setMessage("Please select zone!");
      setLoading(false);
      return;
    }

    try {
      const res = await api.get(
        `/customer-sob-target/report?zone=${encodeURIComponent(selectedZone)}`
      );

      if (res.data && res.data.length > 0) {
        const cols = Object.keys(res.data[0]);
        setColumns(cols);
        setRecords(res.data);
      } else {
        setMessage("No data found!");
      }
    } catch (err: any) {
      console.error(err);
      setMessage(err.response?.data?.message || "Failed to fetch report!");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer SOB Target</h2>

        {/* ========== FILTERS ========== */}
        <div className={styles.formRow}>
          <div>
            <FieldLabel>Zone</FieldLabel>
            <select
              className={styles.dropdown}
              value={selectedZone}
              onChange={(e) => setSelectedZone(e.target.value)}
            >
              <option value="">Select</option>
              {zones.map((z, idx) => (
                <option key={idx} value={z.text}>
                  {z.text}
                </option>
              ))}
            </select>
          </div>

          <CustomButton
            type="button"
            style={{ marginTop: "24px" }}
            onClick={handleSearch}
          >
            Search
          </CustomButton>
        </div>

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}

        {/* ========== RESULT TABLE ========== */}
        {records.length > 0 && (
          <div className={styles.tableContainer}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {columns.map((col) => (
                    <th key={col}>{col.replace(/_/g, " ")}</th>
                  ))}
                </tr>
              </thead>

              <tbody>
                {records.map((row, i) => (
                  <tr key={i}>
                    {columns.map((col) => (
                      <td key={col}>{row[col]}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
