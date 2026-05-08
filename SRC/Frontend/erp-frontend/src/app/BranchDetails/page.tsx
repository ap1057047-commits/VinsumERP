"use client";

import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import Loader from "@/components/Uiparts/Loader";
import styles from "./style.module.css";
import api from "@/lib/api";

type BranchRow = {
  "Branch code": string;
  "Branch Name": string;
  "Branch Address": string;
  "Branch City": string;
  "Branch Pincode": string;
  "Contact Person": string;
  "Contact No": string;
  GSTIN: string;
  "Branch State": string;
  Zone: string;
};

const BranchDetailsPage = () => {
  const [rows, setRows] = useState<BranchRow[]>([]);
  const [columns, setColumns] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  useEffect(() => {
    loadBranches();
  }, []);

  const loadBranches = async () => {
    setLoading(true);
    setMessage("");

    try {
      const result = await api.get(`/Branch/details`)

      if (result?.data?.length === 0) {
        setMessage("--No Data Found--");
        return;
      }

      const data = Array.isArray(result) ? result : result.data;

      setRows(data);
      setColumns(Object.keys(data[0]));
    } catch {
      setMessage("Failed to load branch details !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Branch Details</h2>

        {message && (
          <div className={styles.message}>
            {message}
          </div>
        )}

        {loading && <Loader />}

        {rows.length > 0 && (
          <div className={styles.tableWrapper}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {columns.map((col) => (
                    <th key={col}>{col}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {rows.map((row, idx) => (
                  <tr key={idx}>
                    {columns.map((col) => (
                      <td key={col}>{row[col as keyof BranchRow]}</td>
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
};

export default BranchDetailsPage;
