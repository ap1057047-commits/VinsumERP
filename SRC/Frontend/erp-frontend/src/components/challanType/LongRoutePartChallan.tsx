"use client";

import { useEffect, useState } from "react";
import ActionButtons from "@/components/challanType/longRoutePartChallan/ActionBar";
import PartChallanForm from "@/components/challanType/longRoutePartChallan/PartChallanForm";
import DocketGrid from "@/components/challanType/longRoutePartChallan/DocketGrid";
import { fetchPartDockets } from "@/services/challanApi";
import { PartDocketRow } from "@/interfaces/challan";
import PageHeader from "@/components/common/PageHeader";

export default function LongRoutePartChallanPage() {
  const [rows, setRows] = useState<PartDocketRow[]>([]);

  useEffect(() => {
    fetchPartDockets().then(setRows);
  }, []);

  return (
    <div className="p-2">
      <PageHeader title="Long Route Part Challan: Branch - GGCO" />
      <ActionButtons />
      <PartChallanForm />
      <DocketGrid rows={rows} />
    </div>
  );
}
