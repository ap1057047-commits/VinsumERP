"use client";

import { useState } from "react";
import PageHeader from "@/components/common/PageHeader";
import BillSearchForm from "@/components/billEnquiry/BillSearchBar";
import { BillRow } from "@/interfaces/bill";
import { billEnquiryAPI } from "@/lib/api";
import DashboardLayout from "@/components/DashboardLayout";
import { billColumns } from "@/columns/billColumns";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";

export default function BillEnquiryPage() {
  const [billNo, setBillNo] = useState("");
  const [rows, setRows] = useState<BillRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [showTable, setShowTable] = useState(false);

  const search = async () => {
    if (!billNo) {
      setError("Please enter a bill number");
      return;
    }

    setError(null);

    try {
      setLoading(true);
      const result = await billEnquiryAPI.getBillEnquiryDetails(billNo);
      setRows(result.data || []);
      setShowTable(true);
    } catch (error) {
      console.error("Failed to fetch Bill Enquiry:", error);
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-4">
        <PageHeader title="Bill Enquiry" />

        <BillSearchForm
          dataLoading={loading}
          billNo={billNo}
          onChange={setBillNo}
          onSearch={search}
          onClear={() => {
            setBillNo("");
            setRows([]);
          }}
          error={error}
        />

        {showTable && (
          <GenericTable<BillRow>
            columns={billColumns}
            data={rows}
            pageSizeOptions={[10, 20, 50, 100]}
            defaultPageSize={10}
            enableGlobalSearch
            globalSearchPlaceholder="Search bills..."
            globalSearchKeys={billColumns.map((col) => col.key)}
            enableExport
            exportFileName="Bill_Enquiry_Report"
            exportConfig={{
              copy: true,
              csv: true,
              excel: true,
              pdf: true,
              print: true,
            }}
            loading={loading}
            loadingComponent={<Loader />}
            noDataMessage="No data found"
            noDataDescription="Please enter a bill number and click Search."
          />
        )}
      </div>
    </DashboardLayout>
  );
}
