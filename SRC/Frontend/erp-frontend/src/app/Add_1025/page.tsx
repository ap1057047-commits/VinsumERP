"use client";

import { useEffect, useState } from "react";
import ActionBar from "@/components/receiveChallan/ActionBar";
import SearchBar from "@/components/receiveChallan/SearchBar";
import ChallanSummary from "@/components/receiveChallan/ChallanSummary";
import { DocketRow } from "@/interfaces/challan";
import PageHeader from "@/components/common/PageHeader";
import DashboardLayout from "@/components/DashboardLayout";
import Loader from "@/components/common/Loader";
import { receiveChallanAPi } from "@/lib/api";
import { useSelector } from "react-redux";
import GenericTable from "@/components/common/GenericTable";
import { docketColumns } from "@/columns/docketColumns";

export default function ReceiveChallanPage() {
  const [rows, setRows] = useState<DocketRow[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [challanNo, setChallanNo] = useState<string>("");
  const [challanSummary, setChallanSummary] = useState<any>({});

  useEffect(() => {
    fetchChallanDockets()
  }, []);

  const branchCode = useSelector((state: any) => state.auth.selectedBranchCode);
  const userCode = useSelector((state: any) => state.auth.user.id);

  const fetchChallanDockets = async () => {
    // Mock data fetching function
    setLoading(true);
    try {
      const result = await receiveChallanAPi.unreceivedChallan(branchCode)
      setRows(result.data || []);
    } catch (error) {
      console.error("Error fetching challan dockets:", error);
      setRows([]);
    } finally {
      setLoading(false);
    }
  }

  const fetchChallanSummary = async () => {
    // Mock data fetching function
    setLoading(true);
    try {
      const result = await receiveChallanAPi.getChallanDetails(challanNo, branchCode, userCode)
      setChallanSummary(result.data || {});
    } catch (error) {
      console.error("Error fetching challan summary:", error);
      setChallanSummary({});
    } finally {
      setLoading(false);
    }
  }


  return (
    <div className="p-2">
      <DashboardLayout>
        <PageHeader title={`Receive Challan: Branch - ${branchCode}`} />

        <ActionBar
          onSubmit={() => alert("Submit (mock)")}
          onReload={() => location.reload()}
        />

        <SearchBar error={error} challanNo={challanNo} onChange={setChallanNo} dataLoading={loading} onSearch={fetchChallanSummary} />

        {loading
          ? <Loader />
          : rows.length > 0
            ? <>
              {Object.keys(challanSummary).length > 0 && <ChallanSummary summary={challanSummary} />}
              <GenericTable<DocketRow>
                columns={docketColumns}
                data={rows}
                enablePagination
                defaultPageSize={10}
              />
            </>
            : null
        }
      </DashboardLayout>
    </div>
  );
}
