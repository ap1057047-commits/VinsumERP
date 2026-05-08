"use client";

import { useEffect, useState } from "react";
import PageHeader from "@/components/common/PageHeader";
import FilterBar from "@/components/billFlowActions/FilterBar";
import FlowActionsTable from "@/components/billFlowActions/FlowActionTable";
import { BillFlowRow } from "@/interfaces/billFlow";
import DashboardLayout from "@/components/DashboardLayout";
import { updateBillFlowActionsAPI } from "@/lib/api";
import GenericTable from "@/components/common/GenericTable";
import { flowActionDisplayColumns } from "@/columns/flowActionsColumns";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import { useSelector } from "react-redux";
import { enqueueSnackbar } from "notistack";

export default function BillFlowActionsPage() {
  const [rows, setRows] = useState<BillFlowRow[]>([]);
  const [editableRows, setEditableRows] = useState<any[]>([]);
  const [rowErrors, setRowErrors] = useState<
    Record<number, Record<string, string>>
  >({});
  const [loading, setLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);
  const [lastFrom, setLastFrom] = useState<string>("");
  const [lastTo, setLastTo] = useState<string>("");

  const userCode = useSelector((state: any) => state.auth.user.id);

  useEffect(() => {}, []);

  const fetchBillFlowActions = async (fromDate: string, toDate: string) => {
    setLastFrom(fromDate || "");
    setLastTo(toDate || "");
    try {
      setLoading(true);
      const result = await updateBillFlowActionsAPI.getBillFlowActions(
        fromDate,
        toDate,
      );
      const data = result.data || [];
      setRows(data);
      setShowTable(true);
      // map to editable rows structure
      const getProp = (obj: any, ...keys: string[]) => {
        for (const k of keys) {
          if (obj == null) continue;
          if (Object.prototype.hasOwnProperty.call(obj, k) && obj[k] != null)
            return obj[k];
        }
        return undefined;
      };

      // Convert "dd MMM yyyy" to "yyyy-MM-dd"
      const convertDateToISO = (dateStr: string) => {
        if (!dateStr) return "";
        const monthNames = [
          "Jan",
          "Feb",
          "Mar",
          "Apr",
          "May",
          "Jun",
          "Jul",
          "Aug",
          "Sep",
          "Oct",
          "Nov",
          "Dec",
        ];
        const parts = dateStr.trim().split(" ");
        if (parts.length !== 3) return dateStr;
        const day = parts[0].padStart(2, "0");
        const month = monthNames.indexOf(parts[1]);
        const year = parts[2];
        if (month === -1) return dateStr;
        const monthNum = String(month + 1).padStart(2, "0");
        return `${year}-${monthNum}-${day}`;
      };

      const mapped = (data as any[]).map((r) => ({
        InvoiceNo: getProp(r, "INVOICE_NO", "invoicE_NO", "InvoiceNo") || "",
        InvoiceDate:
          getProp(r, "INVOICE_DATE", "invoicE_DATE", "InvoiceDate") || "",
        CustomerName:
          getProp(r, "CUSTOMER_NAME", "customeR_NAME", "CustomerName") || "",
        TotalAmount:
          getProp(r, "TOTAL_AMOUNT", "totaL_AMOUNT", "TotalAmount") || "",
        FlowActionTaken:
          getProp(
            r,
            "FLOW_ACTION_TAKEN",
            "floW_ACTION_TAKEN",
            "flowActioN_TAKEN",
            "FlowActionTaken",
          ) || "",
        ActionDate: convertDateToISO(
          getProp(r, "ACTION_DATE", "actioN_DATE", "ActionDate") || "",
        ),
        NewFlowDate: convertDateToISO(
          getProp(r, "NEW_FLOW_DATE", "neW_FLOW_DATE", "NewFlowDate") || "",
        ),
        Remarks: getProp(r, "REMARKS", "remarkS", "Remarks", "remarks") || "",
        Status: getProp(r, "STATUS", "statuS", "Status", "status") || "",
        CreatedOn: (getProp(r, "CREATED_ON", "CreatedOn", "createD_ON") ||
          "") as string,
        selected: false,
      }));
      setEditableRows(mapped);
      if (data.length === 0) {
        enqueueSnackbar("No data found for the selected date range", {
          variant: "info",
        });
      }
    } catch (error: any) {
      console.error("Failed to fetch Bill Flow Actions:", error);
      const errorMessage =
        error?.response?.data?.message ||
        error?.message ||
        "Failed to fetch data";
      enqueueSnackbar(errorMessage, { variant: "error" });
      setRows([]);
      setEditableRows([]);
      setShowTable(true);
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async () => {
    // validate selected rows
    const errors: Record<number, Record<string, string>> = {};
    editableRows.forEach((r, idx) => {
      if (!r.selected) return;
      const e: Record<string, string> = {};
      if (!r.FlowActionTaken || !r.FlowActionTaken.toString().trim())
        e.FlowActionTaken = "Required";
      if (!r.ActionDate || !r.ActionDate.toString().trim())
        e.ActionDate = "Required";
      if (!r.NewFlowDate || !r.NewFlowDate.toString().trim())
        e.NewFlowDate = "Required";
      if (!r.Remarks || !r.Remarks.toString().trim()) e.Remarks = "Required";
      if (!r.Status || !r.Status.toString().trim()) e.Status = "Required";
      if (Object.keys(e).length > 0) errors[idx] = e;
    });

    if (Object.keys(errors).length > 0) {
      setRowErrors(errors);
      enqueueSnackbar("Please fill all required fields for selected rows", {
        variant: "error",
      });
      window.scrollTo({ top: 0, behavior: "smooth" });
      return;
    }

    // collect selected items
    const items = editableRows
      .filter((r) => r.selected)
      .map((r) => ({
        InvoiceNo: r.InvoiceNo,
        FlowActionTaken: r.FlowActionTaken,
        ActionDate: r.ActionDate,
        NewFlowDate: r.NewFlowDate,
        Remarks: r.Remarks,
        Status: r.Status,
        CreatedOn: r.CreatedOn || "",
      }));
    if (items.length === 0) {
      enqueueSnackbar("Please select at least one row to update", {
        variant: "warning",
      });
      return;
    }

    const payload = {
      UpdatedBy: userCode || localStorage.getItem("userName") || "",
      Items: items,
    };

    try {
      setLoading(true);
      await updateBillFlowActionsAPI.updateBillFlowActions(payload);
      enqueueSnackbar("Bill flow actions updated successfully", {
        variant: "success",
      });
      setRowErrors({});
      // clear inputs for selected rows
      setEditableRows((prev) =>
        prev.map((r) =>
          r.selected
            ? {
                ...r,
                FlowActionTaken: "",
                ActionDate: "",
                NewFlowDate: "",
                Remarks: "",
                Status: "",
                selected: false,
              }
            : r,
        ),
      );
      // refresh list for last used filter
      void fetchBillFlowActions(lastFrom, lastTo);
    } catch (err: any) {
      console.error(err);
      const errorMessage =
        err?.response?.data?.message || err?.message || "Update failed";
      enqueueSnackbar(errorMessage, { variant: "error" });
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Update Bill Flow Actions" />
        <FilterBar
          onShow={(fromDate: string, toDate: string) =>
            fetchBillFlowActions(fromDate, toDate)
          }
          onUpdate={handleUpdate}
          loading={loading}
        />
        {showTable &&
          (loading ? (
            <Loader />
          ) : rows.length === 0 ? (
            <NoData
              message="No data to display"
              description="Please select a date range and click Show."
            />
          ) : (
            <>
              <FlowActionsTable
                rows={editableRows}
                setRows={setEditableRows}
                rowErrors={rowErrors}
                loading={loading}
              />
              <GenericTable
                columns={flowActionDisplayColumns}
                data={rows}
                enableGlobalSearch={true}
                globalSearchPlaceholder="Search..."
                globalSearchKeys={flowActionDisplayColumns.map(
                  (col) => col.key,
                )}
                enableExport={true}
                exportConfig={{ pdf: true, excel: true }}
                exportFileName="Bill_Flow_Action"
                enablePagination={true}
                defaultPageSize={10}
                pageSizeOptions={[10, 20, 50]}
              />
            </>
          ))}
      </div>
    </DashboardLayout>
  );
}
