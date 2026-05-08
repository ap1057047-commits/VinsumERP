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

type FundRow = {
  fromBranch: string;
  docNo: string;
  docDate: string;
  narration: string;
  transferAmount: number;
  alreadyAck: number;
  receiptAmount: number;
  receiptDate: string;
  paymentMode: string;
};

const validationSchema = Yup.object({
  finYear: Yup.string().required("Select Financial Year"),
});

const InterBranchFundAckPage = () => {
  const [branch] = useState("DEL"); // session-based
  const [finYears, setFinYears] = useState<Option[]>([]);
  const [fromBranches, setFromBranches] = useState<Option[]>([]);
  const [rows, setRows] = useState<FundRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  /* Page_Load */
  useEffect(() => {
    init();
  }, []);

  const init = async () => {
    setLoading(true);

    /**
     * GET /api/finance/inter-branch/init
     */
    await new Promise((r) => setTimeout(r, 600));

    setFinYears([
      {
        value: "2324|01-Apr-2023|31-Mar-2024",
        label: "2023-24",
      },
      {
        value: "2223|01-Apr-2022|31-Mar-2023",
        label: "2022-23",
      },
    ]);

    setFromBranches([
      { value: "", label: "[Select]" },
      { value: "MUM", label: "MUM" },
      { value: "BLR", label: "BLR" },
    ]);

    loadGrid("");
    setLoading(false);
  };

  const loadGrid = async (fromBranch: string) => {
    setLoading(true);

    /**
     * GET /api/finance/inter-branch/pending?fromBranch=
     */
    await new Promise((r) => setTimeout(r, 700));

    // ---- MOCK GRID ----
    setRows([
      {
        fromBranch: "MUM",
        docNo: "FNDTFR1001",
        docDate: "10-Jan-2025",
        narration: "Fund Transfer",
        transferAmount: 50000,
        alreadyAck: 20000,
        receiptAmount: 30000,
        receiptDate: "",
        paymentMode: "",
      },
    ]);

    setLoading(false);
  };

  const handleSubmit = async (values: any) => {
    setMessage("");
    setLoading(true);

    const [_, fyStart, fyEnd] = values.finYear.split("|");

    for (const r of rows) {
      if (!r.paymentMode) {
        setMessage("Validation : Please Select a Receipt Mode !");
        setLoading(false);
        return;
      }

      if (!r.receiptDate) {
        setMessage("Validation : Please Enter a Valid Receipt date !");
        setLoading(false);
        return;
      }

      if (
        new Date(r.receiptDate) < new Date(fyStart) ||
        new Date(r.receiptDate) > new Date(fyEnd)
      ) {
        setMessage(
          `Date Should be between ${fyStart} and ${fyEnd} !!`
        );
        setLoading(false);
        return;
      }

      if (r.receiptAmount > r.transferAmount - r.alreadyAck) {
        setMessage(
          "Validation : Receipt Amt Cannot be More Then Transfer Amount !"
        );
        setLoading(false);
        return;
      }
    }

    /**
     * POST /api/finance/inter-branch/acknowledge
     * body: { finYear, branch, rows }
     */
    await new Promise((r) => setTimeout(r, 1200));

    alert("Fund Received successfully !!!");
    window.location.reload();
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>
          Inter-Branch Fund Acknowledge
        </h2>

        {message && (
          <div className={styles.message}>{message}</div>
        )}

        <Formik
          initialValues={{
            finYear: "",
            fromBranch: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => (
            <Form>
              {/* Filters */}
              <div className={styles.filterBox}>
                <div>
                  <FieldLabel>Branch</FieldLabel>
                  <CustomInput name="branch" value={branch} disabled />
                </div>

                <div>
                  <FieldLabel>Financial Year</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.finYear}
                    onChange={(e) =>
                      setFieldValue("finYear", e.target.value)
                    }
                  >
                    <option value="">[Select]</option>
                    {finYears.map((f) => (
                      <option key={f.value} value={f.value}>
                        {f.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Fund Transfer From</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={values.fromBranch}
                    onChange={(e) => {
                      setFieldValue("fromBranch", e.target.value);
                      loadGrid(e.target.value);
                    }}
                  >
                    {fromBranches.map((b) => (
                      <option key={b.value} value={b.value}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* Grid */}
              <div className={styles.tableWrapper}>
                <table className={styles.table}>
                  <thead>
                    <tr>
                      <th>From Branch</th>
                      <th>Doc No</th>
                      <th>Doc Date</th>
                      <th>Narration</th>
                      <th>Transfer Amt</th>
                      <th>Already Ack</th>
                      <th>Receipt Amt</th>
                      <th>Receipt Date</th>
                      <th>Payment Mode</th>
                    </tr>
                  </thead>
                  <tbody>
                    {rows.map((r, i) => (
                      <tr key={i}>
                        <td>{r.fromBranch}</td>
                        <td>{r.docNo}</td>
                        <td>{r.docDate}</td>
                        <td>{r.narration}</td>
                        <td>{r.transferAmount}</td>
                        <td>{r.alreadyAck}</td>
                        <td>
                          <CustomInput
                            name="receiptAmount"
                            value={r.receiptAmount.toString()}
                            disabled
                          />
                        </td>
                        <td>
                          <CustomInput
                            name="receiptDate"
                            type="date"
                            value={r.receiptDate}
                            onChange={(e: any) => {
                              const copy = [...rows];
                              copy[i].receiptDate =
                                e.target.value;
                              setRows(copy);
                            }}
                          />
                        </td>
                        <td>
                          <select
                            value={r.paymentMode}
                            onChange={(e) => {
                              const copy = [...rows];
                              copy[i].paymentMode =
                                e.target.value;
                              setRows(copy);
                            }}
                            className={styles.dropdown}
                          >
                            <option value="">[Select]</option>
                            <option value="CASH-1001-NA">
                              CASH
                            </option>
                            <option value="BANK-2001-123456">
                              BANK
                            </option>
                          </select>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Submit
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default InterBranchFundAckPage;
