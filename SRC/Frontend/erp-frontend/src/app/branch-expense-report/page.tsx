"use client";

import React, { useState } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { branchExpenseAPI } from "@/lib/api";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { NoData } from "@/components/common/NoData";
import { branchExpenseColumns } from "@/columns/branchExpenseColumns";
import { SelectInput } from "@/components/common/SelectInput";

export default function BranchExpenseReportPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [reportType, setReportType] = useState("Pending");
  const [errorFromDate, setErrorFromDate] = useState<string | null>(null);
  const [errorToDate, setErrorToDate] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [showTable, setShowTable] = useState(false);

  const validate = () => {
    let ok = true;
    setErrorFromDate(null);
    setErrorToDate(null);
    if (!fromDate) {
      setErrorFromDate("From Date is required");
      ok = false;
    }
    if (!toDate) {
      setErrorToDate("To Date is required");
      ok = false;
    }
    return ok;
  };

  const onShow = async () => {
    if (!validate()) return;
    setLoading(true);
    setShowTable(true);
    try {
      const res = await branchExpenseAPI.getReport(
        reportType,
        fromDate,
        toDate,
      );
      setRows(res?.data || []);
    } catch (ex: any) {
      enqueueSnackbar(ex?.response?.data?.error || ex?.message || String(ex), {
        variant: "error",
      });
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const onDownloadAttachment = async (srNo: string) => {
    try {
      const res = await branchExpenseAPI.download(srNo);
      const blob = new Blob([res.data]);
      const url = URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = `attachment-${srNo}`;
      a.click();
      URL.revokeObjectURL(url);
    } catch (ex: any) {
      enqueueSnackbar(ex?.response?.data?.error || ex?.message || String(ex), {
        variant: "error",
      });
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Branch Expense Report" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-2">
            <SelectInput
              label="Filter Type"
              value={reportType}
              onChange={setReportType}
              options={[
                { label: "By Approval Date", value: "Approved" },
                { label: "Pending", value: "Pending" },
                { label: "Rejected", value: "Rejected" },
              ]}
              disabled={loading}
            />
          </div>

          <div className="col-span-2">
            <DateInput
              label="From Date"
              value={fromDate}
              onChange={(v) => {
                setFromDate(v);
                if (errorFromDate) setErrorFromDate(null);
              }}
              required
              error={errorFromDate}
              disabled={loading}
            />
          </div>
          <div className="col-span-2">
            <DateInput
              label="To Date"
              value={toDate}
              onChange={(v) => {
                setToDate(v);
                if (errorToDate) setErrorToDate(null);
              }}
              required
              error={errorToDate}
              disabled={loading}
            />
          </div>

          <div className="col-span-4 flex items-center gap-2">
            <ActionButton
              label="Show"
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
              onClick={onShow}
              loading={loading}
            />
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={() => window.location.reload()}
              disabled={loading}
            />
          </div>
        </div>

        {showTable && (
          <div>
            {loading ? (
              <Loader />
            ) : rows.length === 0 ? (
              <NoData />
            ) : (
              <GenericTable
                columns={branchExpenseColumns(onDownloadAttachment)}
                data={rows}
                enablePagination
                defaultPageSize={50}
                enableExport={true}
                exportConfig={{
                  csv: true,
                  excel: true,
                }}
                exportFileName="Branch Expense Report"
              />
            )}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
