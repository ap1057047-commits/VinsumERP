"use client";
import React, { useMemo, useState } from "react";
import { useSnackbar } from "notistack";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import PageHeader from "@/components/common/PageHeader";
import DashboardLayout from "@/components/DashboardLayout";
import { feedRouteAPI } from "@/lib/api";
import AutoCompleteInput from "@/components/common/AutoCompleteInput";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function FeedRouteReportPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [vehicleNo, setVehicleNo] = useState("");
  const [suggestions, setSuggestions] = useState<string[]>([]);
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [errors, setErrors] = useState<{
    vehicleNo?: string;
    fromDate?: string;
    toDate?: string;
  }>({});
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [showTable, setShowTable] = useState(false);

  const onVehicleChange = async (v: string) => {
    setVehicleNo(v);
    setErrors((s) => ({ ...s, vehicleNo: undefined }));

    if (!v || v.length < 3) {
      setSuggestions([]);
      return;
    }

    try {
      const resp = await feedRouteAPI.searchVehicles(v, 10);
      setSuggestions(resp.data ?? []);
    } catch {
      setSuggestions([]);
    }
  };

  const onSearch = async () => {
    const next: any = {};
    if (!vehicleNo) next.vehicleNo = "Please enter Vehicle No";
    if (!fromDate) next.fromDate = "Please select From Date";
    if (!toDate) next.toDate = "Please select To Date";

    setErrors(next);
    if (Object.keys(next).length > 0) return;

    setLoading(true);
    setShowTable(true);
    try {
      const resp = await feedRouteAPI.getData({ vehicleNo, fromDate, toDate });
      const data = resp.data?.rows ?? resp.data ?? [];
      setRows(data as any[]);
      if (data.length === 0) {
        enqueueSnackbar("No data found", { variant: "info" });
      }
    } catch (err: any) {
      enqueueSnackbar(
        err?.response?.data?.error || err?.message || "Failed to fetch data",
        { variant: "error" },
      );
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const onReload = () => {
    setVehicleNo("");
    setFromDate("");
    setToDate("");
    setRows([]);
    setSuggestions([]);
    setErrors({});
    setShowTable(false);
  };

  const columns = useMemo(() => {
    if (!rows || rows.length === 0) return [];
    const keys = Object.keys(rows[0]);
    return keys.map((k) => {
      if (k === "TCS_No") {
        return {
          key: k,
          header: "TCS No.",
          sortable: true,
          render: (val: any) => (
            <button
              className="text-blue-600 underline text-sm"
              onClick={async () => {
                try {
                  const resp = await feedRouteAPI.checkTcs(String(val));
                  const body = resp.data ?? {};
                  if (body.exists) {
                    const url = `FeedRouteDetail.aspx?TCSNo=${encodeURIComponent(String(val))}`;
                    window.open(
                      url,
                      "popup_window",
                      "width=1000,height=600,left=100,top=100,resizable=yes",
                    );
                  } else {
                    enqueueSnackbar(
                      body.message ||
                        "Validation: No Challan in TCS please add Challan First !",
                      { variant: "warning" },
                    );
                  }
                } catch (ex: any) {
                  enqueueSnackbar(
                    ex?.response?.data?.message ||
                      ex?.message ||
                      "Error while checking TCS",
                    { variant: "error" },
                  );
                }
              }}
            >
              {String(val)}
            </button>
          ),
        } as any;
      }

      return {
        key: k as any,
        header: k.replace(/_/g, " "),
        sortable: true,
      } as any;
    });
  }, [rows]);

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Feed Route" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-3">
            <div className="flex flex-col gap-1.5">
              <label className="text-sm font-medium">Vehicle No</label>
              <AutoCompleteInput
                value={vehicleNo}
                onChange={(v) => {
                  setVehicleNo(v);
                  setErrors((s) => ({ ...s, vehicleNo: undefined }));
                }}
                fetchSuggestions={(prefix) =>
                  feedRouteAPI
                    .searchVehicles(prefix, 10)
                    .then((r) => r.data ?? [])
                }
                placeholder="Type at least 3 chars"
                error={errors.vehicleNo}
              />
            </div>
          </div>

          <div className="col-span-3">
            <DateInput
              label="From Date"
              value={fromDate}
              onChange={setFromDate}
              error={errors.fromDate}
            />
          </div>

          <div className="col-span-3">
            <DateInput
              label="To Date"
              value={toDate}
              onChange={setToDate}
              error={errors.toDate}
            />
          </div>

          <div className="col-span-3 flex items-center gap-2">
            <ActionButton
              label="Show"
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
              onClick={onSearch}
              loading={loading}
            />
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={onReload}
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
                enableGlobalSearch
                enablePagination
                defaultPageSize={20}
                pageSizeOptions={[10, 20, 50]}
                enableExport
                exportConfig={{
                  csv: true,
                  excel: true,
                  pdf: true,
                  print: true,
                }}
                showSerialNumber
              />
            )}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
