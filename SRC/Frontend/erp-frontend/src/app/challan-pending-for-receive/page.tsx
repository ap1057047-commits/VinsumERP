"use client";
import React, { useEffect, useMemo, useState } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { SelectInput } from "@/components/common/SelectInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import { challanPendingAPI } from "@/lib/api";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";

export default function ChallanPendingForReceivePage() {
  const { enqueueSnackbar } = useSnackbar();
  const [zones, setZones] = useState<{ label: string; value: string }[]>([]);
  const [zone, setZone] = useState("");
  const [loading, setLoading] = useState(false);

  const [summary, setSummary] = useState<any[]>([]);
  const [manifestRows, setManifestRows] = useState<any[]>([]);
  const [manifestLoading, setManifestLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);
  const [showManifest, setShowManifest] = useState(false);

  useEffect(() => {
    (async () => {
      try {
        // branchType/branchCode can be passed from auth; use defaults for now
        const res = await challanPendingAPI.getZones();
        // log raw response to help debug empty payloads
        // eslint-disable-next-line no-console
        console.debug("CcpChallanPending zones response:", res.data);

        const items = res.data || [];
        setZones(
          items.map((d: any) => {
            const raw = d;
            const label =
              raw && typeof raw === "object"
                ? (raw.label ??
                  raw.text ??
                  raw.TEXT ??
                  raw.LABEL ??
                  raw.val ??
                  raw.value ??
                  "")
                : String(raw ?? "");
            const value =
              raw && typeof raw === "object"
                ? (raw.value ?? raw.val ?? raw.VAL ?? "")
                : String(raw ?? "");
            return { label: String(label), value: String(value) };
          }),
        );
      } catch (err: any) {
        enqueueSnackbar(err?.message || "Failed to load zones", {
          variant: "error",
        });
        setZones([]);
      }
    })();
  }, []);

  const handleShow = async () => {
    setLoading(true);
    setSummary([]);
    setManifestRows([]);
    setShowTable(true);
    setShowManifest(false);
    try {
      const res = await challanPendingAPI.getSummary(zone);
      const data = res.data || [];
      setSummary(data);
      if (data.length === 0) {
        enqueueSnackbar("No data found", { variant: "info" });
      }
    } catch (err: any) {
      enqueueSnackbar(
        err?.response?.data?.error || err?.message || String(err),
        { variant: "error" },
      );
      setSummary([]);
    } finally {
      setLoading(false);
    }
  };

  const handleManifest = async (branch: string, type: string) => {
    setManifestLoading(true);
    setManifestRows([]);
    setShowManifest(true);
    try {
      const r = await challanPendingAPI.getManifest(branch, type);
      const data = r.data || [];
      setManifestRows(data);
      if (data.length === 0) {
        enqueueSnackbar("No manifest data found", { variant: "info" });
      }
    } catch (err: any) {
      enqueueSnackbar(
        err?.response?.data?.error || err?.message || String(err),
        { variant: "error" },
      );
      setManifestRows([]);
    } finally {
      setManifestLoading(false);
    }
  };

  const columns = useMemo(() => {
    return [
      { key: "TOBRN", header: "Branch", sortable: true },
      {
        key: "RC",
        header: "Long Route Challan",
        sortable: false,
        render: (val: any, row: any) => (
          <button
            className="text-blue-600 underline"
            onClick={() => handleManifest(row.TOBRN, "RC")}
          >
            {val ?? ""}
          </button>
        ),
      },
      {
        key: "DC",
        header: "DRS Challan",
        render: (val: any, row: any) => (
          <button
            className="text-blue-600 underline"
            onClick={() => handleManifest(row.TOBRN, "DC")}
          >
            {val ?? ""}
          </button>
        ),
      },
      {
        key: "LC",
        header: "Local Challan",
        render: (val: any, row: any) => (
          <button
            className="text-blue-600 underline"
            onClick={() => handleManifest(row.TOBRN, "LC")}
          >
            {val ?? ""}
          </button>
        ),
      },
    ];
  }, []);

  const manifestColumns = useMemo(() => {
    if (!manifestRows || manifestRows.length === 0) return [];
    const getAny = (row: any, key: string) => {
      if (!row) return undefined;
      if (row[key] !== undefined) return row[key];
      const up = key.toUpperCase();
      if (row[up] !== undefined) return row[up];
      const cap = key.charAt(0).toUpperCase() + key.slice(1);
      if (row[cap] !== undefined) return row[cap];
      const low = key.toLowerCase();
      if (row[low] !== undefined) return row[low];
      return undefined;
    };

    const cols = [
      {
        key: "MnfHdrId",
        header: "New Challan No.",
        sortable: true,
        render: (v: any, row: any) =>
          String(getAny(row, "MnfHdrId") ?? getAny(row, "mnfhdrid") ?? ""),
      },
      {
        key: "mnfno",
        header: "Old Challan No.",
        sortable: true,
        render: (v: any, row: any) =>
          String(getAny(row, "mnfno") ?? getAny(row, "MnfNo") ?? ""),
      },
      {
        key: "RefNo",
        header: "TCS NO.",
        sortable: true,
        render: (v: any, row: any) =>
          String(getAny(row, "RefNo") ?? getAny(row, "REFNO") ?? ""),
      },
      {
        key: "LorryId",
        header: "Vehl No.",
        sortable: true,
        render: (v: any, row: any) =>
          String(getAny(row, "LorryId") ?? getAny(row, "LORRYID") ?? ""),
      },
      {
        key: "ManifestDate",
        header: "Challan Date",
        sortable: true,
        render: (v: any, row: any) => {
          const raw =
            getAny(row, "ManifestDate") ?? getAny(row, "MANIFESTDATE") ?? "";
          if (!raw) return "";
          try {
            const d = raw instanceof Date ? raw : new Date(raw);
            if (isNaN(d.getTime())) return String(raw);
            return d.toLocaleDateString("en-GB", {
              day: "2-digit",
              month: "short",
              year: "numeric",
            });
          } catch {
            return String(raw);
          }
        },
      },
      {
        key: "FromBrn",
        header: "From",
        sortable: true,
        render: (v: any, row: any) =>
          String(getAny(row, "FromBrn") ?? getAny(row, "FROMBRN") ?? ""),
      },
      {
        key: "ToBrn",
        header: "To",
        sortable: true,
        render: (v: any, row: any) =>
          String(getAny(row, "ToBrn") ?? getAny(row, "TOBRN") ?? ""),
      },
      {
        key: "ManifestType",
        header: "Challan Type",
        sortable: true,
        render: (v: any, row: any) => String(getAny(row, "ManifestType") ?? ""),
      },
      {
        key: "ManifestPcs",
        header: "ManifestPcs",
        sortable: true,
        render: (v: any, row: any) =>
          String(
            getAny(row, "ManifestPcs") ?? getAny(row, "MANIFESTPCS") ?? "",
          ),
      },
      {
        key: "Mode",
        header: "Mode",
        sortable: true,
        render: (v: any, row: any) => String(getAny(row, "Mode") ?? ""),
      },
      {
        key: "ManifestWeight",
        header: "Weight",
        sortable: true,
        render: (v: any, row: any) => {
          const val =
            getAny(row, "ManifestWeight") ??
            getAny(row, "MANIFESTWEIGHT") ??
            "";
          return val === null || val === undefined || val === ""
            ? ""
            : String(val);
        },
      },
    ];

    // VIEW column (matches original ASPX 'VIEW' LinkButton behavior)
    cols.push({
      key: "__view",
      header: "View",
      render: ((_: any, row: any) => {
        const challan =
          getAny(row, "MnfHdrId") ??
          getAny(row, "mnfhdrid") ??
          getAny(row, "mnfno") ??
          getAny(row, "MNFHDRID") ??
          "";
        const challanNo = String(challan ?? "");
        const url = `/Show-1045?ChallanNo=${encodeURIComponent(challanNo)}&REFNO=D`;
        return (
          <button
            className="bg-[#dc3545] text-white px-3 py-1 rounded btn-pdf"
            onClick={() =>
              window.open(
                url,
                "popup_window",
                "width=1000,height=600,left=100,top=100,resizable=yes",
              )
            }
          >
            VIEW
          </button>
        );
      }) as any,
    } as any);

    return cols;
  }, [manifestRows]);

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Challan Pending For Receive" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-4">
            <SelectInput
              label="Select Zone"
              value={zone}
              options={[{ label: "ALL", value: "" }, ...zones]}
              onChange={setZone}
            />
            {zones.length === 0 && (
              <div className="text-xs text-gray-500 mt-1">No zones loaded</div>
            )}
          </div>

          <div className="col-span-4 flex items-center gap-2">
            <ActionButton
              label="Show"
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
              onClick={handleShow}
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
          <div className="mt-4">
            {loading ? (
              <Loader />
            ) : summary.length === 0 ? (
              <NoData />
            ) : (
              <GenericTable
                columns={columns}
                data={summary}
                enablePagination
                defaultPageSize={10}
                pageSizeOptions={[10, 20, 50]}
                showSerialNumber
                enableGlobalSearch
              />
            )}
          </div>
        )}

        {showManifest && (
          <div className="mt-4">
            {manifestLoading ? (
              <Loader />
            ) : manifestRows.length > 0 ? (
              <GenericTable
                columns={manifestColumns}
                data={manifestRows}
                enablePagination
                defaultPageSize={10}
                pageSizeOptions={[10, 20, 50]}
                showSerialNumber
                enableGlobalSearch
              />
            ) : (
              <NoData message="No manifest data found" />
            )}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
