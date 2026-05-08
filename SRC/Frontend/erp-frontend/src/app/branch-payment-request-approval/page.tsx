"use client";

import React, { use, useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { DateInput } from "@/components/common/DateInput";
import { SelectInput } from "@/components/common/SelectInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import { ConfirmationModal } from "@/components/common/ConfirmationModal";
import { branchPaymentAPI } from "@/lib/api";
import {
  branchPaymentRequestApprovalColumns,
  branchPaymentRequestApprovalColumnsWithoutActions,
} from "@/columns/branchPaymentRequestApprovalColumns";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { useSelector } from "react-redux";
import { enqueueSnackbar } from "notistack";

export default function BranchPaymentRequestApprovalPage() {
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [errorFromDate, setErrorFromDate] = useState<string | null>(null);
  const [errorToDate, setErrorToDate] = useState<string | null>(null);
  const [zone, setZone] = useState("");
  const [branch, setBranch] = useState("");
  const [zones, setZones] = useState<string[]>([]);
  const [branches, setBranches] = useState<{ value: string; label: string }[]>(
    [],
  );
  const [pendingRows, setPendingRows] = useState<any[]>([]);
  const [reportRows, setReportRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [pendingLoading, setPendingLoading] = useState(false);
  const [showReport, setShowReport] = useState(false);
  const [confirmModal, setConfirmModal] = useState<{
    isOpen: boolean;
    title: string;
    message: string;
    action: "approve" | "reject" | null;
    requestNo: string | null;
  }>({ isOpen: false, title: "", message: "", action: null, requestNo: null });

  const userCode = useSelector((state: any) => state.auth.user.id);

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

  const fetchPending = async () => {
    setPendingLoading(true);
    try {
      const res = await branchPaymentAPI.getPending("", "", "", "");
      const data = res?.data || [];
      setPendingRows(data);
      if (data.length === 0)
        enqueueSnackbar("No pending requests found", { variant: "info" });
    } catch (ex: any) {
      enqueueSnackbar(
        ex?.response?.data?.error ||
          ex?.message ||
          "Failed to fetch pending requests",
        { variant: "error" },
      );
      setPendingRows([]);
    } finally {
      setPendingLoading(false);
    }
  };

  useEffect(() => {
    fetchPending();
    fetchZones();
  }, []);

  useEffect(() => {
    if (zone) {
      fetchBranches(zone);
    } else {
      setBranches([]);
      setBranch("");
    }
  }, [zone]);

  const fetchZones = async () => {
    try {
      const res = await branchPaymentAPI.getZones();
      setZones(res?.data || []);
    } catch (ex: any) {
      console.error("Failed to fetch zones", ex);
    }
  };

  const fetchBranches = async (selectedZone: string) => {
    try {
      const res = await branchPaymentAPI.getBranches(selectedZone);
      setBranches(res?.data || []);
    } catch (ex: any) {
      console.error("Failed to fetch branches", ex);
    }
  };

  const onShow = async () => {
    if (!validate()) return;
    setLoading(true);
    setShowReport(true);
    try {
      const res = await branchPaymentAPI.getReport(
        zone,
        branch,
        fromDate,
        toDate,
      );
      const data = res?.data || [];
      setReportRows(data);
      if (data.length === 0)
        enqueueSnackbar("No data found", { variant: "info" });
    } catch (ex: any) {
      enqueueSnackbar(
        ex?.response?.data?.error || ex?.message || "Failed to fetch report",
        { variant: "error" },
      );
      setReportRows([]);
    } finally {
      setLoading(false);
    }
  };

  const onApprove = async (requestNo: string) => {
    setConfirmModal({
      isOpen: true,
      title: "Approve Request",
      message: "Are you sure you want to approve this payment request?",
      action: "approve",
      requestNo,
    });
  };

  const onReject = async (requestNo: string) => {
    setConfirmModal({
      isOpen: true,
      title: "Reject Request",
      message: "Are you sure you want to reject this payment request?",
      action: "reject",
      requestNo,
    });
  };

  const handleConfirmAction = async () => {
    const { action, requestNo } = confirmModal;
    setConfirmModal({
      isOpen: false,
      title: "",
      message: "",
      action: null,
      requestNo: null,
    });

    if (!requestNo) return;

    try {
      if (action === "approve") {
        await branchPaymentAPI.approve({
          requestNo,
          modifiedBy: userCode || "",
        });
        enqueueSnackbar("Approved Successfully!", { variant: "success" });
      } else if (action === "reject") {
        await branchPaymentAPI.reject({
          requestNo,
          modifiedBy: userCode || "",
        });
        enqueueSnackbar("Rejected Successfully!", { variant: "success" });
      }

      // Refresh the page so the UI updates consistently after action
      if (typeof window !== "undefined") window.location.reload();
    } catch (ex: any) {
      enqueueSnackbar(
        ex?.response?.data?.error || ex?.message || "Action failed",
        { variant: "error" },
      );
    }
  };

  const onExport = async () => {
    if (!validate()) return;
    try {
      const resp = await branchPaymentAPI.exportReport(
        zone,
        branch,
        fromDate,
        toDate,
      );
      const blob = new Blob([resp.data], { type: "text/csv" });
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "BranchPaymentReport.csv";
      a.click();
      window.URL.revokeObjectURL(url);
    } catch (ex: any) {
      enqueueSnackbar(
        ex?.response?.data?.error || ex?.message || "Export failed",
        { variant: "error" },
      );
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Branch Payment Request Approval" />

        {/* Pending Requests Grid */}
        {pendingLoading ? (
          <Loader />
        ) : pendingRows.length == 0 ? (
          <NoData message="No pending request" />
        ) : (
          <div className="mb-4">
            <h3 className="text-md font-semibold mb-2">Pending Requests</h3>
            <div style={{ maxHeight: "300px", overflowY: "auto" }}>
              <GenericTable
                columns={branchPaymentRequestApprovalColumns(
                  onApprove,
                  onReject,
                )}
                data={pendingRows}
                showSerialNumber
              />
            </div>
          </div>
        )}

        {/* Filter Section */}
        <div className={`${CARD_STYLE} grid-cols-16`}>
          <div className="col-span-2">
            <SelectInput
              label="Zone"
              value={zone}
              onChange={(v) => {
                setZone(v);
                setBranch("");
              }}
              options={[
                { value: "", label: "ALL" },
                ...zones.map((z) => ({ value: z, label: z })),
              ]}
              disabled={loading}
            />
          </div>
          <div className="col-span-3">
            <SelectInput
              label="Branch"
              value={branch}
              onChange={setBranch}
              options={[{ value: "", label: "ALL" }, ...branches]}
              disabled={!zone || loading}
            />
          </div>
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
              disabled={loading}
            />
          </div>
        </div>

        {/* Report Results */}
        {showReport && (
          <div>
            {loading ? (
              <Loader />
            ) : reportRows.length === 0 ? (
              <NoData />
            ) : (
              <GenericTable
                columns={branchPaymentRequestApprovalColumnsWithoutActions()}
                data={reportRows}
                enablePagination
                defaultPageSize={20}
                enableExport
                exportConfig={{
                  csv: true,
                  excel: true,
                }}
                exportFileName="Branch_Payment_Request_Approval"
                showSerialNumber
              />
            )}
          </div>
        )}
      </div>

      <ConfirmationModal
        isOpen={confirmModal.isOpen}
        title={confirmModal.title}
        message={confirmModal.message}
        confirmLabel={confirmModal.action === "approve" ? "Approve" : "Reject"}
        cancelLabel="Cancel"
        onConfirm={handleConfirmAction}
        onCancel={() =>
          setConfirmModal({
            isOpen: false,
            title: "",
            message: "",
            action: null,
            requestNo: null,
          })
        }
        confirmColor={
          confirmModal.action === "approve"
            ? "bg-green-600 hover:bg-green-700"
            : "bg-red-600 hover:bg-red-700"
        }
      />
    </DashboardLayout>
  );
}
