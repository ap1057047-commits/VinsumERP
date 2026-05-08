"use client";
import React, { useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { billingReportAPI } from "@/lib/api";
import { TextAreaInput } from "@/components/common/TextAreaInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import { TableColumn } from "@/interfaces/table";
import Loader from "@/components/common/Loader";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

export default function BillCooperFormatPage() {
  const [invoiceText, setInvoiceText] = useState("");
  const [rows, setRows] = useState<any[]>([]);
  const [columns, setColumns] = useState<TableColumn<any>[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");
  const [showTable, setShowTable] = useState(false);

  const parseNumbers = (text: string) => {
    const m = text.match(/\d+/g);
    return m ? Array.from(new Set(m.map((v) => Number(v)))) : [];
  };

  const onShow = async () => {
    setMessage("");
    const nums = parseNumbers(invoiceText);
    if (nums.length === 0) {
      setMessage("Enter at least one invoice/group number.");
      return;
    }
    setShowTable(true);
    setLoading(true);
    try {
      const resp = await billingReportAPI.getCooperBillDetail(nums);
      const data = resp?.data;
      const rowsData = Array.isArray(data) ? data : [];
      setRows(rowsData);
      if (rowsData.length > 0) {
        const keys = Object.keys(rowsData[0]);
        const cols: TableColumn<any>[] = keys.map((k) => ({
          key: k as any,
          header: k.replace(/_/g, " "),
        }));
        setColumns(cols);
      } else {
        setColumns([]);
      }
    } catch (ex: any) {
      const msg = ex?.response?.data?.error || ex?.message || String(ex);
      setMessage(msg);
      setRows([]);
      setColumns([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Cooper Bill Detail" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-12">
            <TextAreaInput
              label="Invoice No. (comma or newline separated)"
              value={invoiceText}
              onChange={setInvoiceText}
              rows={3}
              placeholder="e.g. 1718000123, 1799001234"
              className="mt-1"
              required
              error={message || null}
              disabled={loading}
            />
          </div>

          <div className="col-span-6 flex gap-2">
            <ActionButton
              label={loading ? "Loading..." : "Show"}
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
              onClick={onShow}
              disabled={loading}
            />
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={() => window.location.reload()}
              disabled={loading}
            />
          </div>
        </div>

        <div style={{ overflow: "auto", maxHeight: "60vh" }}>
          {showTable && (
            <GenericTable
              columns={columns}
              data={rows}
              enablePagination
              defaultPageSize={20}
              enableExport
              exportConfig={{
                excel: true,
                copy: true,
              }}
              showSerialNumber
              globalSearchKeys={columns.map((c) => c.key as any)}
              loading={loading}
              loadingComponent={<Loader />}
              noDataMessage="No data to display"
              noDataDescription="Try different invoice numbers"
            />
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}
