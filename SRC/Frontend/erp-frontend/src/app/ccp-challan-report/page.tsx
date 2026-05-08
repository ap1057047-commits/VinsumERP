"use client";
import React, { useEffect, useMemo, useState } from "react";
import { DateInput } from "@/components/common/DateInput";
import CustomMultiSelect from "@/components/Uiparts/CustomMultiSelect";
import { SelectInput } from "@/components/common/SelectInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import PageHeader from "@/components/common/PageHeader";
import { ccpChallanAPI } from "@/lib/api";
import DashboardLayout from "@/components/DashboardLayout";

export default function CcpChallanReportPage() {
  const [branches, setBranches] = useState<{ label: string; value: string }[]>([]);
  const [origins, setOrigins] = useState<string[]>([]);
  const [destinations, setDestinations] = useState<string[]>([]);
  const [challanType, setChallanType] = useState("");
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");

  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);

  const [errors, setErrors] = useState<{ fromDate?: string; toDate?: string; origins?: string }>(
    {}
  );

  useEffect(() => {
    // load branches (use ccpChallanAPI branches endpoint for this report)
    ccpChallanAPI
      .getBranches()
      .then((r: any) => {
        const data = (r.data ?? []) as any[];
        setBranches(data.map((d) => ({ label: d.label ?? d.text ?? d.TEXT, value: d.value ?? d.val ?? d.VAL })));
      })
      .catch(() => setBranches([]));
  }, []);

  const onSearch = async () => {
    const nextErrors: any = {};
    if (!fromDate) nextErrors.fromDate = "Please select From Date";
    if (!toDate) nextErrors.toDate = "Please select To Date";
    if (!origins || origins.length === 0) nextErrors.origins = "Please select at least one origin";

    setErrors(nextErrors);
    if (Object.keys(nextErrors).length > 0) return;

    setLoading(true);
    try {
      const resp = await ccpChallanAPI.getReport({
        fromDate,
        toDate,
        origins,
        destinations,
        challanType,
        exportToExcel: false,
      });

      // normalize response (rows)
      const data = resp.data?.rows ?? resp.data ?? [];
      setRows(data as any[]);
    } catch (err) {
      // show as inline error on top area
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const columns = useMemo(() => {
    if (!rows || rows.length === 0) return [];
    const keys = Object.keys(rows[0]);
    return keys.map((k) => {
      const base: any = { key: k as any, header: k.replace(/_/g, " "), sortable: true };
      if (["CH_WGT", "COLLECTION", "DLY_CHRG"].includes(k)) {
        return {
          ...base,
          align: "right",
          render: (val: any) => {
            if (val === null || val === undefined || val === "") return "0.00";
            const n = Number(val);
            if (isNaN(n)) return String(val);
            return n.toFixed(2);
          },
        };
      }
      return base;
    }) as any;
  }, [rows]);

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="CCP Challan Report" />

        <div className="grid grid-cols-3 gap-4 mb-4">
        <div>
          <CustomMultiSelect
            name="origins"
            value={origins}
            options={branches}
            label={["Origin"]}
            onChange={(e: any) => {
              const v = e.target.value as string[];
              setOrigins(v);
              setErrors((s) => ({ ...s, origins: undefined }));
            }}
            disabled={loading}
            error={errors.origins}
          />
        </div>

        <div>
          <CustomMultiSelect
            name="destinations"
            value={destinations}
            options={branches}
            label={["Destination"]}
            onChange={(e: any) => setDestinations(e.target.value as string[])}
            disabled={loading}
            error={undefined}
          />
        </div>

        <div>
          <SelectInput
            label="Challan Type"
            value={challanType}
            options={[
              { label: "ALL", value: "" },
              { label: "ROUTE CHALLAN", value: "RC" },
              { label: "LOCAL CHALLAN", value: "LC" },
              { label: "LOCAL CHALLAN", value: "PC" },
              { label: "DELIVERY CHALLAN", value: "DC" },
            ]}
            onChange={(v) => setChallanType(v)}
            disabled={loading}
            error={undefined}
          />
        </div>
      </div>

      <div className="grid grid-cols-3 gap-4 mb-4">
        <DateInput label="From Date" value={fromDate} onChange={(v) => { setFromDate(v); setErrors((s) => ({ ...s, fromDate: undefined })); }} error={errors.fromDate} disabled={loading} />
        <DateInput label="To Date" value={toDate} onChange={(v) => { setToDate(v); setErrors((s) => ({ ...s, toDate: undefined })); }} error={errors.toDate} disabled={loading} />

        <div className="flex items-end gap-2">
          <ActionButton color="bg-blue-600" label={loading ? "Loading..." : "Show"} onClick={onSearch} disabled={loading} loading={loading} />
          <ActionButton color="bg-gray-600" label="Reload" onClick={() => { setOrigins([]); setDestinations([]); setFromDate(""); setToDate(""); setRows([]); setChallanType(""); }} disabled={loading} />
        </div>
      </div>

        <div className="mt-4">
          {rows.length === 0 ? (
            <div className="text-sm text-gray-600">No data. Run a search.</div>
          ) : (
            <GenericTable
              columns={columns}
              data={rows}
              enableGlobalSearch
              enablePagination
              defaultPageSize={10}
              pageSizeOptions={[10,20,50]}
              enableExport
              exportConfig={{ csv: true, excel: true, pdf: true, print: true }}
              showSerialNumber
            />
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}
