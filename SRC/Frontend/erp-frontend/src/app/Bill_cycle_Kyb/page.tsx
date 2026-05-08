"use client";

import { useEffect, useState } from "react";
import FilterBarKYB from "@/components/billCycleKyb/FilterBarKyb";
import { BillCycleKybRow } from "@/interfaces/billCycleKyb";
import PageHeader from "@/components/common/PageHeader";
import DashboardLayout from "@/components/DashboardLayout";
import { billCycleKybColumns } from "@/columns/billCycleKybColumns";
import GenericTable from "@/components/common/GenericTable";
import { billCycleKybApi } from "@/lib/api";
import Loader from "@/components/common/Loader";
import { useSelector } from "react-redux";
import { enqueueSnackbar } from "notistack";

export default function BillCycleKYBPage() {
  const [rows, setRows] = useState<BillCycleKybRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);

  useEffect(() => {}, []);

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

  const branchCode = useSelector((state: any) => state.auth.selectedBranchCode);

  const fetchBillCycleKYB = async (
    fromDate: string,
    toDate: string,
    zone: string,
    exportToExcel: boolean = false,
  ) => {
    try {
      setLoading(true);
      const dataObj = {
        fromDate,
        toDate,
        zone,
        userBranch: branchCode,
        ...(exportToExcel && { exportToExcel }),
      };
      const result = (await billCycleKybApi.generateKybReport(dataObj)).data;
      if (exportToExcel) {
        downloadFile(result, "BillCycleKYBReport.xls");
        enqueueSnackbar("Report exported successfully", { variant: "success" });
        return;
      }
      setRows(result.data || []);
      setShowTable(true);
      if (!result.data || result.data.length === 0) {
        enqueueSnackbar("No data found for the selected criteria", {
          variant: "info",
        });
      }
      return result;
    } catch (error: any) {
      console.error("Failed to fetch Bill Cycle KYB:", error);
      setRows([]);
      setShowTable(true);
      return [];
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Bill Cycle Report" />

        <FilterBarKYB
          dataLoading={loading}
          onShow={(fromDate: string, toDate: string, zone: string) =>
            fetchBillCycleKYB(fromDate, toDate, zone)
          }
          onExcel={(
            fromDate: string,
            toDate: string,
            zone: string,
            exportToExcel: boolean,
          ) => fetchBillCycleKYB(fromDate, toDate, zone, exportToExcel)}
        />

        {showTable && (
          <GenericTable<BillCycleKybRow>
            columns={billCycleKybColumns}
            data={rows}
            enablePagination
            defaultPageSize={10}
            loading={loading}
            loadingComponent={<Loader />}
            noDataMessage="No Data Found"
            noDataDescription="Try adjusting your filters or date range."
          />
        )}
      </div>
    </DashboardLayout>
  );
}
