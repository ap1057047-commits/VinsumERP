"use client";

import React, { useEffect, useState } from "react";
import { useSnackbar } from "notistack";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import AutoCompleteInput from "@/components/common/AutoCompleteInput";
import { SelectInput } from "@/components/common/SelectInput";
import { TextInput } from "@/components/common/TextInput";
import { sanitizeNumeric } from "@/lib/validators";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/Uiparts/Loader";
import { branchPaymentRequestAPI } from "@/lib/api";
import { useSelector } from "react-redux";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";

type PaymentRow = {
  Branch: string;
  AccountDescription: string;
  FromDate: string;
  ToDate: string;
  Narration: string;
  VendorName: string;
  Amount: string;
};

export default function BranchPaymentRequestPage() {
  const userCode = useSelector((state: any) => state.auth.user.id);
  const { enqueueSnackbar } = useSnackbar();
  const [branches, setBranches] = useState<any[]>([]);
  const [rows, setRows] = useState<PaymentRow[]>([]);
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    branchPaymentRequestAPI
      .getBranches()
      .then((r) => {
        const data = r.data || [];
        const opts = [{ label: "Select", value: "" }].concat(
          data.map((b: any) => ({
            label: b.TEXT ?? b.text ?? String(b),
            value: b.VAL ?? b.val ?? b.VAL ?? String(b),
          })),
        );
        setBranches(opts);
      })
      .catch(() => setBranches([]));
  }, []);

  const addRow = () => {
    setRows((s) => [
      ...s,
      {
        Branch: "",
        AccountDescription: "",
        FromDate: "",
        ToDate: "",
        Narration: "",
        VendorName: "",
        Amount: "",
      },
    ]);
  };

  const updateCell = (index: number, key: keyof PaymentRow, value: string) => {
    const copy = [...rows];
    copy[index] = { ...copy[index], [key]: value } as PaymentRow;
    setRows(copy);
  };

  const save = async () => {
    const toSave = (rows || []).filter(
      (r) => String(r.Branch || "").trim() !== "",
    );
    if (toSave.length === 0) {
      enqueueSnackbar(
        "No valid rows to save (select Branch in at least one row)",
        { variant: "warning" },
      );
      return;
    }

    // client-side validations mirroring legacy checks
    for (let i = 0; i < toSave.length; i++) {
      const r = toSave[i];
      const idx = i + 1;
      if (!r.AccountDescription || !r.AccountDescription.includes("-")) {
        enqueueSnackbar(
          `Row ${idx}: Please select Account Description from list`,
          { variant: "error" },
        );
        return;
      }
      if (!r.FromDate || String(r.FromDate).trim() === "") {
        enqueueSnackbar(`Row ${idx}: Please enter From date`, {
          variant: "error",
        });
        return;
      }
      if (!r.ToDate || String(r.ToDate).trim() === "") {
        enqueueSnackbar(`Row ${idx}: Please enter To date`, {
          variant: "error",
        });
        return;
      }
      if (!r.Narration || String(r.Narration).trim() === "") {
        enqueueSnackbar(`Row ${idx}: Please enter Narration`, {
          variant: "error",
        });
        return;
      }
      if (!r.VendorName || String(r.VendorName).trim() === "") {
        enqueueSnackbar(`Row ${idx}: Please enter Vendor Name`, {
          variant: "error",
        });
        return;
      }
      if (!r.Amount || isNaN(Number(r.Amount)) || Number(r.Amount) <= 0) {
        enqueueSnackbar(`Row ${idx}: Please enter Amount greater than 0`, {
          variant: "error",
        });
        return;
      }
    }

    setIsSaving(true);
    try {
      const createdBy =
        userCode ||
        localStorage.getItem("usercode") ||
        localStorage.getItem("userCode") ||
        "";
      await branchPaymentRequestAPI.saveRequest({
        Items: toSave,
        CreatedBy: createdBy,
      });
      enqueueSnackbar("Saved successfully", { variant: "success" });
      setRows([]);
    } catch (err: any) {
      const msg = err?.response?.data
        ? JSON.stringify(err.response.data)
        : err.message || "Error";
      enqueueSnackbar(msg, { variant: "error" });
    } finally {
      setIsSaving(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-4">
        <PageHeader title="Branch Payment Request" />
        {isSaving && <Loader />}

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-4 flex items-center gap-2">
            <ActionButton
              label="Add Row"
              color={`${BUTTON_COLOR.ADD} ${BUTTON_HOVER_COLOR.ADD}`}
              onClick={addRow}
            />
            {rows.length > 0 && (
              <ActionButton
                label="Save"
                color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
                onClick={save}
                loading={isSaving}
              />
            )}
          </div>
        </div>

        {rows.length > 0 && (
          <div className="border p-3">
            <GenericTable
              data={rows}
              columns={[
                {
                  key: "Branch" as any,
                  header: "Sr",
                  render: (_v: any, _r: any, i: number = 0) => i + 1,
                },
                {
                  key: "Branch",
                  header: "Branch",
                  render: (v: any, r: any, i: number = 0) => (
                    <SelectInput
                      label=""
                      value={r.Branch || ""}
                      options={branches}
                      onChange={(val: any) =>
                        updateCell(i, "Branch", String(val))
                      }
                    />
                  ),
                },
                {
                  key: "AccountDescription",
                  header: "Account Description",
                  render: (v: any, r: any, i: number = 0) => (
                    <AutoCompleteInput
                      value={r.AccountDescription || ""}
                      onChange={(val) =>
                        updateCell(i, "AccountDescription", val)
                      }
                      fetchSuggestions={async (q) => {
                        const res =
                          await branchPaymentRequestAPI.searchAccounts(q);
                        return Array.isArray(res.data) ? res.data : [];
                      }}
                      minChars={2}
                    />
                  ),
                },
                {
                  key: "FromDate",
                  header: "From Date",
                  render: (v: any, r: any, i: number = 0) => (
                    <DateInput
                      label=""
                      value={r.FromDate || ""}
                      onChange={(v) => updateCell(i, "FromDate", v)}
                    />
                  ),
                },
                {
                  key: "ToDate",
                  header: "To Date",
                  render: (v: any, r: any, i: number = 0) => (
                    <DateInput
                      label=""
                      value={r.ToDate || ""}
                      onChange={(v) => updateCell(i, "ToDate", v)}
                    />
                  ),
                },
                {
                  key: "Narration",
                  header: "Narration",
                  render: (v: any, r: any, i: number = 0) => (
                    <TextInput
                      label=""
                      value={r.Narration || ""}
                      onChange={(v) => updateCell(i, "Narration", v)}
                    />
                  ),
                },
                {
                  key: "VendorName",
                  header: "Vendor",
                  render: (v: any, r: any, i: number = 0) => (
                    <AutoCompleteInput
                      value={r.VendorName || ""}
                      onChange={(v) => updateCell(i, "VendorName", v)}
                      fetchSuggestions={async (q) => {
                        const res =
                          await branchPaymentRequestAPI.searchVendors(q);
                        return Array.isArray(res.data) ? res.data : [];
                      }}
                      minChars={2}
                    />
                  ),
                },
                {
                  key: "Amount",
                  header: "Amount",
                  render: (v: any, r: any, i: number = 0) => (
                    <TextInput
                      label=""
                      value={r.Amount || ""}
                      onChange={(v) =>
                        updateCell(i, "Amount", sanitizeNumeric(v))
                      }
                    />
                  ),
                },
              ]}
              enablePagination={false}
            />
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
