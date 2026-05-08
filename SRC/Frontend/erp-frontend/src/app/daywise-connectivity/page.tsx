"use client";
import React, { useState } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import GenericTable from "@/components/common/GenericTable";
import { ActionButton } from "@/components/common/ActionButton";
import { DateInput } from "@/components/common/DateInput";
import { daywiseConnectivityAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function DaywiseConnectivityPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [type, setType] = useState<"Branch" | "Hub">("Branch");
  const [fromDate, setFromDate] = useState<string>("");
  const [toDate, setToDate] = useState<string>("");
  const [loading, setLoading] = useState(false);
  const [columns, setColumns] = useState<any[]>([]);
  const [rows, setRows] = useState<any[]>([]);
  const [showTable, setShowTable] = useState(false);

  const handleSearch = async () => {
    setLoading(true);
    setColumns([]);
    setRows([]);
    setShowTable(true);
    try {
      const res = await daywiseConnectivityAPI.getData({
        Type: type,
        FromDate: fromDate,
        ToDate: toDate,
      });
      const payload = res.data || {};
      const cols = (payload.columns || []).map((c: string) => ({
        key: c,
        header: c.replace(/_/g, " "),
        sortable: true,
      }));
      setColumns(cols);
      const rowsData = payload.rows || [];
      setRows(rowsData);
      if (rowsData.length === 0) {
        enqueueSnackbar("No data found", { variant: "info" });
      }
    } catch (err: any) {
      enqueueSnackbar(
        err?.response?.data?.error || err?.message || "Failed to fetch data",
        { variant: "error" },
      );
      setColumns([]);
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const handleReload = () => {
    setFromDate("");
    setToDate("");
    setRows([]);
    setColumns([]);
    setShowTable(false);
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Branch Day Wise Connectivity" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-3 flex items-center gap-3">
            <span className="text-sm font-medium text-gray-700">Type</span>
            <div className="flex items-center gap-4">
              <label className="inline-flex items-center">
                <input
                  type="radio"
                  name="type"
                  value="Branch"
                  checked={type === "Branch"}
                  onChange={() => setType("Branch")}
                />
                <span className="ml-2 text-sm">Branch</span>
              </label>
              <label className="inline-flex items-center">
                <input
                  type="radio"
                  name="type"
                  value="Hub"
                  checked={type === "Hub"}
                  onChange={() => setType("Hub")}
                />
                <span className="ml-2 text-sm">Hub</span>
              </label>
            </div>
          </div>

          <div className="col-span-3">
            <DateInput
              label="From Date"
              value={fromDate}
              onChange={setFromDate}
            />
          </div>

          <div className="col-span-3">
            <DateInput label="To Date" value={toDate} onChange={setToDate} />
          </div>

          <div className="col-span-3 flex items-center gap-2">
            <ActionButton
              label="Search"
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
              onClick={handleSearch}
              loading={loading}
            />
            <ActionButton
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              label="Reload"
              onClick={handleReload}
              disabled={loading}
            />
          </div>
        </div>

        {showTable && (
          <div className="mt-4">
            {loading ? (
              <Loader />
            ) : rows.length === 0 ? (
              <NoData
                message="No results found"
                description="Try adjusting your filters or date range."
              />
            ) : (
              <GenericTable
                columns={columns}
                data={rows}
                enablePagination
                showSerialNumber
                enableGlobalSearch
                enableExport
                exportConfig={{
                  copy: true,
                  pdf: true,
                  csv: true,
                  excel: true,
                  print: true,
                }}
                exportFileName={`DaywiseConnectivity_${fromDate || ""}_${toDate || ""}`}
              />
            )}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
