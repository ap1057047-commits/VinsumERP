"use client";

import { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import { brnDaysWiseConnectivityAPI } from "@/lib/api";
import {
  brnDaysWiseConnectivityColumns,
  BrnDaysWiseConnectivityRow,
} from "@/columns/brnDaysWiseConnectivityColumns";

export default function BrnDaysWiseConnectivityPage() {
  const [rows, setRows] = useState<BrnDaysWiseConnectivityRow[]>([]);
  const [loading, setLoading] = useState(false);

  const fetchData = async () => {
    try {
      setLoading(true);
      const res = await brnDaysWiseConnectivityAPI.getData();
      const data = res.data || [];
      setRows(data);
    } catch (err) {
      console.error("Failed to fetch brn days wise connectivity:", err);
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Branch Day Wise Connectivity" />

        {loading ? (
          <Loader />
        ) : rows.length === 0 ? (
          <NoData message="No data" description="No records found." />
        ) : (
          <GenericTable<BrnDaysWiseConnectivityRow>
            columns={brnDaysWiseConnectivityColumns}
            data={rows}
            enablePagination={true}
            enableExport
            exportConfig={{
              excel: true,
              csv: true,
              pdf: true,
              print: true,
              copy: true,
            }}
            enableGlobalSearch
            showSerialNumber
          />
        )}
      </div>
    </DashboardLayout>
  );
}
