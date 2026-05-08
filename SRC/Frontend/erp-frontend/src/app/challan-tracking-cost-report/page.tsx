"use client";

import React, { useState } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import { challanTrackingAPI } from "@/lib/api";
import { challanTrackingColumns } from "@/columns/challanTrackingColumns";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function ChallanTrackingCostReportPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [errorFromDate, setErrorFromDate] = useState<string | null>(null);
  const [errorToDate, setErrorToDate] = useState<string | null>(null);
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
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
      const res = await challanTrackingAPI.getReport(fromDate, toDate);
      const data = res?.data || [];
      setRows(data);
      if (data.length === 0)
        enqueueSnackbar("No data found", { variant: "info" });
    } catch (ex: any) {
      enqueueSnackbar(ex?.response?.data?.error || ex?.message || String(ex), {
        variant: "error",
      });
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const onExport = async () => {
    if (!validate()) return;
    try {
      const resp = await challanTrackingAPI.exportReport(fromDate, toDate);
      const blob = new Blob([resp.data], { type: "text/csv" });
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "ChallanTrackingCostReport.csv";
      a.click();
      window.URL.revokeObjectURL(url);
    } catch (ex: any) {
      enqueueSnackbar(ex?.response?.data?.error || ex?.message || String(ex), {
        variant: "error",
      });
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Challan Tracking & Cost Report" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-3">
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
          <div className="col-span-3">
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

          <div className="col-span-6 flex items-center gap-2">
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
                columns={challanTrackingColumns}
                data={rows}
                enablePagination
                defaultPageSize={25}
                enableExport
                exportConfig={{
                  csv: true,
                  excel: true,
                }}
                exportFileName="Challan_Tracking_Cost_Report"
                showSerialNumber
              />
            )}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
