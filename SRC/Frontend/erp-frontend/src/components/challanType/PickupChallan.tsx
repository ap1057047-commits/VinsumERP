"use client";

import { useEffect, useState } from "react";
import ActionBar from "@/components/challanType/pickupChallan/ActionBar";
import PickupForm from "@/components/challanType/pickupChallan/PickupForm";
import DocketTable from "@/components/challanType/pickupChallan/DocketTable";
import { fetchPickupDockets } from "@/services/challanApi";
import { PickupDocket } from "@/interfaces/challan";
import PageHeader from "@/components/common/PageHeader";

export default function PickupChallanPage() {
  const [rows, setRows] = useState<PickupDocket[]>([]);

  useEffect(() => {
    fetchPickupDockets().then(setRows);
  }, []);

  return (
    <div className="p-2">
      <PageHeader title="Pick-Up Challan: Branch - GGCO" />
      <ActionBar />
      <PickupForm />
      <DocketTable rows={rows} />
    </div>
  );
}
