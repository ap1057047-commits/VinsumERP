"use client";

import { useEffect, useState } from "react";
import FilterBar from "@/components/billCycle/FilterBar";
import { BillCycleRow } from "@/interfaces/billCycle";
import PageHeader from "@/components/common/PageHeader";
import DashboardLayout from "@/components/DashboardLayout";
import { billCycleColumns } from "@/columns/billCycleColumns";
import GenericTable from "@/components/common/GenericTable";
import { billCycleAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";

export default function BillCycleReportPage() {
  const [rows, setRows] = useState<BillCycleRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);

  useEffect(() => {
    // fetchAWBDockets().then(setRows);
  }, []);

  function downloadFile(blob: Blob, filename: string) {
    const url = window.URL.createObjectURL(blob);

    const a = document.createElement("a");
    a.href = url;
    a.download = filename;
    document.body.appendChild(a);
    a.click();

    a.remove();
    window.URL.revokeObjectURL(url);
  }


  const fetchBillCycle = async (fromDate: string, toDate: string, exportToExcel: boolean = false) => {
    try {
      setLoading(true);
      const dataObj = { fromDate, toDate, ...(exportToExcel && { exportToExcel }) };
      const result = (await billCycleAPI.generateReport(dataObj)).data;
      if (exportToExcel) {
        downloadFile(result, "BillCycleReport.xls");
        return;
      }
      setRows(result.data || []);
      setShowTable(true);
      return result;
    } catch (error) {
      console.error("Failed to fetch Bill Cycle:", error);
      setRows([]);
      setShowTable(false);
      return [];
    }
    finally {
      setLoading(false);
    }
  }

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Bill Cycle Report" />

        <FilterBar
          dataLoading={loading}
          onShow={(fromDate: string, toDate: string) => fetchBillCycle(fromDate, toDate)}
          onExcel={(fromDate: string, toDate: string, exportToExcel: boolean) => fetchBillCycle(fromDate, toDate, exportToExcel)}
        />

        {
          showTable && <GenericTable<BillCycleRow>
                columns={billCycleColumns}
                data={rows}
                enablePagination
                defaultPageSize={10}
                loading={loading}
                loadingComponent={<Loader />}
                noDataMessage="No Data Found"
                noDataDescription="Try adjusting your filters or date range."
              />
        }
      </div>
    </DashboardLayout>
  );
}
