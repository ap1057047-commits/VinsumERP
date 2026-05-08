"use client";

import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import Loader from "@/components/Uiparts/Loader";
import styles from "./style.module.css";
import api from "@/lib/api";

type Dept = "HR" | "AD" | "CC";

type TableData = {
  columns: string[];
  rows: string[][];
};

const DepartmentDiscussionDashboard = () => {
  const [departments, setDepartments] = useState<Dept[]>([]);
  const [activeDept, setActiveDept] = useState<Dept | null>(null);
  const [tableData, setTableData] = useState<TableData | null>(null);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  useEffect(() => {
    loadDashboard();
  }, []);

  const loadDashboard = async () => {
    setLoading(true);
    setMessage("");

    try {
      const res = await api.get<string[]>(
        "/dashboard/department-discussion"
      );

      if (res.data.length === 0) {
        setMessage("--No Data Found--");
        return;
      }

      setDepartments(res.data as Dept[]);
    } catch (err) {
      console.error(err);
      setMessage("Failed to load dashboard !");
    } finally {
      setLoading(false);
    }
  };

  const loadDetails = async (dept: Dept) => {
    setActiveDept(dept);
    setTableData(null);
    setLoading(true);
    setMessage("");

    try {
      const res = await api.get<TableData>(
        `/dashboard/department-discussion/${dept}`
      );

      if (res.data.rows.length === 0) {
        setMessage("--No Data Found--");
        return;
      }

      setTableData(res.data);
    } catch (err) {
      console.error(err);
      setMessage("Error while fetching discussion points !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Department Discussion Dashboard</h2>

        {message && (
          <div className={styles.message}>
            {message}
          </div>
        )}

        <div className={styles.cardRow}>
          {departments.map((dpt) => (
            <div
              key={dpt}
              className={`${styles.card} ${
                activeDept === dpt ? styles.activeCard : ""
              }`}
              onClick={() => loadDetails(dpt)}
            >
              {dpt}
            </div>
          ))}
        </div>

        {loading && <Loader />}

        {tableData && (
          <div className={styles.tableWrapper}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {tableData.columns.map((c) => (
                    <th key={c}>{c.replaceAll("_", " ")}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {tableData.rows.map((row, idx) => (
                  <tr key={idx}>
                    {row.map((cell, cIdx) => (
                      <td key={cIdx}>
                        <b>{cell}</b>
                      </td>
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

export default DepartmentDiscussionDashboard;
