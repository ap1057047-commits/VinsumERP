"use client";

import { useEffect, useState } from "react";
import FilterBar from "@/components/awb/FilterBar";
import { AWBDocket } from "@/interfaces/awb";
import PageHeader from "@/components/common/PageHeader";
import DashboardLayout from "@/components/DashboardLayout";
import GenericTable from "@/components/common/GenericTable";
import { awbDocketColumns } from "@/columns/awbDocketColumns";
import { awbDocketAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";

export default function AWBDocketReportPage() {
  const [rows, setRows] = useState<AWBDocket[]>([]);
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


  const fetchAWBDockets = async (fromDate: string, toDate: string, branch: string, exportToExcel: boolean = false) => {
    try {
      setLoading(true);
      const dataObj = { fromDate, toDate, branch, ...(exportToExcel && { exportToExcel }) };
      const result = (await awbDocketAPI.generateReport(dataObj)).data;
      if (exportToExcel) {
        downloadFile(result, "AWBwiseDocketReport.xls");
        return;
      }
      setRows(result.data || []);
      setShowTable(true);
      return result;
    } catch (error) {
      console.error("Failed to fetch AWB Dockets:", error);
      setRows([]);
      return [];
    }
    finally {
      setLoading(false);
    }
  }

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="AWB wise Docket Report" />
        <FilterBar
          dataLoading={loading}
          onShow={(fromDate: string, toDate: string, branchCode: string) =>
            fetchAWBDockets(fromDate, toDate, branchCode)
          }
          onExcel={(fromDate: string, toDate: string, branchCode: string, exportToExcel: boolean) =>
            fetchAWBDockets(fromDate, toDate, branchCode, exportToExcel)
          }
        />

        {showTable && (
          <GenericTable<AWBDocket>
            columns={awbDocketColumns}
            data={rows}
            enablePagination={true}
            defaultPageSize={10}
            showSerialNumber={true}
            loading={loading}
            loadingComponent={<Loader />}
            noDataMessage="No AWB Dockets found"
            noDataDescription="No AWB Dockets found for the selected date range."
          />
        )}
      </div>

    </DashboardLayout >
  );
}
