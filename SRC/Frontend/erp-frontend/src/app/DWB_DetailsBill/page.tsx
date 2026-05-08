"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";

type Option = {
  value: string;
  label: string;
};

type GridResult = {
  columns: string[];
  rows: string[][];
};

const validationSchema = Yup.object({
  fromDate: Yup.string().required(
    "Validation : Please Select From Date !"
  ),
  toDate: Yup.string().required(
    "Validation : Please Select To Date !"
  ),
});

const DWBDetailsBillPage = () => {
  const [zones, setZones] = useState<Option[]>([]);
  const [grid, setGrid] = useState<GridResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  /* Load Zones (Page_Load equivalent) */
  useEffect(() => {
    loadZones();
  }, []);

  const loadZones = async () => {
    setLoading(true);

    /**
     * Real API later:
     * GET /api/master/zones
     */
    await new Promise((r) => setTimeout(r, 400));

    setZones([
      { value: "", label: "All" },
      { value: "NORTH", label: "NORTH" },
      { value: "WEST", label: "WEST" },
      { value: "SOUTH", label: "SOUTH" },
    ]);

    setLoading(false);
  };

  const handleSearch = async (values: any) => {
    setMessage("");
    setGrid(null);
    setLoading(true);

    try {
      /**
       * GET /api/reports/dwb-details-bill
       * params: values
       */
      await new Promise((r) => setTimeout(r, 800));

      // ---- MOCK GRID ----
      const data: GridResult = {
        columns: [
          "DWB NO",
          "BILL NO",
          "BILL DATE",
          "CUSTOMER",
          "AMOUNT",
        ],
        rows: [
          ["DWB001", "BILL1001", "10-Jan-2025", "ABC LTD", "45000"],
          ["DWB002", "BILL1002", "12-Jan-2025", "XYZ PVT", "62000"],
        ],
      };

      if (data.rows.length === 0) {
        setMessage("Error : No data found !");
        return;
      }

      setGrid(data);
    } catch {
      setMessage("Error : Failed to load data !");
    } finally {
      setLoading(false);
    }
  };

  const handleExcel = async () => {
    if (!grid || grid.rows.length === 0) {
      setMessage("Validation : Please Search Data First !");
      return;
    }

    setLoading(true);

    try {
      /**
       * GET /api/reports/dwb-details-bill/excel
       */
      await new Promise((r) => setTimeout(r, 700));

      const blob = new Blob(["Excel Data"], {
        type: "application/vnd.ms-excel",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "DWBDetails_Bill.xls";
      a.click();
      window.URL.revokeObjectURL(url);
    } catch {
      setMessage("Error : Failed to export Excel !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>DWB Details (Bill)</h2>

        {message && (
          <div className={styles.message}>
            {message}
          </div>
        )}

        <Formik
          initialValues={{
            zone: "",
            fromDate: "",
            toDate: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {({ values, setFieldValue }) => (
            <Form className={styles.filterBox}>
              <div>
                <FieldLabel>Zone</FieldLabel>
                <select
                  value={values.zone}
                  onChange={(e) =>
                    setFieldValue("zone", e.target.value)
                  }
                  className={styles.dropdown}
                >
                  {zones.map((z) => (
                    <option key={z.value} value={z.value}>
                      {z.label}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <FieldLabel>From Date</FieldLabel>
                <CustomInput name="fromDate" type="date" />
              </div>

              <div>
                <FieldLabel>To Date</FieldLabel>
                <CustomInput name="toDate" type="date" />
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Search
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={handleExcel}
                >
                  Excel
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {/* Grid */}
        {grid && (
          <div className={styles.tableWrapper}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {grid.columns.map((c) => (
                    <th key={c}>{c}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {grid.rows.map((r, i) => (
                  <tr key={i}>
                    {r.map((v, j) => (
                      <td key={j}>{v}</td>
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

export default DWBDetailsBillPage;
