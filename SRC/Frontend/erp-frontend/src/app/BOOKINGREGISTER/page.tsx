"use client";

import { useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import BookingFilter from "@/components/BookingRegister/FilterBar";
import { bookingRegisterAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";
import GenericTable from "@/components/common/GenericTable";
import { TableColumn } from "@/interfaces/table";

export default function BookingRegisterPage() {
  const [rows, setRows] = useState<any[]>([]);
  const [columns, setColumns] = useState<TableColumn<any>[]>([]);
  const [loading, setLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);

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

  const onShow = async (params: any) => {
    try {
      setShowTable(true);
      setLoading(true);
      if (params.reportType === "EXCEL") {
        const res = await bookingRegisterAPI.getBookingRegister({
          ...params,
          reportType: "EXCEL",
        });
        downloadFile(res.data, "BookingRegister.csv");
        setRows([]);
        setColumns([]);
        return;
      }

      const res = await bookingRegisterAPI.getBookingRegister({
        ...params,
        reportType: "SHOW",
      });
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

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Booking Register" />
        <BookingFilter onShow={onShow} loading={loading} />

        {showTable && (
          <GenericTable
            columns={columns}
            data={rows}
            enablePagination
            defaultPageSize={10}
            enableExport
            enableGlobalSearch
            exportConfig={{ excel: true }}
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
