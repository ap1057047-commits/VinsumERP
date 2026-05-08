"use client";
import React, { useState, useEffect } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { DateInput } from "@/components/common/DateInput";
import { SelectInput } from "@/components/common/SelectInput";
import { TextInput } from "@/components/common/TextInput";
import AutoCompleteInput from "@/components/common/AutoCompleteInput";
import { ActionButton } from "@/components/common/ActionButton";
import { billingReportAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import GenericTable from "@/components/common/GenericTable";
import { billingReceiptColumns } from "@/columns/billingReceiptColumns";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

// use billingReportAPI from src/lib/api

export default function BillingReceiptReportPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [type, setType] = useState("");
  const [searchText, setSearchText] = useState("");
  const [customerSuggestions, setCustomerSuggestions] = useState<string[]>([]);
  const [branchSuggestions, setBranchSuggestions] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [showTable, setShowTable] = useState(false);
  const [errors, setErrors] = useState<Record<string, string>>({});

  useEffect(() => {
    // noop
  }, []);

  const onSearchCustomers = async (q: string) => {
    // kept for compatibility with existing suggestion list usage
    if (!q) {
      setCustomerSuggestions([]);
      return;
    }
    try {
      const resp = await billingReportAPI.searchCustomers(q);
      const data = resp?.data;
      setCustomerSuggestions(Array.isArray(data) ? data : []);
      return Array.isArray(data) ? data : [];
    } catch {
      setCustomerSuggestions([]);
      return [];
    }
  };

  const onSearchBranch = async (q: string) => {
    // kept for compatibility with existing suggestion list usage
    if (!q) {
      setBranchSuggestions([]);
      return [];
    }
    try {
      const resp = await billingReportAPI.searchBranch(q);
      const data = resp?.data;
      setBranchSuggestions(Array.isArray(data) ? data : []);
      return Array.isArray(data) ? data : [];
    } catch {
      setBranchSuggestions([]);
      return [];
    }
  };

  const fetchCustomerSuggestions = async (prefix: string) => {
    if (!prefix) return [];
    try {
      const resp = await billingReportAPI.searchCustomers(prefix);
      const data = resp?.data;
      return Array.isArray(data) ? data : [];
    } catch {
      return [];
    }
  };

  const fetchBranchSuggestions = async (prefix: string) => {
    if (!prefix) return [];
    try {
      const resp = await billingReportAPI.searchBranch(prefix);
      const data = resp?.data;
      return Array.isArray(data) ? data : [];
    } catch {
      return [];
    }
  };

  const validateForm = () => {
    const e: Record<string, string> = {};
    if (!fromDate) e.fromDate = "From Date is required";
    if (!toDate) e.toDate = "To Date is required";
    if (fromDate && toDate) {
      const f = new Date(fromDate);
      const t = new Date(toDate);
      if (f > t) e.toDate = "To Date must be the same or after From Date";
    }
    if (type === "Customer" && !searchText)
      e.searchText = "Please select or enter a customer";
    if (type === "Branch" && !searchText)
      e.searchText = "Please select or enter a branch";
    setErrors(e);
    return Object.keys(e).length === 0;
  };

  const onShow = async () => {
    setLoading(true);
    setShowTable(true);
    setRows([]);
    try {
      const ok = validateForm();
      if (!ok) {
        setLoading(false);
        return;
      }
      const payload = {
        FromDate: fromDate,
        ToDate: toDate,
        Type: type,
        SearchText: searchText,
      };
      const resp = await billingReportAPI.getReport(payload);
      const res = resp?.data;
      if (Array.isArray(res)) {
        setRows(res);
        if (res.length === 0) {
          enqueueSnackbar("No data found for the selected criteria", {
            variant: "info",
          });
        }
      } else {
        setRows([]);
        enqueueSnackbar("No data found", { variant: "info" });
      }
    } catch (ex: any) {
      enqueueSnackbar(
        ex?.response?.data?.message || "Failed to fetch report data",
        { variant: "error" },
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Billing and Receipt Report" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-2 relative">
            <DateInput
              label="From Date"
              value={fromDate}
              onChange={(v) => {
                setFromDate(v);
                setErrors((p) => ({ ...p, fromDate: "" }));
              }}
              required
              disabled={loading}
              error={errors.fromDate || null}
            />
          </div>
          <div className="col-span-2 relative">
            <DateInput
              label="To Date"
              value={toDate}
              onChange={(v) => {
                setToDate(v);
                setErrors((p) => ({ ...p, toDate: "" }));
              }}
              required
              disabled={loading}
              error={errors.toDate || null}
            />
          </div>
          <div className="col-span-2">
            <SelectInput
              label="Type"
              value={type}
              onChange={(v) => {
                setType(v);
                setSearchText("");
              }}
              options={[
                { label: "Summary", value: "ALL" },
                { label: "Customer", value: "Customer" },
                { label: "Branch", value: "Branch" },
              ]}
              disabled={loading}
            />
          </div>

          {type === "Customer" && (
            <div className="col-span-2 relative">
              <label className="text-sm font-medium text-gray-700">
                Customer<span className="ml-1 text-red-500">*</span>
              </label>
              <AutoCompleteInput
                value={searchText}
                onChange={(v) => {
                  setSearchText(v);
                  setErrors((p) => ({ ...p, searchText: "" }));
                }}
                fetchSuggestions={fetchCustomerSuggestions}
                placeholder="Search Customer"
                disabled={loading}
                error={errors.searchText || undefined}
                minChars={1}
              />
            </div>
          )}

          {type === "Branch" && (
            <div className="col-span-2 relative">
              <label className="text-sm font-medium text-gray-700">
                Branch<span className="ml-1 text-red-500">*</span>
              </label>
              <AutoCompleteInput
                value={searchText}
                onChange={(v) => {
                  setSearchText(v);
                  setErrors((p) => ({ ...p, searchText: "" }));
                }}
                fetchSuggestions={fetchBranchSuggestions}
                placeholder="Search Branch"
                disabled={loading}
                error={errors.searchText || undefined}
                minChars={1}
              />
            </div>
          )}

          <div className="col-span-2 flex gap-2 items-center">
            <ActionButton
              label="Show"
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
              onClick={onShow}
              loading={loading}
            />
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={() => {
                window.location.reload();
              }}
              loading={loading}
            />
          </div>
        </div>

        {showTable && (
          <>
            {loading ? (
              <Loader />
            ) : rows.length === 0 ? (
              <NoData
                message="No results found"
                description="Try adjusting your filters or date range."
              />
            ) : (
              <div className="overflow-auto">
                <GenericTable
                  columns={billingReceiptColumns}
                  data={rows}
                  enablePagination
                  defaultPageSize={10}
                  enableExport
                  exportConfig={{
                    excel: true,
                    copy: true,
                    csv: true,
                  }}
                  showSerialNumber
                  globalSearchKeys={billingReceiptColumns.map(
                    (col) => col.key as string,
                  )}
                />
              </div>
            )}
          </>
        )}
      </div>
    </DashboardLayout>
  );
}
