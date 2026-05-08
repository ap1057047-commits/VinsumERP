"use client";

import { useEffect, useState } from "react";
import { SubLedger } from "@/interfaces/subLedger";
import ActionBar from "@/components/subLedger/ActionBar";
import PageHeader from "@/components/common/PageHeader";
import { subLedgerColumns } from "@/columns/subLedgerColumns";
import GenericTable from "@/components/common/GenericTable";
import { subLedgerAPI } from "@/lib/api";
import DashboardLayout from "@/components/DashboardLayout";
import Loader from "@/components/common/Loader";
import { useSelector } from "react-redux";
import { useSnackbar } from "notistack";

export default function Add_5002() {
  const [rows, setRows] = useState<SubLedger[]>([]);
  const [loading, setLoading] = useState(false);
  const { enqueueSnackbar } = useSnackbar();

  const user = useSelector((state: any) => state.auth.user.id);
  useEffect(() => {
    fetchList();
  }, []);

  const fetchList = async () => {
    setLoading(true);
    try {
      const res = await subLedgerAPI.list();
      const data = res?.data || [];
      const mapped = (data || []).map((it: any) => ({
        ...it,
        SUB_LEDGER_ID: it.suB_LEDGER_ID,
        SUB_LEDGER_TYPE: it.suB_LEDGER_TYPE,
        SUB_LEDGER_TYPE_DESC: it.suB_LEDGER_TYPE_DESC,
        STATUS: it.status,
        UPDATE_BY: it.updatE_BY,
        Update_Date: it.update_Date,

        originalType: it.suB_LEDGER_TYPE,
        originalTypeDesc: it.suB_LEDGER_TYPE_DESC,
        originalStatus: it.status,
      }));
      setRows(mapped);
    } catch (e) {
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  const addRow = () => {
    setRows((prev) => [
      ...prev,
      {
        SUB_LEDGER_TYPE: "",
        SUB_LEDGER_TYPE_DESC: "",
        STATUS: "",
        originalType: "",
        originalTypeDesc: "",
        originalStatus: "",
      },
    ]);
  };

  const submit = async () => {
    // collect only added or modified rows
    const toSave: any[] = [];
    for (const r of rows) {
      const isNew = !r.SUB_LEDGER_ID;
      const hasAny =
        (r.SUB_LEDGER_TYPE || r.SUB_LEDGER_TYPE_DESC || r.STATUS) &&
        (r.SUB_LEDGER_TYPE || r.SUB_LEDGER_TYPE_DESC || r.STATUS)
          .toString()
          .trim() !== "";

      if (isNew) {
        if (hasAny) {
          // validate
          if (!r.SUB_LEDGER_TYPE) {
            enqueueSnackbar("Validation: Ledger Type Required!", { variant: "warning" });
            return;
          }
          if (!r.SUB_LEDGER_TYPE_DESC) {
            enqueueSnackbar("Validation: Ledger Description Required!", { variant: "warning" });
            return;
          }
          if (!r.STATUS) {
            enqueueSnackbar("Validation: Status Required!", { variant: "warning" });
            return;
          }

          toSave.push({
            SUB_LEDGER_ID: "",
            SUB_LEDGER_TYPE: r.SUB_LEDGER_TYPE,
            SUB_LEDGER_TYPE_DESC: r.SUB_LEDGER_TYPE_DESC,
            STATUS: r.STATUS,
          });
        }
      } else {
        // existing - check if any field changed vs originals
        const changed =
          (r.SUB_LEDGER_TYPE || "") !== (r.originalType || "") ||
          (r.SUB_LEDGER_TYPE_DESC || "") !== (r.originalTypeDesc || "") ||
          (r.STATUS || "") !== (r.originalStatus || "");

        if (changed) {
          // validate
          if (!r.SUB_LEDGER_TYPE) {
            enqueueSnackbar("Validation: Ledger Type Required!", { variant: "warning" });
            return;
          }
          if (!r.SUB_LEDGER_TYPE_DESC) {
            enqueueSnackbar("Validation: Ledger Description Required!", { variant: "warning" });
            return;
          }
          if (!r.STATUS) {
            enqueueSnackbar("Validation: Status Required!", { variant: "warning" });
            return;
          }

          toSave.push({
            SUB_LEDGER_ID: r.SUB_LEDGER_ID ? String(r.SUB_LEDGER_ID) : "",
            SUB_LEDGER_TYPE: r.SUB_LEDGER_TYPE,
            SUB_LEDGER_TYPE_DESC: r.SUB_LEDGER_TYPE_DESC,
            STATUS: r.STATUS,
          });
        }
      }
    }

    if (toSave.length === 0) {
      enqueueSnackbar("No changes to save", { variant: "info" });
      return;
    }

    setLoading(true);
    try {
      const res = await subLedgerAPI.save({ items: toSave, user });
      const inserted = res?.data?.Inserted ?? res?.data?.inserted ?? 0;
      const updated = res?.data?.Updated ?? res?.data?.updated ?? 0;
      enqueueSnackbar(`Success: ${inserted} Added, ${updated} Updated`, { variant: "success" });
      // refresh list
      await fetchList();
    } catch (err: any) {
      enqueueSnackbar(`Error: ${err?.message || "Save failed"}`, { variant: "error" });
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="SubLedger Type" />

        <ActionBar onAdd={addRow} onSubmit={submit} loading={loading} />

        {loading ? (
          <Loader />
        ) : (
          <GenericTable<SubLedger>
            columns={subLedgerColumns(rows, setRows)}
            data={rows}
            showSerialNumber
            enablePagination={false}
            enableExport={false}
          />
        )}
      </div>
    </DashboardLayout>
  );
}
