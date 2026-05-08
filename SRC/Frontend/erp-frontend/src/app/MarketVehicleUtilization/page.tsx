"use client";

import { API_BASE_URL } from "@/config/api";
import React, { useEffect, useState, useRef } from "react";
import { Formik, Form, ErrorMessage } from "formik";
import Grid from "@mui/material/Grid";
import DashboardLayout from "@/components/DashboardLayout";
import Banner from "@/components/Uiparts/Banner";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomMutliSelect from "@/components/Uiparts/CustomMultiSelect";
import CustomeListBox from "@/components/Uiparts/CustomeListBox";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import styles from "@/components/Layout/style.module.css";
import SearchIcon from "@mui/icons-material/Search";
import DownloadIcon from "@mui/icons-material/Download";
import RestartAltIcon from "@mui/icons-material/RestartAlt";
import Loader from "@/components/Uiparts/Loader";
import * as XLSX from "xlsx";
import "./style.css";

async function fetchBranchesApi(zones?: string[]): Promise<{ branchCode: string; branchDisplay: string }[]> {
    // If zones array provided, call backend with POST body containing zone names
    // if (Array.isArray(zones) && zones.length > 0) {
    const res = await fetch(`${API_BASE_URL}Branch/branches-by-zone`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(zones),
    });
    if (!res.ok) throw new Error(`Failed to fetch branches by zones: ${res.statusText}`);
    return await res.json();
    // }
}

type FormValues = {
    selectedZones: string[];
    selectedBranches: string[];
    reportType: string;
    fromDate: string;
    toDate: string;
};

const initialValues: FormValues = {
    selectedZones: [],
    selectedBranches: [],
    reportType: "",
    fromDate: "",
    toDate: "",
};

// Helper to convert camelCase or PascalCase to "Normal Header"
function toHeader(str: string) {
    return str
        .replace(/([A-Z])/g, " $1")
        .replace(/^./, (s) => s.toUpperCase())
        .trim();
}

export default function MarketVehicleUtilization(): React.JSX.Element {
    const tableRef = useRef<HTMLTableElement>(null);
    const [zones, setZones] = useState<{ zone: string }[]>([]);
    const [branches, setBranches] = useState<{ branchCode: string; branchDisplay: string }[]>([]);
    const [reportTypes, setReportTypes] = useState<{ label: string; value: string }[]>([]);
    const [apiStatus, setApiStatus] = useState<{ message: string; msgType: "info" | "success" | "error" } | null>(null);
    const [columns, setColumns] = useState<string[]>([]);
    const [rows, setRows] = useState<any[]>([]);
    const [loading, setLoading] = useState(false);

    // load initial dropdown data from backend
    useEffect(() => {
        // let mounted = true;
        (async () => {
            try {
                // const [z, b, r] = await Promise.all([fetchZonesApi(), fetchBranchesApi(""), fetchReportTypesApi()]);
                // if (!mounted) return;

                fetch(`${API_BASE_URL}Branch/zones?branchType=CRPRT`)
                    .then((res) => res.json())
                    .then((data) => setZones(data))
                    .finally(() => setLoading(false));

                setReportTypes([{ label: 'Pickup', value: 'P' }, { label: 'Drs', value: 'D' }]);
            } catch (err: any) {
                // if (!mounted) return;
                setApiStatus({ message: `Error loading Zones: ${err?.message || err}`, msgType: "error" });
                setZones([]);
                setBranches([]);
                setReportTypes([]);
            }
        })();
        return () => {
            // mounted = false;
        };
    }, []);

    const validateBeforeShow = (values: FormValues) => {
        if (!values.selectedZones.length) {
            setApiStatus({ message: "Please select at least one Zone.", msgType: "error" });
            return false;
        }
        if (!values.selectedBranches.length) {
            setApiStatus({ message: "Please select at least one Branch.", msgType: "error" });
            return false;
        }
        if (!values.reportType) {
            setApiStatus({ message: "Please select Report Type.", msgType: "error" });
            return false;
        }
        setApiStatus(null);
        return true;
    };

    const handleExport = () => {
        if (!tableRef.current) return;
        const table = tableRef.current;

        // Convert table to worksheet
        const wb = XLSX.utils.book_new();
        const ws = XLSX.utils.table_to_sheet(table);
        XLSX.utils.book_append_sheet(wb, ws, "MarketVehicleUtilization");

        // Export to xlsx file
        XLSX.writeFile(wb, "MarketVehicleUtilization.xlsx");
    };

    // call backend to fetch report data or export
    const handleApiCall = async (values: FormValues) => {
        if (!validateBeforeShow(values)) return;
        setLoading(true);
        setApiStatus({ message: "Loading...", msgType: "info" });

        try {
            const resp = await fetch(`${API_BASE_URL}Report/manifest-summary?fromDate=${values.fromDate}&toDate=${values.toDate}&reportType=${values.reportType}`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(values.selectedBranches),
            });

            if (!resp.ok) {
                const text = await resp.text();
                throw new Error(`Failed to fetch report: ${text}`);
            }

            const data = await resp.json();
            // expect backend to return an array of rows
            setColumns(Object.keys(data[0]));
            setRows(Array.isArray(data) ? data : []);
            setApiStatus({ message: "Data loaded successfully!", msgType: "success" });
        } catch (err: any) {
            setApiStatus({ message: `Error: ${err?.message || err}`, msgType: "error" });
            setRows([]);
        } finally {
            setLoading(false);
        }
    };

    return (
        <DashboardLayout>
            {apiStatus?.message && <Banner message={apiStatus.message} type={apiStatus.msgType} />}

            <Formik<FormValues>
                initialValues={initialValues}
                onSubmit={async (values, { setSubmitting }) => {
                    try {
                        await handleApiCall(values);
                    } finally {
                        setSubmitting(false);
                    }
                }}
            >
                {({ values, setFieldValue, isSubmitting, validateForm, setTouched }) => (
                    <Form className={styles.main_form}>
                        <div className="p-6">
                            <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                {/* Zone */}
                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <div className={styles.label}>
                                        <FieldLabel>
                                            Zone
                                        </FieldLabel>
                                    </div>
                                    <CustomMutliSelect
                                        name="selectedZones"
                                        value={values.selectedZones}
                                        label={values.selectedZones}
                                        options={zones.map((z) => ({ label: z.zone, value: z.zone }))}
                                        onChange={async (e: React.ChangeEvent<HTMLInputElement> | (Event & { target: { value: string[]; name: string } })) => {
                                            const next = Array.isArray(e.target.value) ? e.target.value : [];
                                            const dedup = Array.from(new Set(next.map((v) => v.trim())));
                                            setFieldValue("selectedZones", dedup);

                                            // Fetch branches for the selected zones
                                            try {
                                                setLoading(true);
                                                const b = await fetchBranchesApi(dedup);
                                                setBranches(Array.isArray(b) ? b : []);
                                                setApiStatus(null);
                                            } catch (err: any) {
                                                setApiStatus({ message: `Failed to load branches for selected zones: ${err?.message || err}`, msgType: "error" });
                                                setBranches([]);
                                            } finally {
                                                setLoading(false);
                                            }
                                        }}
                                    />
                                </Grid>

                                {/* Branch */}
                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <div className={styles.label}>
                                        <FieldLabel>
                                            Branch
                                        </FieldLabel>
                                    </div>
                                    <CustomeListBox
                                        name="selectedBranches"
                                        value={values.selectedBranches}
                                        options={branches.map((b) => ({ label: b.branchDisplay, value: b.branchCode }))}
                                        onChange={(vals: string[]) => setFieldValue("selectedBranches", vals)}
                                    />
                                </Grid>

                                {/* Report Type */}
                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <div className={styles.label}>
                                        <FieldLabel>Select Report Type</FieldLabel>
                                    </div>
                                    <CustomSelect name="reportType" value={values.reportType} options={reportTypes} includeAllOption={false} onChange={(val) => setFieldValue("reportType", val)} />
                                </Grid>

                                {/* From Date */}
                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <div className={styles.label}>
                                        <FieldLabel>From Date</FieldLabel>
                                    </div>
                                    <CustomDatePicker name="fromDate" />
                                </Grid>

                                {/* To Date */}
                                <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                    <div className={styles.label}>
                                        <FieldLabel>To Date</FieldLabel>
                                    </div>
                                    <CustomDatePicker name="toDate" />
                                </Grid>

                                {/* Buttons */}
                                <Grid size={12}>
                                    <div className={styles.btndiv}>
                                        <CustomButton size="large" type="button" icon={<SearchIcon />} isLoading={isSubmitting} disabled={isSubmitting} onClick={async () => {
                                            const errs = await validateForm();
                                            if (Object.keys(errs).length) {
                                                setTouched({ selectedZones: true as any, selectedBranches: true as any, reportType: true as any });
                                                return;
                                            }
                                            await handleApiCall(values);
                                        }}>
                                            Show
                                        </CustomButton>

                                        <CustomButton size="large" type="button" icon={<DownloadIcon />} isLoading={isSubmitting} onClick={handleExport} loadingText="Exporting…" disabled={isSubmitting} style={{ marginLeft: 16 }}>
                                            Export to Excel
                                        </CustomButton>

                                        <CustomButton size="large" type="button" variant="secondary" icon={<RestartAltIcon />} style={{ marginLeft: 16 }} onClick={() => {
                                            setFieldValue("selectedZones", []);
                                            setFieldValue("selectedBranches", []);
                                            setFieldValue("reportType", "");
                                            setFieldValue("fromDate", "");
                                            setFieldValue("toDate", "");
                                            setRows([]);
                                            setApiStatus(null);
                                        }}>
                                            Reset
                                        </CustomButton>
                                    </div>
                                </Grid>

                                {/* Data Table */}
                                <Grid size={12}>
                                    <div id="TBLMain" style={{ marginTop: 16 }}>
                                        {rows.length === 0 ? (
                                            <div style={{ padding: 12 }}>No results</div>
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
                                </Grid>
                            </Grid>
                        </div>
                        {loading && <Loader />}
                    </Form>
                )}
            </Formik>
        </DashboardLayout>
    );
}