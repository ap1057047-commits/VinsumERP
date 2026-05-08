"use client";

import React, { useState } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { branchInOutWeightAPI } from "@/lib/api";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { NoData } from "@/components/common/NoData";
import { useSelector } from "react-redux";
import { branchInOutWeightColumns } from "@/columns/branchInOutWeightColumns";

export default function BranchInOutWeightPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [errorFromDate, setErrorFromDate] = useState<string | null>(null);
  const [errorToDate, setErrorToDate] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [showTable, setShowTable] = useState(false);

  // Get branch info from Redux store (adjust selector based on your Redux structure)
  const branchType = useSelector(
    (state: any) => state.auth?.user?.branchType || "",
  );
  const branch = useSelector(
    (state: any) => state.auth?.selectedBranchCode || "",
  );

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
      const res = await branchInOutWeightAPI.getReport(
        fromDate,
        toDate,
        branchType,
        branch,
      );
      const data = res?.data || [];
      if (data.length === 0) {
        enqueueSnackbar("No data found", { variant: "info" });
      }
      setRows(data);
    } catch (ex: any) {
      enqueueSnackbar(ex?.response?.data?.error || ex?.message || String(ex), {
        variant: "error",
      });
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Branch In Out Weight" />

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
                columns={branchInOutWeightColumns}
                data={rows}
                enablePagination
                defaultPageSize={20}
                enableExport
                exportConfig={{
                  csv: true,
                  excel: true,
                }}
                exportFileName="Branch In Out Weight Report"
              />
            )}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
