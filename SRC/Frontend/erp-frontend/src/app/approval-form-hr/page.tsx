"use client";
import React, { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { approvalAPI } from "@/lib/api";
import { BUTTON_COLOR, BUTTON_HOVER_COLOR, CARD_STYLE } from "@/constants/style.constant";
import { NoData } from "@/components/common/NoData";
import {
  attendanceApprovalColumns,
  attendanceApprovalColumnsWithoutActions,
} from "@/columns/attendanceApprovalColumns";
import { useSelector } from "react-redux";
import { useSnackbar } from "notistack";

export default function ApprovalFormHRPage() {
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [errorFromDate, setErrorFromDate] = useState<string | null>(null);
  const [errorToDate, setErrorToDate] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [loading2, setLoading2] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [pendingApprovals, setPendingApprovals] = useState<any[]>([]);
  const [showTable, setShowTable] = useState(false);
  const user = useSelector((state: any) => state.auth.user.id);
  const { enqueueSnackbar } = useSnackbar();

  useEffect(() => {
    // Fetch pending approvals on component mount
    const fetchPending = async () => {
      try {
        setLoading(true);
        const res = await approvalAPI.getPending();
        setPendingApprovals(res?.data || []);
      } catch {
        setPendingApprovals([]);
      } finally {
        setLoading(false);
      }
    };

    fetchPending();

    const onChanged = () => {
      fetchPending();
    };
    window.addEventListener("approvals:changed", onChanged);
    return () => window.removeEventListener("approvals:changed", onChanged);
  }, []);

  const validate = () => {
    let ok = true;
    setErrorFromDate(null);
    setErrorToDate(null);
    if (!fromDate) {
      setErrorFromDate("From date required");
      ok = false;
    }
    if (!toDate) {
      setErrorToDate("To date required");
      ok = false;
    }
    return ok;
  };

  const onShow = async () => {
    if (!validate()) return;
    setLoading2(true);
    try {
      const res = await approvalAPI.getApprovalReport({
        FromDate: fromDate,
        ToDate: toDate,
      });
      const data = res?.data || [];
      setRows(data);
      setShowTable(true);
    } catch (ex: any) {
      enqueueSnackbar(
        ex?.response?.data?.error || ex?.message || "Failed to fetch approval report",
        { variant: "error" }
      );
      setRows([]);
    } finally {
      setLoading2(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Attendance Regularization Report (HR)" />

        <div>
          <GenericTable
            columns={attendanceApprovalColumns(user, enqueueSnackbar)}
            data={pendingApprovals}
            enablePagination
            defaultPageSize={50}
            showSerialNumber
            loading={loading}
            loadingComponent={<Loader />}
            noDataMessage="No approvals available."
            noDataDescription="There are no approvals to display."  
          />
        </div>

        <div className={`${CARD_STYLE} grid-cols-12`}>
            <div className="col-span-3">
              <DateInput
                label="From Date"
                value={fromDate}
                onChange={setFromDate}
                error={errorFromDate}
                required
              />
            </div>
            <div className="col-span-3">
              <DateInput
                label="To Date"
                value={toDate}
                onChange={setToDate}
                error={errorToDate}
                required
              />
            </div>
            <div className="col-span-3 flex items-center gap-2">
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

        <div>
          {showTable &&  <GenericTable
              columns={attendanceApprovalColumnsWithoutActions}
              data={rows}
              enablePagination
              defaultPageSize={50}
              enableExport
              exportConfig={{
                excel: true,
                csv: true,
                copy: true,
                print: true,
                pdf: true,
              }}
              showSerialNumber
              loading={loading2}
              loadingComponent={<Loader />}
              noDataMessage="No approvals available."
              noDataDescription="There are no approvals to display."    
            />
          }
        </div>
      </div>
    </DashboardLayout>
  );
}
