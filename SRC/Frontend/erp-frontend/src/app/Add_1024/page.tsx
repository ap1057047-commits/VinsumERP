"use client";

import { useEffect, useState } from "react";
import ChallanTypeSelector from "@/components/challan/ChallanTypeSelector";
import EmptyChallanPage from "@/components/challanType/EmptyChallan";
import PickupChallanPage from "@/components/challanType/PickupChallan";
import SupplementaryChallanPage from "@/components/challanType/SupplementaryChallan";
import LocalB2BChallanPage from "@/components/ChallanType/LocalChallan";
import LongRoutePartChallanPage from "@/components/ChallanType/LongRoutePartChallan";
import PageHeader from "@/components/common/PageHeader";
import PendingSupplementaryTable from "@/components/challan/PendingSupplementaryTable";
import DashboardLayout from "@/components/DashboardLayout";
import { challanAPI } from "@/lib/api";
import { useSelector } from "react-redux";

export default function Add_1024() {
  const [pendingSupplementaryRows, setPendingSupplementaryRows] = useState<
    any[]
  >([]);
  const [selectedType, setSelectedType] = useState<string>("");

  useEffect(() => {
    fetchPendingSupplementaryChallans();
  }, []);

  // const branch = JSON.parse(JSON.parse(localStorage.getItem('persist:root') as string).auth);
  const branchCode: string = useSelector(
    (state: any) => state.auth.selectedBranchCode,
  );

  const fetchPendingSupplementaryChallans = async () => {
    try {
      const result = await challanAPI.getPendingChallans(branchCode);
      setPendingSupplementaryRows(result.data || []);
      return result;
    } catch (error) {
      console.error("Failed to fetch Pending Supplementary Challans:", error);
      setPendingSupplementaryRows([]);
      return [];
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Challan Type" />

        <ChallanTypeSelector
          selectedType={selectedType}
          onChange={(val) => {
            // store selected type in state instead of navigating
            setSelectedType(val);
          }}
        />

        {selectedType === "PC" && <PickupChallanPage />}
        {selectedType === "EMPTY" && <EmptyChallanPage />}
        {selectedType === "SC" && <SupplementaryChallanPage />}
        {selectedType === "LC" && <LocalB2BChallanPage />}
        {selectedType === "LRPC" && <LongRoutePartChallanPage />}

        <PendingSupplementaryTable rows={pendingSupplementaryRows} />
      </div>
    </DashboardLayout>
  );
}
