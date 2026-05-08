"use client";

import { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import FilterBar from "@/components/brnConnectivity/FilterBar";
import { brnConnectivityAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import GenericTable from "@/components/common/GenericTable";
import { TableColumn } from "@/interfaces/table";

export default function BrnConnectivityDataPage() {
  const [zones, setZones] = useState<string[]>([]);
  const [originBranches, setOriginBranches] = useState<string[]>([]);
  const [destBranches, setDestBranches] = useState<string[]>([]);

  const [rows, setRows] = useState<any[]>([]);
  const [columns, setColumns] = useState<TableColumn<any>[]>([]);
  const [loading, setLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);

  useEffect(() => {
    // load zones
    (async () => {
      try {
        const res = await brnConnectivityAPI.getZones("CRPRT", "DEL");
        setZones(res.data || []);
      } catch (e) {
        console.error(e);
      }
    })();
  }, []);

  const loadOriginBranches = async (zone: string) => {
    if (!zone) {
      setOriginBranches([]);
      return;
    }
    try {
      const res = await brnConnectivityAPI.getOriginBranchesByZone(zone);
      setOriginBranches(res.data || []);
    } catch (e) {
      console.error(e);
    }
  };

  const loadDestBranches = async (zone: string) => {
    if (!zone) {
      setDestBranches([]);
      return;
    }
    try {
      const res = await brnConnectivityAPI.getDestinationBranchesByZone(zone);
      setDestBranches(res.data || []);
    } catch (e) {
      console.error(e);
    }
  };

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

  const fetchReport = async (
    fromDate: string,
    toDate: string,
    oZone?: string,
    dZone?: string,
    oBranches?: string[],
    dBranches?: string[],
    exportToExcel: boolean = false,
  ) => {
    try {
      setShowTable(true);
      setLoading(true);
      const payload = {
        fromDate,
        toDate,
        oZone,
        dZone,
        oBranches,
        dBranches,
        exportToExcel,
      };
      const res = await brnConnectivityAPI.getBrnConnectivityReport(
        payload as any,
      );
      if (exportToExcel) {
        downloadFile(res.data, "BrnConnectivityReport.xls");
        return;
      }
      const data = res.data || [];
      setRows(data);
      if (data.length > 0) {
        const keys = Object.keys(data[0]);
        const cols: TableColumn<any>[] = keys.map((k) => ({
          key: k as any,
          header: k.replace(/_/g, " "),
        }));
        setColumns(cols);
      } else {
        setColumns([]);
      }
    } catch (e) {
      console.error(e);
      setRows([]);
      setColumns([]);
    } finally {
      setLoading(false);
    }
  };

  const handleReload = () => {
    window.location.reload();
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Branch Connectivity Data" />

        <FilterBar
          dataLoading={loading}
          zones={zones}
          originBranches={originBranches}
          destBranches={destBranches}
          onZoneChange={loadOriginBranches}
          onZoneChangeDest={loadDestBranches}
          onShow={(
            fromDate,
            toDate,
            oZone,
            dZone,
            oBranches,
            dBranches,
            exportToExcel,
          ) =>
            fetchReport(
              fromDate,
              toDate,
              oZone,
              dZone,
              oBranches,
              dBranches,
              exportToExcel,
            )
          }
          onReload={handleReload}
        />

        {showTable && (
          <GenericTable
            columns={columns}
            data={rows}
            enablePagination
            defaultPageSize={10}
            enableExport
            enableGlobalSearch
            exportConfig={{
              csv: true,
              excel: true,
              pdf: true,
              copy: true,
              print: true,
            }}
            showSerialNumber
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
