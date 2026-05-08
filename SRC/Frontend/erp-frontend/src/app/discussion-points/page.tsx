"use client";

import { useEffect, useState } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import GenericTable from "@/components/common/GenericTable";
import { TextInput } from "@/components/common/TextInput";
import { ActionButton } from "@/components/common/ActionButton";
import Loader from "@/components/common/Loader";
import { discussionAPI } from "@/lib/api";
import { TableColumn } from "@/interfaces/table";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function DiscussionPointsPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);

  useEffect(() => {
    setLoading(true);
    discussionAPI
      .getList()
      .then((res) => {
        const data = res.data || [];
        setRows(
          data.map((r: any) => ({
            id: r.id,
            date: r.date,
            department: r.department,
            // API may return different keys: sub_Dpt / subDpt
            subDpt: r.sub_Dpt ?? r.subDpt ?? "",
            // point may be under point_of_Discussion
            point: r.point_of_Discussion ?? r.point ?? "",
            // reference may be under reference_Documents
            reference: r.reference_Documents ?? r.reference ?? "",
            uom: r.uom,
            target: r.target,
            actual: r.actual,
            remarks: r.remarks,
          })),
        );
        setShowTable(true);
        if (data.length === 0) {
          enqueueSnackbar("No data found", { variant: "info" });
        }
      })
      .catch((e) => {
        enqueueSnackbar(String(e), { variant: "error" });
        setShowTable(true);
      })
      .finally(() => setLoading(false));
  }, []);

  const handleChange = (idx: number, field: string, value: string) => {
    const copy = [...rows];
    copy[idx] = { ...copy[idx], [field]: value };
    setRows(copy);
  };

  const columns: TableColumn<any>[] = [
    { key: "id", header: "Id" },
    { key: "date", header: "Date" },
    { key: "department", header: "Department" },
    { key: "subDpt", header: "Sub Dpt" },
    { key: "point", header: "Point" },
    { key: "reference", header: "Reference" },
    { key: "uom", header: "UOM" },
    {
      key: "target",
      header: "Target",
      render: (val, row, rowIndex) => (
        <textarea
          value={val || ""}
          onChange={(e) => handleChange(rowIndex!, "target", e.target.value)}
          rows={2}
          className="border rounded p-1"
          // style={{ minWidth: 400 }}
        />
      ),
    },
    {
      key: "actual",
      header: "Actual",
      render: (val, row, rowIndex) => (
        <textarea
          value={val || ""}
          onChange={(e) => handleChange(rowIndex!, "actual", e.target.value)}
          rows={2}
          className="border rounded p-1"
          // style={{ minWidth: 400 }}
        />
      ),
    },
    {
      key: "remarks",
      header: "Remarks",
      render: (val, row, rowIndex) => (
        <textarea
          value={val || ""}
          onChange={(e) => handleChange(rowIndex!, "remarks", e.target.value)}
          rows={3}
          className="border rounded p-1"
          style={{ minWidth: 600 }}
        />
      ),
    },
  ];

  const normalColumns: TableColumn<any>[] = [
    { key: "id", header: "Id" },
    { key: "date", header: "Date" },
    { key: "department", header: "Department" },
    { key: "subDpt", header: "Sub Dpt" },
    { key: "point", header: "Point" },
    { key: "reference", header: "Reference" },
    { key: "uom", header: "UOM" },
    {
      key: "target",
      header: "Target",
    },
    {
      key: "actual",
      header: "Actual",
    },
    {
      key: "remarks",
      header: "Remarks",
    },
  ];

  const handleSave = async () => {
    setLoading(true);
    try {
      const payload = rows.map((r) => ({
        id: r.id,
        target: r.target,
        actual: r.actual,
        remarks: r.remarks,
        updated_by: localStorage.getItem("usercode") || "",
      }));
      const res = await discussionAPI.update(payload);
      if (res.data && res.data.success) {
        enqueueSnackbar("Saved successfully", { variant: "success" });
      } else {
        enqueueSnackbar("Saved (server returned unexpected response)", {
          variant: "warning",
        });
      }
    } catch (err: any) {
      enqueueSnackbar(err?.response?.data?.error || String(err), {
        variant: "error",
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-4">
        <PageHeader title="Discussion Points" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-12 flex gap-2 mb-4">
            <ActionButton
              label="Save"
              color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
              onClick={handleSave}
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
            ) : (
              <div>
                <GenericTable
                  columns={columns}
                  data={rows}
                  enablePagination={false}
                  enableGlobalSearch={false}
                  enableExport={false}
                />

                <GenericTable
                  columns={normalColumns}
                  data={rows}
                  enablePagination={true}
                  enableGlobalSearch={false}
                  enableExport={true}
                  exportConfig={{
                    excel: true,
                    pdf: true,
                  }}
                />
              </div>
            )}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
