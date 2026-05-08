"use client";

import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import Loader from "@/components/Uiparts/Loader";
import styles from "./style.module.css";
import api from "@/lib/api";

type DashboardTable = {
  title: string;
  columns: string[];
  rows: (string | number)[][];
};

const BillDashboardPage = () => {
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");
  const [tables, setTables] = useState<DashboardTable[]>([]);

  useEffect(() => {
    loadDashboard();
  }, []);

  const loadDashboard = async () => {
    setLoading(true);
    setMessage("");

    try {
      const res = await api.get("finance/bill-dashboard");
      setTables(res.data.data);
    } catch (err: any) {
      setMessage(
        err?.response?.data?.message ||
        "Failed to load dashboard data !"
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Bill Dashboard</h2>

        {message && (
          <div className={styles.message}>
            {message}
          </div>
        )}

        {loading && <Loader />}

        <div className={styles.gridWrapper}>
          {tables.map((tbl, idx) => (
            <div key={idx} className={styles.tableCard}>
              <div className={styles.tableTitle}>
                {tbl.title}
              </div>

              <div className={styles.tableWrapper}>
                <table className={styles.table}>
                  <thead>
                    <tr>
                      {tbl.columns.map((c) => (
                        <th key={c}>{c}</th>
                      ))}
                    </tr>
                  </thead>
                  <tbody>
                    {tbl.rows.map((row, rIdx) => (
                      <tr key={rIdx}>
                        {row.map((cell, cIdx) => (
                          <td key={cIdx}>{cell}</td>
                        ))}
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          ))}
        </div>
      </div>
    </DashboardLayout>
  );
};

export default BillDashboardPage;
