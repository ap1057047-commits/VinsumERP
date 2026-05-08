"use client";

import { useState, useEffect } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { DateInput } from "@/components/common/DateInput";
import { SelectInput } from "@/components/common/SelectInput";
import { ActionButton } from "@/components/common/ActionButton";
import Loader from "@/components/common/Loader";
import { dailyBusinessAPI } from "@/lib/api";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function DailyBusinessReportPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [finYear, setFinYear] = useState("");
  const [finYearOptions, setFinYearOptions] = useState<
    { label: string; value: string }[]
  >([]);
  const [category, setCategory] = useState("ALL");
  const [branch, setBranch] = useState("ALL");
  const [branchOptions, setBranchOptions] = useState<
    { label: string; value: string }[]
  >([{ label: "ALL", value: "ALL" }]);
  const [zoneOptions, setZoneOptions] = useState<
    { label: string; value: string }[]
  >([{ label: "ALL", value: "ALL" }]);
  const [zone, setZone] = useState("ALL");
  const [loading, setLoading] = useState(false);
  const [html, setHtml] = useState("");
  const [showTable, setShowTable] = useState(false);
  const [fromDateError, setFromDateError] = useState<string | null>(null);
  const [toDateError, setToDateError] = useState<string | null>(null);
  const [finYearError, setFinYearError] = useState<string | null>(null);
  const [branchError, setBranchError] = useState<string | null>(null);
  const [zoneError, setZoneError] = useState<string | null>(null);

  const handleShow = async (exportToExcel = false) => {
    // clear previous errors
    setFromDateError(null);
    setToDateError(null);
    setFinYearError(null);
    setBranchError(null);
    setZoneError(null);

    // validate required fields
    let hasError = false;
    if (!fromDate) {
      setFromDateError("From date is required");
      hasError = true;
    }
    if (!toDate) {
      setToDateError("To date is required");
      hasError = true;
    }
    if (!finYear) {
      setFinYearError("Financial year is required");
      hasError = true;
    }
    if (category === "BR" && (!branch || branch === "")) {
      setBranchError("Branch is required");
      hasError = true;
    }
    if (category === "ZN" && (!zone || zone === "")) {
      setZoneError("Zone is required");
      hasError = true;
    }

    if (hasError) return;
    try {
      setLoading(true);
      setShowTable(true);
      const params = { fromDate, toDate, finYear, category, branch, zone };
      if (exportToExcel) {
        const res = await dailyBusinessAPI.exportReport(params);
        console.log("dailyBusiness export response", res);
        const blob =
          res.data instanceof Blob
            ? res.data
            : new Blob([res.data], {
                type:
                  res.headers?.["content-type"] || "application/vnd.ms-excel",
              });
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = url;
        a.download = `DailyBusinessReport_${new Date().toISOString().slice(0, 19).replace(/[:T]/g, "")}.xls`;
        document.body.appendChild(a);
        a.click();
        a.remove();
        window.URL.revokeObjectURL(url);
        enqueueSnackbar("Report exported successfully", { variant: "success" });
      } else {
        const res = await dailyBusinessAPI.getReport(params);
        const htmlData = res.data?.html || res.data || "";
        setHtml(htmlData);
        if (!htmlData) {
          enqueueSnackbar("No data found", { variant: "info" });
        }
      }
    } catch (err: any) {
      enqueueSnackbar(err?.response?.data?.error || String(err), {
        variant: "error",
      });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    // load fin years and branches
    dailyBusinessAPI
      .getFinYears()
      .then((res) => {
        const data = res.data || [];
        setFinYearOptions(data);
        if ((!finYear || finYear === "") && data.length > 0) {
          try {
            // data might be array of { value, label } or strings
            const first = data[0];
            const val = first?.value ?? first;
            if (val) setFinYear(val);
          } catch {}
        }
      })
      .catch((e) => console.error("finYears load error", e));

    dailyBusinessAPI
      .getBranches()
      .then((res) => {
        const data = res.data || [];
        setBranchOptions(data);
      })
      .catch((e) => console.error("branches load error", e));

    dailyBusinessAPI
      .getZones()
      .then((res) => {
        const data = res.data || [];
        setZoneOptions(data);
      })
      .catch((e) => console.error("zones load error", e));
  }, []);

  return (
    <DashboardLayout>
      <div className="p-4">
        <PageHeader title="Monthly / Daily Business Report" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-2">
            <SelectInput
              label="Fin Year"
              value={finYear}
              options={finYearOptions}
              onChange={setFinYear}
            />
          </div>
          <div className="col-span-2">
            <DateInput
              label="From Date"
              value={fromDate}
              onChange={(v) => {
                setFromDate(v);
                setFromDateError(null);
              }}
              error={fromDateError}
              required
            />
          </div>
          <div className="col-span-2">
            <DateInput
              label="To Date"
              value={toDate}
              onChange={(v) => {
                setToDate(v);
                setToDateError(null);
              }}
              error={toDateError}
              required
            />
          </div>
          <div className="col-span-2">
            <SelectInput
              label="Category"
              value={category}
              options={[
                { label: "ALL", value: "ALL" },
                { label: "Branch", value: "BR" },
                { label: "Zone", value: "ZN" },
              ]}
              onChange={(v) => {
                setCategory(v);
                setBranchError(null);
                setZoneError(null);
              }}
            />
          </div>
          {category === "BR" && (
            <div className="col-span-2">
              <SelectInput
                label="Branch"
                value={branch}
                options={branchOptions}
                onChange={(v) => {
                  setBranch(v);
                  setBranchError(null);
                }}
                error={branchError}
              />
            </div>
          )}
          {category === "ZN" && (
            <div className="col-span-2">
              <SelectInput
                label="Zone"
                value={zone}
                options={zoneOptions}
                onChange={(v) => {
                  setZone(v);
                  setZoneError(null);
                }}
                error={zoneError}
              />
            </div>
          )}
          <div className="col-span-3 flex items-center gap-2">
            <ActionButton
              label="Export To Excel"
              onClick={() => handleShow(true)}
              color={`${BUTTON_COLOR.EXCEL} ${BUTTON_HOVER_COLOR.EXCEL}`}
            />
            <ActionButton
              label="Reload"
              onClick={() => window.location.reload()}
              loading={false}
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
            />
          </div>
        </div>

        {showTable && (
          <div className="mt-4">
            {loading ? (
              <Loader />
            ) : (
              <div id="TBLMAIN" dangerouslySetInnerHTML={{ __html: html }} />
            )}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
