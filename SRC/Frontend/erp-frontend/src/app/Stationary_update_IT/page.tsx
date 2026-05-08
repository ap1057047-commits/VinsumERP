"use client";

import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import api from "@/lib/api";
import styles from "./style.module.css";
import { useAppSelector } from "@/store/hooks";

type BranchOption = {
  code: string;
  label: string;
  prefix: string;
};

type StationaryHeader = {
  bookletNo: string;
  status: string;
  issueBranch: string;
  seriesFrom: string;
  seriesTo: string;
  totalQty: number;
  usedQty: number;
  balanceQty: number;
  currentBranch: string;
  updateFromSeries: string;
  updateToSeries: string;
  stationaryType: string;
};

const StationaryUpdateIT = () => {
  const { userDetail, selectedBranchCode } = useAppSelector((s) => s.auth);
  const [searchNumber, setSearchNumber] = useState("");
  const [branches, setBranches] = useState<BranchOption[]>([]);
  const [header, setHeader] = useState<StationaryHeader | null>(null);
  const [rows, setRows] = useState<any[]>([]);
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const fetchBranches = async () => {
      try {
        const res = await api.get("/stationary/branches");
        const data = res.data || [];
        setBranches(
          data.map((b: any) => ({
            code: b.branchCode,
            label: `${b.branchCode} - ${b.branchName}`,
            prefix: b.prefix
          }))
        );
      } catch (err) {
        console.error("Failed to load branches", err);
      }
    };

    fetchBranches();
  }, []);

  const handleSearch = async () => {
    setMessage("");
    setHeader(null);
    setRows([]);

    if (!searchNumber.trim()) {
      setMessage("Please enter docket / booklet number!");
      return;
    }

    setLoading(true);
    try {
      const resHeader = await api.get(
        `/stationary/search?docketNo=${encodeURIComponent(searchNumber)}`
      );

      if (!resHeader.data) {
        setMessage("Validation: Invalid Docket !");
        return;
      }

      const h = resHeader.data;

      const mappedHeader: StationaryHeader = {
        bookletNo: h.bookletNo ?? "",
        status: h.STATUS ?? "",
        issueBranch: h.From_Location ?? "",
        seriesFrom: h.From_Series ?? "",
        seriesTo: h.To_Series ?? "",
        totalQty: Number(h.Quantity ?? 0),
        usedQty: Number(h.Used ?? 0),
        balanceQty: Number(h.Quantity ?? 0) - Number(h.Used ?? 0),
        currentBranch: h.To_Location ?? "",
        updateFromSeries: h.From_Series ?? "",
        updateToSeries: h.To_Series ?? "",
        stationaryType: h.StationaryType ?? ""
      };

      setHeader(mappedHeader);

      const resRows = await api.get(
        `/stationary/docket-list?bookletNo=${mappedHeader.bookletNo}`
      );

      setRows(resRows.data || []);

    } catch (err: any) {
      console.error("Search failed", err);
      setMessage(
        err?.response?.data?.message ||
        "Failed to fetch stationery details!"
      );
    } finally {
      setLoading(false);
    }
  };

  const handleHeaderChange = (field: keyof StationaryHeader, value: string) => {
    if (!header) return;
    setHeader({ ...header, [field]: value });
  };

  const validateBeforeUpdate = (): string | null => {
    if (!header)
      return "Nothing to update! Please search first.";

    if (userDetail?.branchCode !== "GGCO" &&
        userDetail?.branchCode !== "SCRP")
      return "Validation : Your Branch Is Not Eligable For Sationary Update !";

    if (header.usedQty !== 0)
      return "Validation : Stationary in this Statement is already Used. ! You can not Modify it !";

    if (header.totalQty !== 50)
      return "Validation : Quantity should be 50 !";

    if (!header.currentBranch)
      return "Validation : Select Issue Branch !";

    if (!header.updateFromSeries || !header.updateToSeries)
      return "Validation : Please enter From Series and To Series!";

    if (header.updateFromSeries.length !== 8 ||
        header.updateToSeries.length !== 8)
      return "Validation : Series must be exactly 8 digits";

    const prefix =
      branches.find(
        b => b.code === header.currentBranch
      )?.code.substring(0, 2);

    if (!prefix ||
        prefix !== header.updateFromSeries.substring(0, 2) ||
        prefix !== header.updateToSeries.substring(0, 2))
      return `Validation : Please Check Docket Series ! Or Fill Correct Branch Docket Series Start with ${prefix} !`;

    const fromTail =
      header.updateFromSeries.substring(6,2);

    const toTail =
      header.updateToSeries.substring(6,2);

    const validRange =
      (fromTail === "01" && toTail === "50") ||
      (fromTail === "51" && toTail === "00");

    if (!validRange)
      return "Validation : Invalid Docket Series (ex: 01 to 50 / 51 to 100)  !";

    return null;
  };

  const handleUpdate = async () => {
    setMessage("");

    const validationError = validateBeforeUpdate();
    if (validationError) {
      setMessage(validationError);
      return;
    }

    if (!header) {
      setMessage("Nothing to update!");
      return;
    }

    setLoading(true);
    try {
      const payload = {
        bookletNo: header.bookletNo,
        issueBranch: header.currentBranch,
        fromSeries: header.updateFromSeries,
        toSeries: header.updateToSeries,
        userCode: userDetail?.userCode,
        userBranch: userDetail?.branchCode,
        branchPrefix: 
          branches.find(b => b.code === header.currentBranch)?.code,
        stationaryType: header.stationaryType
      };

      await api.post("/stationary/update", payload);

      setMessage("Stationery updated successfully!");

      if (header) {
        setHeader({
          ...header,
          usedQty: header.totalQty
        });
      }

      setTimeout(() => {
        window.location.reload();
      }, 1500);
    } catch (err: any) {
      console.error("Update error", err);
      setMessage(
        err?.response?.data?.message ||
          "Failed to update stationery information!"
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Stationary Update (IT)</h2>

        <div className={styles.formRow}>
          <div className={styles.formField}>
            <FieldLabel>Docket / Booklet No</FieldLabel>
            <input
              className={styles.textInput}
              value={searchNumber}
              onChange={(e) => setSearchNumber(e.target.value)}
              placeholder="Enter docket / booklet number"
            />
          </div>
          <div className={styles.buttonRowInline}>
            <CustomButton type="button" onClick={handleSearch}>
              Search
            </CustomButton>
          </div>
        </div>

        {/* ---------- HEADER DETAILS (like ASPX labels & controls) ---------- */}
        {header && (
          <div className={styles.headerCard}>
            <div className={styles.headerGrid}>
              <div className={styles.headerField}>
                <FieldLabel>Booklet No</FieldLabel>
                <div className={styles.readonlyBox}>{header.bookletNo}</div>
              </div>
              <div className={styles.headerField}>
                <FieldLabel>Status</FieldLabel>
                <div className={styles.readonlyBox}>{header.status}</div>
              </div>
              <div className={styles.headerField}>
                <FieldLabel>Issue Branch</FieldLabel>
                <div className={styles.readonlyBox}>{header.issueBranch}</div>
              </div>
              <div className={styles.headerField}>
                <FieldLabel>Series From</FieldLabel>
                <div className={styles.readonlyBox}>{header.seriesFrom}</div>
              </div>
              <div className={styles.headerField}>
                <FieldLabel>Series To</FieldLabel>
                <div className={styles.readonlyBox}>{header.seriesTo}</div>
              </div>
              <div className={styles.headerField}>
                <FieldLabel>Total Qty</FieldLabel>
                <div className={styles.readonlyBox}>{header.totalQty}</div>
              </div>
              <div className={styles.headerField}>
                <FieldLabel>Used Qty</FieldLabel>
                <div className={styles.readonlyBox}>{header.usedQty}</div>
              </div>
              <div className={styles.headerField}>
                <FieldLabel>Balance Qty</FieldLabel>
                <div className={styles.readonlyBox}>{header.balanceQty}</div>
              </div>
            </div>

            <div className={styles.updateSection}>
              <div className={styles.formRow}>
                <div className={styles.formField}>
                  <FieldLabel>Branch</FieldLabel>
                  <select
                    className={styles.dropdown}
                    value={header.currentBranch}
                    onChange={(e) =>
                      handleHeaderChange("currentBranch", e.target.value)
                    }
                    disabled={header.usedQty > 0}
                  >
                    <option value="">[Select]</option>
                    {branches.map((b) => (
                      <option key={b.code} value={b.code}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div className={styles.formField}>
                  <FieldLabel>From Series</FieldLabel>
                  <input
                    className={styles.textInput}
                    value={header.updateFromSeries}
                    onChange={(e) =>
                      handleHeaderChange("updateFromSeries", e.target.value.replace(/\D/g, ""))
                    }
                    disabled={header.usedQty > 0}
                    placeholder="Enter from series"
                  />
                </div>

                <div className={styles.formField}>
                  <FieldLabel>To Series</FieldLabel>
                  <input
                    className={styles.textInput}
                    value={header.updateToSeries}
                    onChange={(e) =>
                      handleHeaderChange("updateToSeries", e.target.value.replace(/\D/g, ""))
                    }
                    disabled={header.usedQty > 0}
                    placeholder="Enter to series"
                  />
                </div>
              </div>
            </div>
          </div>
        )}

        {rows.length > 0 && (
          <div className={styles.tableContainer}>
            <div className={styles.sectionHeader}>Docket Details</div>
            <table className={styles.table}>
              <thead>
                <tr>
                  {Object.keys(rows[0]).map((col) => (
                    <th key={col}>{col.replace(/_/g, " ")}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {rows.map((row, idx) => (
                  <tr key={idx}>
                    {Object.keys(rows[0]).map((col) => (
                      <td key={col}>{row[col]}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {header && (
          <div className={styles.buttonRow}>
            <CustomButton disabled={loading || !header?.currentBranch || !header?.updateFromSeries || !header?.updateToSeries} type="button" onClick={handleUpdate}>
              Update
            </CustomButton>
          </div>
        )}

        {loading && <Loader />}
        {message && <div className={styles.message}>{message}</div>}
      </div>
    </DashboardLayout>
  );
};

export default StationaryUpdateIT;
