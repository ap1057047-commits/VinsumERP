"use client";

import { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { DateInput } from "@/components/common/DateInput";
import { SelectInput } from "@/components/common/SelectInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { ccpBillReportAPI } from "@/lib/api";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { enqueueSnackbar } from "notistack";

export default function CcpBillReportPage() {
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [branch, setBranch] = useState("");
  const [billingCustomer, setBillingCustomer] = useState("");
  const [branches, setBranches] = useState<{ label: string; value: string }[]>(
    [],
  );
  const [customers, setCustomers] = useState<
    { label: string; value: string }[]
  >([]);
  const [loading, setLoading] = useState(false);
  const [errors, setErrors] = useState<{ fromDate?: string; toDate?: string }>(
    {},
  );
  const [rows, setRows] = useState<any[]>([]);
  const [showTable, setShowTable] = useState(false);

  useEffect(() => {
    (async () => {
      try {
        const b = await ccpBillReportAPI.getBranches();
        setBranches(b.data || []);
      } catch (err) {
        console.error(err);
      }
    })();
  }, []);

  useEffect(() => {
    // load billing customers when branch changes
    (async () => {
      try {
        const res = await ccpBillReportAPI.getBillingCustomers(
          branch.split(" > ")[0],
        );
        setCustomers(res.data || []);
      } catch (err) {
        console.error(err);
        setCustomers([]);
      }
    })();
  }, [branch]);

  const validate = () => {
    const newErrors: { fromDate?: string; toDate?: string } = {};
    if (!fromDate) newErrors.fromDate = "From Date is required";
    if (!toDate) newErrors.toDate = "To Date is required";
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSearch = async () => {
    if (!validate()) return;

    setShowTable(true);
    setLoading(true);
    setRows([]);
    try {
      const branchesArray =
        branch === "" ? branches.map((b) => b.value) : [branch];
      const billingCustomersArray =
        billingCustomer === ""
          ? customers.map((c) => c.value)
          : [billingCustomer];
      const res = await ccpBillReportAPI.getReport({
        fromDate,
        toDate,
        branches: branchesArray,
        billingCustomers: billingCustomersArray,
      });
      const raw = Array.isArray(res.data) ? res.data : res.data?.rows || [];
      const sorted = raw.slice().sort((a: any, b: any) => {
        const aDate = a.DWB_DATE
          ? new Date(a.DWB_DATE)
          : a["LR Date"]
            ? new Date(a["LR Date"])
            : null;
        const bDate = b.DWB_DATE
          ? new Date(b.DWB_DATE)
          : b["LR Date"]
            ? new Date(b["LR Date"])
            : null;
        return (aDate?.getTime() || 0) - (bDate?.getTime() || 0);
      });
      setRows(sorted);
      if (sorted.length === 0) {
        enqueueSnackbar("No data found for the selected criteria", {
          variant: "info",
        });
      }
    } catch (err: any) {
      console.error("CCP Bill Report - search error:", err);
      const errorMessage =
        err?.response?.data?.message ||
        err?.message ||
        "Failed to load report. Please check inputs and try again.";
      enqueueSnackbar(errorMessage, { variant: "error" });
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async () => {
    if (!validate()) return;

    setLoading(true);
    try {
      const branchesArray =
        branch === "" ? branches.map((b) => b.value) : [branch];
      const billingCustomersArray =
        billingCustomer === ""
          ? customers.map((c) => c.value)
          : [billingCustomer];
      const res = await ccpBillReportAPI.getReport({
        fromDate,
        toDate,
        branches: branchesArray,
        billingCustomers: billingCustomersArray,
        exportToExcel: true,
      });
      const blob = new Blob([res.data], { type: "text/csv" });
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "TMLBillReport.csv";
      document.body.appendChild(a);
      a.click();
      a.remove();
      enqueueSnackbar("Report exported successfully", { variant: "success" });
    } catch (err: any) {
      console.error("CCP Bill Report - export error:", err);
      const errorMessage =
        err?.response?.data?.message ||
        err?.message ||
        "Export failed. Please try again or contact support.";
      enqueueSnackbar(errorMessage, { variant: "error" });
    } finally {
      setLoading(false);
    }
  };

  const columns =
    rows.length > 0
      ? Object.keys(rows[0])
          .filter((k) => k !== "DWB_DATE")
          .map((k) => ({ key: k as any, header: k.replace(/_/g, " ") }))
      : [];

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="CCP Bill Report" />

        <div className={`grid-cols-14 ${CARD_STYLE}`}>
          <div className="col-span-3">
            <DateInput
              label="From Date"
              value={fromDate}
              onChange={(v) => {
                setFromDate(v);
                setErrors((prev) => ({ ...prev, fromDate: undefined }));
              }}
              error={errors.fromDate}
              disabled={loading}
              required
            />
          </div>
          <div className="col-span-3">
            <DateInput
              label="To Date"
              value={toDate}
              onChange={(v) => {
                setToDate(v);
                setErrors((prev) => ({ ...prev, toDate: undefined }));
              }}
              error={errors.toDate}
              disabled={loading}
              required
            />
          </div>

          <div className="col-span-2">
            <SelectInput
              label="Bill Branch"
              value={branch}
              options={[
                { label: "[ALL]", value: "" },
                ...branches.map((b: any) => ({
                  label: b.label,
                  value: b.value,
                })),
              ]}
              onChange={(v) => setBranch(v)}
              disabled={loading}
            />
          </div>

          <div className="col-span-2">
            <SelectInput
              label="Bill Customer"
              value={billingCustomer}
              options={[
                { label: "[ALL]", value: "" },
                ...customers.map((c: any) => ({
                  label: c.label,
                  value: c.value,
                })),
              ]}
              onChange={(v) => setBillingCustomer(v)}
              disabled={loading || customers.length === 0}
            />
          </div>

          {/* Buttons row */}
          <div className="col-span-3 flex items-center justify-end gap-2 mt-2">
            <ActionButton
              label="Excel"
              onClick={handleExport}
              loading={loading}
              color={`${BUTTON_COLOR.EXCEL} ${BUTTON_HOVER_COLOR.EXCEL}`}
            />
            <ActionButton
              label="Show"
              onClick={handleSearch}
              loading={loading}
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
            />
            <ActionButton
              label="Reload"
              onClick={() => {
                window.location.href = window.location.href;
              }}
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
            />
          </div>
        </div>

        <div className="mt-4">
          {showTable && (
            <GenericTable
              columns={columns}
              data={rows}
              enablePagination={true}
              enableGlobalSearch={true}
              enableExport={true}
              exportConfig={{ csv: true, excel: true, pdf: true }}
              loading={loading}
              loadingComponent={<Loader />}
              noDataMessage="No data available"
            />
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}
