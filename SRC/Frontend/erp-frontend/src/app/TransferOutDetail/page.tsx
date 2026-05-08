"use client";

import { API_BASE_URL } from "@/config/api";
import { Formik, Form, Field } from "formik";
import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import Banner from "@/components/Uiparts/Banner";
import Loader from "@/components/Uiparts/Loader";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Grid from "@mui/material/Grid";
import Paper from "@mui/material/Paper";
import DownloadIcon from "@mui/icons-material/Download";
import RestartAltIcon from "@mui/icons-material/RestartAlt";
import SearchIcon from "@mui/icons-material/Search";
import styles from "@/components/Layout/style.module.css";
import "./style.css";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";

interface PackagingRow {
    PARTNAME: string;
    FLOWID: string;
    QUANTITY: number;
}

interface FormValues {
    fromCustomer: string;
    toCustomer: string;
    invoiceNo: string;
    invoiceDate: string;
    lrNo: string;
    transporterName: string;
    refNo: string;
    transferOutOn: string;
    part: string;
    kitQty: number;
}

const toNumber = (v: any) => {
    if (v === null || v === undefined) return 0;
    const s = String(v).replace(/,/g, "").trim();
    const n = Number(s);
    return Number.isFinite(n) ? n : 0;
};

export default function TransferOutDetail() {
    const [fromCustomers, setFromCustomers] = useState<{ text: string; value: string }[]>([]);
    const [toCustomers, setToCustomers] = useState<{ text: string; value: string }[]>([]);
    const [flows, setFlows] = useState<{ text: string; value: string }[]>([]);
    const [rows, setRows] = useState<PackagingRow[]>([]);
    const [msg, setMsg] = useState<{ message: string; type: "info" | "success" | "error" } | null>(null);
    const [loading, setLoading] = useState(false);

    // Fetch "from customers" on mount
    useEffect(() => {
        console.log("Fetching from-customers...");
        setLoading(true);
        fetch(`${API_BASE_URL}Transfer/from-customers`)
            .then((res) => res.json())
            .then((data) => setFromCustomers(data))
            .finally(() => setLoading(false));
    }, []);

    // Fetch "to customers" when fromCustomer changes
    const fetchToCustomers = (fromCustomer: string) => {
        setLoading(true);
        fetch(`${API_BASE_URL}Transfer/to-customers/${fromCustomer}`)
            .then((res) => res.json())
            .then((data) => setToCustomers(data))
            .finally(() => setLoading(false));
    };

    // Fetch flows when toCustomer changes
    const fetchFlows = (fromCustomer: string, toCustomer: string) => {
        setLoading(true);
        fetch(`${API_BASE_URL}Transfer/flows/${fromCustomer}/${toCustomer}`)
            .then((res) => res.json())
            .then((data) => setFlows(data))
            .finally(() => setLoading(false));
    };

    const initialValues: FormValues = {
        fromCustomer: "",
        toCustomer: "",
        invoiceNo: "",
        invoiceDate: "",
        lrNo: "",
        transporterName: "",
        refNo: "",
        transferOutOn: "",
        part: "",
        kitQty: 0,
    };

    // Add part to grid
    const handleAddPart = (values: FormValues, setFieldValue: any) => {
        if (!values.part || values.kitQty <= 0) {
            setMsg({ message: "Please select a part and enter valid quantity.", type: "error" });
            return;
        }
        if (rows.some((row) => row.FLOWID === values.part)) {
            setMsg({ message: "Part already added!", type: "error" });
            return;
        }
        const flowObj = flows.find((f) => f.value === values.part);
        setRows([
            ...rows,
            {
                PARTNAME: flowObj?.text || "",
                FLOWID: values.part,
                QUANTITY: values.kitQty,
            },
        ]);
        setFieldValue("kitQty", 0);
        setFieldValue("part", "");
        setMsg(null);
    };

    // Save/Submit handler
    const handleSubmit = async (values: FormValues) => {
        if (!values.fromCustomer) {
            setMsg({ message: "Please select From Customer!", type: "error" });
            return;
        }
        if (!values.toCustomer) {
            setMsg({ message: "Please select To Customer!", type: "error" });
            return;
        }
        if (!values.invoiceNo) {
            setMsg({ message: "Please enter Invoice No!", type: "error" });
            return;
        }
        if (!values.lrNo) {
            setMsg({ message: "Please enter LR No!", type: "error" });
            return;
        }
        if (!values.transporterName) {
            setMsg({ message: "Please enter Transporter Name!", type: "error" });
            return;
        }
        if (!values.refNo) {
            setMsg({ message: "Please enter Ref P/O No!", type: "error" });
            return;
        }
        if (rows.length === 0) {
            setMsg({ message: "Please enter at least one Part Detail!", type: "error" });
            return;
        }

        setLoading(true);

        // Build payload to match API schema shown in swagger:
        // {
        //   fromCustomerCode: 0,
        //   toCustomerCode: 0,
        //   invoiceNo: "string",
        //   onDate: "2025-10-14T17:24:51.318Z",
        //   LrNo: "string",
        //   transporterName: "string",
        //   refPONo: "string",
        //   transferOutDate: "2025-10-14T17:24:51.318Z",
        //   details: [ { partName: "string", flowId: "string", quantity: 0 } ]
        // }

        const payload = {
            fromCustomerCode: Number(values.fromCustomer),
            toCustomerCode: Number(values.toCustomer),
            invoiceNo: values.invoiceNo,
            onDate: values.invoiceDate ? new Date(values.invoiceDate).toISOString() : null,
            LrNo: values.lrNo,
            transporterName: values.transporterName,
            refPONo: values.refNo,
            transferOutDate: values.transferOutOn ? new Date(values.transferOutOn).toISOString() : null,
            details: rows.map((r) => ({ partName: r.PARTNAME, flowId: r.FLOWID, quantity: r.QUANTITY })),
        };

        try {
            const resp = await fetch(`${API_BASE_URL}Transfer/transferout`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload),
            });

            setLoading(false);

            if (resp.ok) {
                setMsg({ message: "Submit Successfully!", type: "success" });
                setRows([]);
            } else {
                const text = await resp.text();
                setMsg({ message: `Error submitting data: ${text}`, type: "error" });
            }
        } catch (err: any) {
            setLoading(false);
            setMsg({ message: `Error submitting data: ${err?.message || err}`, type: "error" });
        }
    };

    // Reload page
    const handleReload = () => {
        window.location.reload();
    };

    return (
        <DashboardLayout>
            <div className="container" style={{ width: "100%" }}>
                <table className="tbl xGrid" style={{ width: "100%" }}>
                    <tbody>
                        <tr className="tblheader">
                            <td style={{ textAlign: "center", fontWeight: "bold", fontSize: 20 }}>
                                Transfer Out Detail
                            </td>
                        </tr>
                    </tbody>
                </table>
                <Formik initialValues={initialValues} onSubmit={handleSubmit}>
                    {({ values, setFieldValue }) => (
                        <Form className={styles.main_form}>
                            <div className="p-6">
                                <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.label}>
                                            <FieldLabel>From Customer</FieldLabel>
                                        </div>
                                        <CustomSelect
                                            name="fromCustomer"
                                            options={fromCustomers.map((f) => ({
                                                label: f.text,
                                                value: f.value,
                                            }))}
                                            onChange={(val: string) => {
                                                setFieldValue("fromCustomer", val);
                                                setFieldValue("toCustomer", "");
                                                setToCustomers([]);
                                                setFlows([]);
                                                fetchToCustomers(val);
                                            }}
                                            value={values.fromCustomer}
                                        />
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.label}>
                                            <FieldLabel>To Customer</FieldLabel>
                                        </div>
                                        <CustomSelect
                                            name="toCustomer"
                                            disabled={!values.fromCustomer}
                                            options={toCustomers.map((f) => ({
                                                label: f.text,
                                                value: f.value,
                                            }))}
                                            onChange={(val: string) => {
                                                setFieldValue("toCustomer", val);
                                                setFieldValue("part", "");
                                                setFlows([]);
                                                fetchFlows(values.fromCustomer, val);
                                            }}
                                            value={values.toCustomer}
                                        />
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.label}>
                                            <FieldLabel>Invoice No</FieldLabel>
                                        </div>
                                        <CustomInput name="invoiceNo" />
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.label}>
                                            <FieldLabel>Invoice Date</FieldLabel>
                                        </div>
                                        <CustomDatePicker name="invoiceDate" />
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.label}>
                                            <FieldLabel>LR No</FieldLabel>
                                        </div>
                                        <CustomInput name="lrNo" />
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.label}>
                                            <FieldLabel>Transporter Name</FieldLabel>
                                        </div>
                                        <CustomInput name="transporterName" />
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.label}>
                                            <FieldLabel>Ref P/O No</FieldLabel>
                                        </div>
                                        <CustomInput name="refNo" />
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.label}>
                                            <FieldLabel>Transfer Out On</FieldLabel>
                                        </div>
                                        <CustomDatePicker name="transferOutOn" />
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.label}>
                                            <FieldLabel>Part</FieldLabel>
                                        </div>
                                        <CustomSelect
                                            name="part"
                                            disabled={!values.toCustomer}
                                            options={flows.map((f) => ({
                                                label: f.text,
                                                value: f.value,
                                            }))}
                                            onChange={(val: string) => setFieldValue("part", val)}
                                            value={values.part}
                                        />
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.label}>
                                            <FieldLabel>Kit Quantity</FieldLabel>
                                        </div>
                                        <CustomInput name="kitQty" type="number" />
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <CustomButton
                                            size="medium"
                                            type="button"
                                            icon={<DownloadIcon />}
                                            className="btn btn-danger"
                                            onClick={() => handleAddPart(values, setFieldValue)}
                                        >
                                            Add
                                        </CustomButton>
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        <div className={styles.btndiv}>
                                            <CustomButton
                                                size="large"
                                                type="submit"
                                                icon={<SearchIcon />}
                                                className={styles.container_btn_file}
                                                style={{ marginLeft: 16 }}
                                            >
                                                Submit
                                            </CustomButton>
                                            <CustomButton
                                                size="large"
                                                type="button"
                                                icon={<RestartAltIcon />}
                                                className={styles.container_btn_file}
                                                onClick={handleReload}
                                                style={{ marginLeft: 16 }}
                                            >
                                                Reload
                                            </CustomButton>
                                        </div>
                                    </Grid>

                                    <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                                        {msg && <Banner message={msg.message} type={msg.type} />}
                                    </Grid>
                                </Grid>
                            </div>
                        </Form>
                    )}
                </Formik>
            </div>
            <div className="p-6">
                <Paper elevation={2} sx={{ marginTop: 4, borderRadius: 3 }}>
                    <div style={{ width: "100%", overflowX: "auto", padding: "16px" }}>
                        <table className="table table-hover">
                            <thead>
                                <tr>
                                    <th>Sr No</th>
                                    <th>Part Name</th>
                                    <th>Quantity</th>
                                </tr>
                            </thead>
                            <tbody>
                                {rows.map((row, idx) => (
                                    <tr key={row.FLOWID}>
                                        <td>{idx + 1}</td>
                                        <td>{row.PARTNAME}</td>
                                        <td>{row.QUANTITY}</td>
                                    </tr>
                                ))}
                            </tbody>
                            {rows.length > 0 && (
                                <tfoot>
                                    <tr>
                                        <td></td>
                                        <td style={{ textAlign: "right", fontWeight: "bold" }}>Total Quantity</td>
                                        <td style={{ fontWeight: "bold" }}>
                                            {Math.round(rows.reduce((s, r) => s + toNumber(r.QUANTITY), 0))}
                                        </td>
                                    </tr>
                                </tfoot>
                            )}
                        </table>
                    </div>
                </Paper>
                {loading && <Loader />}
            </div>
        </DashboardLayout>
    );
}