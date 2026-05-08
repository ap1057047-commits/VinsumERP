"use client";
import React, { useEffect, useMemo, useState } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import GenericTable from "@/components/common/GenericTable";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import api, { accountDetailAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import { SelectInput } from "@/components/common/SelectInput";

export default function AccountDetailReportPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [date, setDate] = useState("");
  const [banks, setBanks] = useState<{ label: string; value: string }[]>([]);
  const [bankCode, setBankCode] = useState("");
  const [accounts, setAccounts] = useState<string[]>([]);
  const [bankAccount, setBankAccount] = useState("");
  const [reportTypes, setReportTypes] = useState<
    { label: string; value: string }[]
  >([]);
  const [reportType, setReportType] = useState("");
  const [errors, setErrors] = useState<any>({});
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [showTable, setShowTable] = useState(false);

  useEffect(() => {
    // load banks
    accountDetailAPI
      .getBanks()
      .then((r) => setBanks(r.data ?? []))
      .catch(() => setBanks([]));
  }, []);

  useEffect(() => {
    if (!bankCode) {
      setAccounts([]);
      setReportTypes([]);
      return;
    }
    accountDetailAPI
      .getAccounts(bankCode)
      .then((r) => setAccounts(r.data ?? []))
      .catch(() => setAccounts([]));
    accountDetailAPI
      .getReportTypes(bankCode)
      .then((r) => setReportTypes(r.data ?? []))
      .catch(() => setReportTypes([]));
  }, [bankCode]);

  const onShow = async () => {
    const e: any = {};
    if (!date) e.date = "Please select date";
    if (!bankAccount) e.bankAccount = "Please select account";
    if (!reportType) e.reportType = "Please select report type";
    setErrors(e);
    if (Object.keys(e).length) return;

    setLoading(true);
    setShowTable(true);
    try {
      const resp = await accountDetailAPI.getData({
        date,
        bankAccount,
        reportType,
      });
      const data = resp.data?.rows ?? resp.data ?? [];
      setRows(data);
      if (data.length === 0) {
        enqueueSnackbar("No data found for the selected criteria", {
          variant: "info",
        });
      }
    } catch (err: any) {
      setRows([]);
      enqueueSnackbar(err?.response?.data?.message || "Failed to fetch data", {
        variant: "error",
      });
    } finally {
      setLoading(false);
    }
  };

  const onReload = () => {
    setDate("");
    setBankCode("");
    setBankAccount("");
    setReportType("");
    setErrors({});
    setRows([]);
    setShowTable(false);
  };

  const columns = useMemo(() => {
    if (!rows || rows.length === 0) return [];
    const keys = Object.keys(rows[0]);
    const legacyHeaders: Record<string, string> = {
      PAY_TYPE:
        "Transaction type (Within Bank(WIB)/ NEFT(NFT)/ RTGS(RTG)/ IMPS(IFC))",
      BANK_ACCOUNT_NO: "Debit Account no Should be exactly 12 digit",
      VENDOR_NAME: "Beneficiary Name (Max length 32 character)",
      VENDOR_ACCOUNT:
        "Beneficiary Account No (Max length for other bank 34 char)",
      IFSC_CODE: "IFSC (Always 11 character)",
      AMT: "Amount",
      VOUCHER: "Remarks for Client",
      NARRATION: "Remarks for Beneficiary",
      VENDOR_EMAIL: "Beneficiary Email",
      VENDOR_MOBILE: "Beneficiary Mobile",
      APPROVED_BY: "Beneficiary APPROVED BY",
    };
    // enforce legacy column order as in the old web form header
    const legacyOrder = [
      "PAY_TYPE",
      "BANK_ACCOUNT_NO",
      "VENDOR_NAME",
      "VENDOR_ACCOUNT",
      "IFSC_CODE",
      "AMT",
      "VOUCHER",
      "NARRATION",
      "VENDOR_EMAIL",
      "VENDOR_MOBILE",
      "APPROVED_BY",
    ];

    const orderedKeys: string[] = [];
    legacyOrder.forEach((k) => {
      if (keys.includes(k)) orderedKeys.push(k);
    });
    // append any other columns that might be present
    keys.forEach((k) => {
      if (!orderedKeys.includes(k)) orderedKeys.push(k);
    });

    return orderedKeys.map((k) => ({
      key: k,
      header: legacyHeaders[k] ?? k.replace(/_/g, " "),
      sortable: true,
    }));
  }, [rows]);

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Account Detail Report" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-3">
            <DateInput
              label="Date"
              value={date}
              onChange={setDate}
              error={errors.date}
            />
          </div>

          <div className="col-span-3">
            <SelectInput
              label="Bank Name"
              value={bankCode}
              options={[{ label: "Select", value: "" }, ...banks]}
              onChange={setBankCode}
            />
          </div>

          <div className="col-span-2">
            <SelectInput
              label="Account"
              value={bankAccount}
              options={[
                { label: "Select", value: "" },
                ...accounts.map((a) => ({ label: a, value: a })),
              ]}
              onChange={setBankAccount}
              error={errors.bankAccount}
            />
          </div>

          <div className="col-span-2">
            <SelectInput
              label="Report Type"
              value={reportType}
              options={[{ label: "Select", value: "" }, ...reportTypes]}
              onChange={setReportType}
              error={errors.reportType}
            />
          </div>

          <div className="col-span-2 flex justify-center gap-3">
            <ActionButton
              label={loading ? "Loading..." : "Show"}
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
              onClick={onShow}
              loading={loading}
              disabled={loading}
            />
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={onReload}
            />
          </div>
        </div>

        {showTable && (
          <div>
            {loading ? (
              <Loader />
            ) : rows.length === 0 ? (
              <NoData
                message="No results found"
                description="Click Show to load data."
              />
            ) : (
              <GenericTable
                columns={columns}
                data={rows}
                enableGlobalSearch
                enablePagination
                defaultPageSize={20}
                pageSizeOptions={[10, 20, 50]}
                enableExport
                exportConfig={{
                  csv: true,
                  excel: true,
                  pdf: true,
                  print: true,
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
