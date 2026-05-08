"use client";

import { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import GenericTable from "@/components/common/GenericTable";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";

import { bookingDetailsAPI } from "@/lib/api";
import { bookingDetailsColumns } from "@/columns/bookingDetailsColumn";
import { BookingDetailsRow } from "@/interfaces/bookingDetails";

export default function BookingDetailsPage() {
  const [rows, setRows] = useState<BookingDetailsRow[]>([]);
  const [loading, setLoading] = useState(false);

  const fetchBookingDetails = async () => {
    try {
      setLoading(true);
      const res = await bookingDetailsAPI.getSummary();
      setRows(res.data || []);
    } catch (err) {
      console.error("Failed to fetch booking details", err);
      setRows([]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchBookingDetails();
  }, []);

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Booking in Last 3 Days" />

        <GenericTable<BookingDetailsRow>
          columns={bookingDetailsColumns}
          data={rows}
          enablePagination
          defaultPageSize={20}
          enableGlobalSearch
          enableExport
          exportConfig={{
            excel: true,
          }}
          exportFileName="Booking_Details_Last_3_Days"
          showSerialNumber
          loading={loading}
          loadingComponent={<Loader />}
          noDataMessage="No data found"
          noDataDescription="No booking records available for the selected period."
        />
      </div>
    </DashboardLayout>
  );
}
