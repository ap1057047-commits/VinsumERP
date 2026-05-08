"use client";

import { useEffect, useState } from "react";
import ActionBar from "@/components/challanType/emptyChallan/ActionBar";
import EmptyChallanForm from "@/components/challanType/emptyChallan/EmptyChallanForm";
import PageHeader from "@/components/common/PageHeader";
import { useSelector } from "react-redux";
import { commonAPI } from "@/lib/api";

export default function EmptyChallanPage() {
  const [vehicles, setVehicles] = useState<{ vehicleNo: string }[]>([]);
  const [branches, setBranches] = useState<string[]>([]);

  useEffect(() => {
    fetchVehicles("all");
    fetchBranches();
  }, []);

  const selectedBranch = useSelector((state: any) => state.auth.selectedBranch);

  const fetchVehicles = async (q: string) =>{
    try{
      const result = await commonAPI.getVehicles(q);
      setVehicles(result.data || []);
    }catch(error){
      console.error("Failed to fetch vehicles:", error);
      setVehicles([]);
    }
  }

  const fetchBranches = async () =>{
    try{
      const result = await commonAPI.getBranches(selectedBranch);
      setBranches(result.data || []);
    }catch(error){
      console.error("Failed to fetch branches:", error);
      setBranches([]);
    }
  }

  return (
    <div className="p-2">
      <PageHeader title="Empty Vehicle Challan Create" />

      <div className="border border-red-700 p-2 mb-2 flex justify-end">
        <ActionBar
          onSubmit={() => alert("Submit (mock)")}
          onReload={() => location.reload()}
        />
      </div>

      <EmptyChallanForm
        vehicles={vehicles}
        branches={branches}
      />
    </div>
  );
}
