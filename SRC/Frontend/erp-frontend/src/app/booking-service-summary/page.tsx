"use client";
import React, { useEffect, useState } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { DateInput } from "@/components/common/DateInput";
import { SelectInput } from "@/components/common/SelectInput";
import { MultiSelect } from "@/components/common/MultiSelect";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import { TableColumn } from "@/interfaces/table";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import { commonAPI, bookingServiceAPI } from "@/lib/api";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function BookingServiceSummaryPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [reportType, setReportType] = useState("BS");
  const [errorFromDate, setErrorFromDate] = useState<string | null>(null);
  const [errorToDate, setErrorToDate] = useState<string | null>(null);
  const [errorOrigins, setErrorOrigins] = useState<string | null>(null);
  const [errorDestinations, setErrorDestinations] = useState<string | null>(
    null,
  );
  const [branchOptions, setBranchOptions] = useState<string[]>([]);
  const [origins, setOrigins] = useState<string[]>([]);
  const [destinations, setDestinations] = useState<string[]>([]);
  const [rows, setRows] = useState<any[]>([]);
  const [columns, setColumns] = useState<TableColumn<any>[]>([]);
  const [loading, setLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);

  useEffect(() => {
    fetchBranches();
  }, []);

  const fetchBranches = async () => {
    try {
      const res = await commonAPI.getBranches();
      const data = res?.data || [];
      const opts = (data || []).map((d: any) => {
        if (typeof d === "string") return d;
        // handle lowercase properties from API: { code, name }
        if (d.name) {
          const nm = String(d.name).trim();
          if (nm.includes(">")) return nm;
          if (d.code) return `${d.code} > ${nm}`;
          return nm;
        }
        return JSON.stringify(d);
      });
      setBranchOptions(opts);
    } catch (ex) {
      // ignore
      setBranchOptions([]);
    }
  };

  const getCodes = (items: string[]) =>
    items
      .map((it) => (it.includes(">") ? it.split(">")[0].trim() : it.trim()))
      .filter(Boolean);

  const onShow = async () => {
    // clear previous errors
    setErrorFromDate(null);
    setErrorToDate(null);
    setErrorOrigins(null);
    setErrorDestinations(null);

    let hasError = false;
    if (!fromDate) {
      setErrorFromDate("From date required");
      hasError = true;
    }
    if (!toDate) {
      setErrorToDate("To date required");
      hasError = true;
    }

    const orig = getCodes(origins);
    if (orig.length === 0) {
      setErrorOrigins("Select at least one origin");
      hasError = true;
    }
    const dest = getCodes(destinations);
    if ((reportType === "BS" || reportType === "BD") && dest.length === 0) {
      setErrorDestinations("Select at least one destination");
      hasError = true;
    }

    if (hasError) return;

    setLoading(true);
    setShowTable(true);
    try {
      const res = await bookingServiceAPI.getBookingServiceReport({
        FromDate: fromDate,
        ToDate: toDate,
        ReportType: reportType,
        Origins: orig,
        Destinations: dest,
      });
      const data = res?.data || [];
      setRows(data);
      if (data.length > 0) {
        const keys = Object.keys(data[0]);
        const cols: TableColumn<any>[] = keys.map((k) => ({
          key: k as any,
          header: k.replace(/_/g, " "),
        }));
        setColumns(cols);
      } else {
        setColumns([]);
        enqueueSnackbar("No data found", { variant: "info" });
      }
    } catch (ex: any) {
      const err = ex?.response?.data?.error || ex.message || String(ex);
      enqueueSnackbar(err, { variant: "error" });
      setRows([]);
      setColumns([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Booking Service Report" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-2">
            <SelectInput
              label="Report Type"
              value={reportType}
              onChange={setReportType}
              options={[
                { label: "Branch Summary", value: "BS" },
                { label: "Branch Detail", value: "BD" },
                { label: "Hub Summary", value: "HS" },
                { label: "Hub Detail", value: "HD" },
              ]}
              disabled={loading}
            />
          </div>

          <div className="col-span-2">
            <MultiSelect
              label="Origin"
              options={branchOptions}
              value={origins}
              onChange={setOrigins}
              error={errorOrigins}
              required
              disabled={loading}
            />
          </div>

          <div className="col-span-2">
            <MultiSelect
              label="Destination"
              options={branchOptions}
              value={destinations}
              onChange={setDestinations}
              error={errorDestinations}
              required
              disabled={loading}
            />
          </div>

          <div className="col-span-2">
            <DateInput
              label="From"
              value={fromDate}
              onChange={setFromDate}
              error={errorFromDate}
              required
              disabled={loading}
            />
          </div>
          <div className="col-span-2">
            <DateInput
              label="To"
              value={toDate}
              onChange={setToDate}
              error={errorToDate}
              required
              disabled={loading}
            />
          </div>

          <div className="col-span-2 flex items-center gap-2">
            <ActionButton
              label="Show"
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
              onClick={onShow}
              loading={loading}
              disabled={loading}
            />
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={() => window.location.reload()}
              loading={loading}
              disabled={loading}
            />
          </div>
        </div>

        {showTable && (
          <div>
            {loading ? (
              <Loader />
            ) : rows.length === 0 ? (
              <NoData
                message="No data"
                description="Adjust filters and try again."
              />
            ) : (
              <GenericTable
                columns={columns}
                data={rows}
                enablePagination
                defaultPageSize={20}
                enableExport
                exportConfig={{
                  excel: true,
                  csv: true,
                  copy: true,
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
