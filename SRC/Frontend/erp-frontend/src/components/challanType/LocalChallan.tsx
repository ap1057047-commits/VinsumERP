"use client";

import { useEffect, useState } from "react";
import ActionBar from "@/components/challanType/localChallan/ActionBar";
import ChallanForm from "@/components/challanType/localChallan/ChallanForm";
import DocketTable from "@/components/challanType/localChallan/DocketTable";
import { fetchLocalDockets } from "@/services/challanApi";
import { LocalDocketRow } from "@/interfaces/challan";
import PageHeader from "@/components/common/PageHeader";

export default function LocalB2BChallanPage() {
  const [rows, setRows] = useState<LocalDocketRow[]>([]);

  useEffect(() => {
    fetchLocalDockets().then(setRows);
  }, []);

  return (
    <div className="p-2">
      <PageHeader title="Local B2B Challan: Branch - GGCO" />

      <ActionBar
        onSubmit={() => alert("Submit (mock)")}
        onReload={() => location.reload()}
      />

      <ChallanForm />

      <DocketTable rows={rows} />
    </div>
  );
}
