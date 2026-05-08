"use client";

import { useEffect, useState } from "react";
import ActionBar from "@/components/challanType/supplementaryChallan/ActionBar";
import SupplementaryForm from "@/components/challanType/supplementaryChallan/SupplementaryForm";
import DocketTable from "@/components/challanType/supplementaryChallan/DocketTable";
import { fetchSupplementaryDockets } from "@/services/challanApi";
import { SupplementaryDocket } from "@/interfaces/challan";
import PageHeader from "@/components/common/PageHeader";

export default function SupplementaryChallanPage() {
  const [rows, setRows] = useState<SupplementaryDocket[]>([]);

  useEffect(() => {
    fetchSupplementaryDockets().then(setRows);
  }, []);

  return (
    <div className="p-2">
      <PageHeader title="Supplementary Challan: Branch - GGCO" />
      <ActionBar />
      <SupplementaryForm />
      <DocketTable rows={rows} />
    </div>
  );
}
