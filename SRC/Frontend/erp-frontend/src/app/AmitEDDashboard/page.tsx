"use client";

import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import Loader from "@/components/Uiparts/Loader";
import styles from "./style.module.css";

type Grid = {
  title: string;
  columns: string[];
  rows: string[][];
  key: string;
};

const AmitEDDashboardPage = () => {
  const [grids, setGrids] = useState<Grid[]>([]);
  const [detailHtml, setDetailHtml] = useState<string>("");
  const [loading, setLoading] = useState(false);

  /* Page_Load equivalent */
  useEffect(() => {
    loadDashboard();
  }, []);

  const loadDashboard = async () => {
    setLoading(true);

    /**
     * GET /api/dashboard/amit-ed
     * Returns array of tables
     */
    await new Promise((r) => setTimeout(r, 800));

    // ---- MOCK DATA (maps exactly to ds.Tables[0..7]) ----
    setGrids([
      {
        key: "CP",
        title: "Connectivity pending",
        columns: ["Branch", "Count"],
        rows: [["DEL", "12"], ["MUM", "7"]],
      },
      {
        key: "ITD",
        title: "In transit dockets (except delivery end )",
        columns: ["Branch", "Count"],
        rows: [["DEL", "35"], ["BLR", "18"]],
      },
      {
        key: "PODUP",
        title: "POD upload pending",
        columns: ["Branch", "Count"],
        rows: [["DEL", "21"]],
      },
      {
        key: "PODDP",
        title: "Pod dispatch pending",
        columns: ["Branch", "Count"],
        rows: [["MUM", "9"]],
      },
      {
        key: "STOCK",
        title: "Total stock in dockets in tons",
        columns: ["Branch", "Tons"],
        rows: [["DEL", "120.5"]],
      },
      {
        key: "DUB",
        title: "Total Delivered Un-Billed",
        columns: ["Branch", "Amount"],
        rows: [["DEL", "245000"]],
      },
      {
        key: "OS",
        title: "Outstanding age wise",
        columns: ["0-30", "31-60", "61-90", "90+"],
        rows: [["120000", "80000", "45000", "30000"]],
      },
      {
        key: "CCM",
        title: "Collection current month Age Wise",
        columns: ["0-15", "16-30", "31+"],
        rows: [["150000", "60000", "20000"]],
      },
    ]);

    setLoading(false);
  };

  /* Drill-down (GetDetails WebMethod) */
  const loadDetails = async (
    type: string,
    daysFrom = "0",
    daysTo = "0",
    below = "0",
    above = "0"
  ) => {
    setLoading(true);

    /**
     * POST /api/dashboard/amit-ed/details
     * body: { type, daysFrom, daysTo, below, above }
     * Response: HTML
     */
    await new Promise((r) => setTimeout(r, 700));

    // ---- MOCK HTML ----
    setDetailHtml(`
      <table border="1" width="100%">
        <tr><th>DWB NO</th><th>Branch</th><th>Days</th></tr>
        <tr><td>DWB1001</td><td>DEL</td><td>45</td></tr>
        <tr><td>DWB1002</td><td>MUM</td><td>62</td></tr>
      </table>
    `);

    setLoading(false);
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Amit ED Dashboard</h2>

        {grids.map((g) => (
          <div key={g.key} className={styles.card}>
            <table className={styles.table}>
              <thead>
                <tr>
                  <th
                    colSpan={g.columns.length}
                    className={styles.heading}
                  >
                    {g.title}
                  </th>
                </tr>
                <tr className={styles.header}>
                  {g.columns.map((c) => (
                    <th key={c}>{c.replaceAll("_", " ")}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {g.rows.map((r, i) => (
                  <tr key={i}>
                    {r.map((v, j) => (
                      <td
                        key={j}
                        onClick={() => loadDetails(g.key)}
                        className={styles.clickable}
                      >
                        <b>{v}</b>
                      </td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ))}

        {/* Drill-down output */}
        {detailHtml && (
          <div className={styles.detailBox}>
            <h3>Details</h3>
            <div
              dangerouslySetInnerHTML={{ __html: detailHtml }}
            />
          </div>
        )}

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default AmitEDDashboardPage;
