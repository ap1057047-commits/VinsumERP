"use client";
import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";
import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import api from "@/lib/api";

const CustomerMISReportMAndM = () => {
  const reportTypes = [
    { label: "Excel", value: "xls" },
    { label: "Comma Separated File", value: "csv" },
  ];

  const [modes, setModes] = useState<{ label: string; value: string }[]>([]);
  const stockTypes = [
    { label: "Both", value: "B" },
    { label: "Incoming", value: "I" },
    { label: "Outgoing", value: "O" },
  ];
  const subTypes = [
    { label: "With Delivered DWB", value: "WD" },
    { label: "Without Delivered DWB", value: "WOD" },
  ];
  const [plants, setPlants] = useState<{ label: string; value: string }[]>([]);
  const [records, setRecords] = useState<any[]>([]);
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);

  const validationSchema = Yup.object({
    fromDate: Yup.string().required("Please select From Date!"),
    toDate: Yup.string().required("Please select To Date!"),
  });

  useEffect(() => {
    const fetchDropdowns = async () => {
      try {
        setLoading(true);

        const modeRes = await api.get("/dropdown/modes");
        const modeOptions = modeRes.data.map((m: any) => ({
          label: m.Description || m.label,
          value: m.Code || m.value,
        }));
        setModes([{ label: "All", value: "" }, ...modeOptions]);

        const plantRes = await api.get("/dropdown/plants");
        const plantOptions = plantRes.data.map((p: any) => ({
          label: p.BranchName || p.label,
          value: p.BranchCode || p.value,
        }));
        setPlants([{ label: "All", value: "" }, ...plantOptions]);
      } catch (err) {
        console.error("Error loading dropdowns:", err);
        setMessage("Failed to load dropdown data!");
      } finally {
        setLoading(false);
      }
    };

    fetchDropdowns();
  }, []);

  const handleSearch = async (values: any) => {
    setLoading(true);
    setMessage("");
    setRecords([]);

    try {
      const response = await api.get(
        `/mis/m-and-m-report?fromDate=${values.fromDate}&toDate=${values.toDate}&reportType=${values.reportType}&mode=${values.mode}&stockType=${values.stockType}&subType=${values.subType}&plant=${values.plant}`
      );

      if (response.data && response.data.length > 0) {
        setRecords(response.data);
      } else {
        setMessage("No records found for selected filters!");
      }
    } catch (err: any) {
      console.error("Error fetching report:", err);
      setMessage(err.response?.data?.message || "Failed to fetch data!");
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async (values: any) => {
    try {
      setLoading(true);

      const response = await api.get(
        `/mis/m-and-m-report/export?fromDate=${values.fromDate}&toDate=${values.toDate}&reportType=${values.reportType}&mode=${values.mode}&stockType=${values.stockType}&subType=${values.subType}&plant=${values.plant}`,
        { responseType: "blob" }
      );

      const blob = new Blob([response.data], {
        type: response.headers["content-type"],
      });
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement("a");
      link.href = url;
      link.download = `CustomerMIS_MAndM_Report.${values.reportType}`;
      link.click();
      window.URL.revokeObjectURL(url);

      setMessage("Export successful!");
    } catch (err: any) {
      console.error("Export failed:", err);
      setMessage(err.response?.data?.message || "Failed to export report!");
    } finally {
      setLoading(false);
    }
  };

  const handleReset = (resetForm: () => void) => {
    resetForm();
    setRecords([]);
    setMessage("");
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Customer MIS Report (M & M)</h2>

        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            reportType: "xls",
            mode: "",
            stockType: "B",
            subType: "WD",
            plant: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSearch}
        >
          {({ values, isSubmitting, resetForm, setFieldValue }) => (
            <Form>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>From Date</FieldLabel>
                  <CustomInput name="fromDate" type="date" />
                </div>
                <div>
                  <FieldLabel>To Date</FieldLabel>
                  <CustomInput name="toDate" type="date" />
                </div>

                <div>
                  <FieldLabel>Report Type</FieldLabel>
                  <select
                    name="reportType"
                    value={values.reportType}
                    onChange={(e) =>
                      setFieldValue("reportType", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    {reportTypes.map((r) => (
                      <option key={r.value} value={r.value}>
                        {r.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Mode</FieldLabel>
                  <select
                    name="mode"
                    value={values.mode}
                    onChange={(e) => setFieldValue("mode", e.target.value)}
                    className={styles.dropdown}
                  >
                    {modes.map((m) => (
                      <option key={m.value} value={m.value}>
                        {m.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Stock Type</FieldLabel>
                  <select
                    name="stockType"
                    value={values.stockType}
                    onChange={(e) => setFieldValue("stockType", e.target.value)}
                    className={styles.dropdown}
                  >
                    {stockTypes.map((s) => (
                      <option key={s.value} value={s.value}>
                        {s.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Sub Type</FieldLabel>
                  <select
                    name="subType"
                    value={values.subType}
                    onChange={(e) => setFieldValue("subType", e.target.value)}
                    className={styles.dropdown}
                  >
                    {subTypes.map((s) => (
                      <option key={s.value} value={s.value}>
                        {s.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Plant</FieldLabel>
                  <select
                    name="plant"
                    value={values.plant}
                    onChange={(e) => setFieldValue("plant", e.target.value)}
                    className={styles.dropdown}
                  >
                    {plants.map((p) => (
                      <option key={p.value} value={p.value}>
                        {p.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit" disabled={isSubmitting}>
                  Search
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={() => handleExport(values)}
                  disabled={!records.length}
                >
                  Export {values.reportType.toUpperCase()}
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={() => handleReset(resetForm)}
                >
                  Reset
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}

        {records.length > 0 && (
          <div className={styles.tableContainer}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {Object.keys(records[0]).map((col) => (
                    <th key={col}>{col.replace(/_/g, " ")}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {records.map((row, i) => (
                  <tr key={i}>
                    {Object.values(row).map((val, j) => (
                      <td key={j}>{val?.toString()}</td>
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

export default CustomerMISReportMAndM;
