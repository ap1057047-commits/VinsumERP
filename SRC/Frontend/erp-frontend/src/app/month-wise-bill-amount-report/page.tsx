"use client";
import React, { useState } from "react";
import { useSnackbar } from "notistack";
import { SelectInput } from "@/components/common/SelectInput";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import { monthWiseBillAmountAPI } from "@/lib/api";
import {
  BillingReportRow,
  billingReportColumns,
} from "@/columns/billingReportColumns";
import {
  BookingTotalRow,
  bookingTotalColumns,
} from "@/columns/bookingTotalColumns";
import {
  BookingDetailRow,
  bookingDetailColumns,
} from "@/columns/bookingDetailColumns";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import Loader from "@/components/common/Loader";

export default function MonthWiseBillAmountReportPage() {
  const { enqueueSnackbar } = useSnackbar();
  const [reportType, setReportType] = useState("");
  const [month, setMonth] = useState("");
  const [errorReportType, setErrorReportType] = useState<string | null>(null);
  const [errorMonth, setErrorMonth] = useState<string | null>(null);
  const [showTable, setShowTable] = useState(false);

  // Data states for different report types
  const [billingData, setBillingData] = useState<BillingReportRow[]>([]);
  const [bookingTotalData, setBookingTotalData] = useState<BookingTotalRow[]>(
    [],
  );
  const [bookingDetailData, setBookingDetailData] = useState<
    BookingDetailRow[]
  >([]);
  const [unbilledData, setUnbilledData] = useState<any[]>([]);
  const [totalUnbilledData, setTotalUnbilledData] = useState<any[]>([]);

  // Loading state
  const [loading, setLoading] = useState(false);

  const handleShow = async () => {
    setErrorReportType(null);
    setErrorMonth(null);

    if (!reportType) {
      setErrorReportType("Please Select Report Type !");
      return;
    }

    if (!month && (reportType === "BL" || reportType === "BK")) {
      setErrorMonth("Please Select Month Required !");
      return;
    }

    setLoading(true);
    setShowTable(true);

    try {
      if (reportType === "BL") {
        const response = await monthWiseBillAmountAPI.getBillingReport(month);
        setBillingData(response.data);
        if (response.data.length === 0) {
          enqueueSnackbar("No data found !", { variant: "info" });
        }
      } else if (reportType === "BK") {
        const [totalResponse, detailResponse] = await Promise.all([
          monthWiseBillAmountAPI.getBookingReport(month),
          monthWiseBillAmountAPI.getBookingDetailReport(month),
        ]);
        setBookingTotalData(totalResponse.data);
        setBookingDetailData(detailResponse.data);
        if (totalResponse.data.length === 0) {
          enqueueSnackbar("No data found !", { variant: "info" });
        }
      } else if (reportType === "TUBD") {
        const response =
          await monthWiseBillAmountAPI.getUnbilledDeliveredReport();
        setUnbilledData(response.data);
        if (response.data.length === 0) {
          enqueueSnackbar("No data found !", { variant: "info" });
        }
      } else if (reportType === "TUB") {
        const response =
          await monthWiseBillAmountAPI.getTotalUnbilledReport(month);
        setTotalUnbilledData(response.data);
        if (response.data.length === 0) {
          enqueueSnackbar("No data found !", { variant: "info" });
        }
      }
    } catch (error: any) {
      const errorMsg = error.response?.data?.error || "Failed to fetch report";
      enqueueSnackbar(errorMsg, { variant: "error" });
    } finally {
      setLoading(false);
    }
  };

  const handleExport = async () => {
    if (!reportType) {
      setErrorReportType("Please Select Report Type !");
      return;
    }

    try {
      const response = await monthWiseBillAmountAPI.exportReport(
        reportType,
        month,
      );
      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement("a");
      link.href = url;
      link.setAttribute(
        "download",
        `MonthWiseBillReport_${reportType}_${new Date().toLocaleDateString()}.csv`,
      );
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (error: any) {
      enqueueSnackbar("Failed to export report", { variant: "error" });
    }
  };

  const handleReload = () => {
    setReportType("");
    setMonth("");
    setErrorReportType(null);
    setErrorMonth(null);
    setBillingData([]);
    setBookingTotalData([]);
    setBookingDetailData([]);
    setUnbilledData([]);
    setTotalUnbilledData([]);
    setShowTable(false);
  };

  const calculateBillingTotals = () => {
    const totals = {
      BL_AMT_WTHOUT_GST: 0,
      GSTAMT: 0,
      Bill_AMT_WTH_GST: 0,
      CreditNote_Deduction: 0,
      MR_AMOUNT: 0,
      BILLING_AMT: 0,
    };
    billingData.forEach((row) => {
      totals.BL_AMT_WTHOUT_GST += row.BL_AMT_WTHOUT_GST || 0;
      totals.GSTAMT += row.GSTAMT || 0;
      totals.Bill_AMT_WTH_GST += row.Bill_AMT_WTH_GST || 0;
      totals.CreditNote_Deduction += row.CreditNote_Deduction || 0;
      totals.MR_AMOUNT += row.MR_AMOUNT || 0;
      totals.BILLING_AMT += row.BILLING_AMT || 0;
    });
    return totals;
  };

  const calculateBookingTotalSum = () => {
    return bookingTotalData.reduce(
      (sum, row) => sum + (row.Booking_Amount || 0),
      0,
    );
  };

  const generateDynamicColumns = (data: any[]) => {
    if (data.length === 0) return [];

    const columns = Object.keys(data[0]);
    return columns.map((col) => ({
      key: col,
      header: col.replace(/_/g, " "),
      align: "left" as const,
    }));
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Month Wise Billing & Booking (TBB & BOD)" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-4">
            <SelectInput
              label="Report Type"
              value={reportType}
              onChange={(v) => {
                setReportType(v);
                setErrorReportType(null);
              }}
              options={[
                { value: "", label: "Select" },
                { value: "BL", label: "Billing" },
                { value: "BK", label: "Booking" },
                {
                  value: "TUBD",
                  label: "Unbilled-Delivered Not-Recived",
                },
                { value: "TUB", label: "Total_Unbilled Both" },
              ]}
              error={errorReportType}
              disabled={loading}
              required
            />
          </div>

          {(reportType === "BL" ||
            reportType === "BK" ||
            reportType === "TUB") && (
            <div className="col-span-4">
              <DateInput
                label="Select Month"
                value={month}
                onChange={(v) => {
                  setMonth(v);
                  setErrorMonth(null);
                }}
                type="month"
                format="MMM-yyyy"
                required={
                  reportType === "BL" ||
                  reportType === "BK" ||
                  reportType === "TUB"
                }
                error={errorMonth}
                disabled={loading}
              />
            </div>
          )}

          <div className="col-span-4 flex items-center gap-2">
            <ActionButton
              label="Show"
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
              onClick={handleShow}
              disabled={loading}
              loading={loading}
            />
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={handleReload}
              disabled={loading}
            />
          </div>
        </div>

        {showTable &&
          (loading ? (
            <Loader />
          ) : (
            <>
              {/* Billing Report Grid */}
              {reportType === "BL" && billingData.length > 0 && (
                <div className="bg-white shadow-md rounded-lg p-6 mb-6">
                  <h2 className="text-xl font-semibold mb-4">Billing Report</h2>
                  <GenericTable
                    columns={billingReportColumns}
                    data={billingData}
                    enablePagination
                    defaultPageSize={20}
                    enableExport
                    exportConfig={{
                      csv: true,
                      excel: true,
                    }}
                    exportFileName={`MonthWiseBillingReport_${month}`}
                    showSerialNumber={true}
                    // showFooter={true}
                    // footerContent={
                    //   <>
                    //     <td
                    //       className="border px-4 py-2 text-center font-bold"
                    //       colSpan={5}
                    //     >
                    //       Total
                    //     </td>
                    //     <td className="border px-4 py-2 text-right font-bold">
                    //       {calculateBillingTotals().BL_AMT_WTHOUT_GST.toFixed(2)}
                    //     </td>
                    //     <td className="border px-4 py-2 text-right font-bold">
                    //       {calculateBillingTotals().GSTAMT.toFixed(2)}
                    //     </td>
                    //     <td className="border px-4 py-2 text-right font-bold">
                    //       {calculateBillingTotals().Bill_AMT_WTH_GST.toFixed(2)}
                    //     </td>
                    //     <td className="border px-4 py-2"></td>
                    //     <td className="border px-4 py-2 text-right font-bold">
                    //       {calculateBillingTotals().CreditNote_Deduction.toFixed(2)}
                    //     </td>
                    //     <td className="border px-4 py-2 text-right font-bold">
                    //       {calculateBillingTotals().MR_AMOUNT.toFixed(2)}
                    //     </td>
                    //     <td className="border px-4 py-2 text-right font-bold">
                    //       {calculateBillingTotals().BILLING_AMT.toFixed(2)}
                    //     </td>
                    //   </>
                    // }
                  />
                </div>
              )}

              {/* Booking Report Grids */}
              {reportType === "BK" && bookingTotalData.length > 0 && (
                <>
                  <div className="bg-white shadow-md rounded-lg p-6 mb-6">
                    <h2 className="text-xl font-semibold mb-4">
                      Booking Summary
                    </h2>
                    <GenericTable
                      columns={bookingTotalColumns}
                      data={bookingTotalData}
                      enablePagination
                      defaultPageSize={25}
                      enableExport
                      exportConfig={{
                        csv: true,
                        excel: true,
                      }}
                      exportFileName={`MonthWiseBookingTotalReport_${month}`}
                      showSerialNumber={true}
                      //   showFooter={true}
                      //   footerContent={
                      //     <>
                      //       <td className="border px-4 py-2 text-center font-bold">
                      //         Total
                      //       </td>
                      //       <td className="border px-4 py-2"></td>
                      //       <td className="border px-4 py-2 text-right font-bold">
                      //         {calculateBookingTotalSum().toFixed(2)}
                      //       </td>
                      //     </>
                      //   }
                    />
                  </div>

                  <div className="bg-white shadow-md rounded-lg p-6 mb-6">
                    <h2 className="text-xl font-semibold mb-4">
                      Booking Details
                    </h2>
                    <GenericTable
                      columns={bookingDetailColumns}
                      data={bookingDetailData}
                      enablePagination
                      defaultPageSize={20}
                      showSerialNumber={true}
                      enableExport
                      exportConfig={{
                        csv: true,
                        excel: true,
                      }}
                      exportFileName={`MonthWiseBookingDetailReport_${month}`}
                    />
                  </div>
                </>
              )}

              {/* Unbilled Delivered Report */}
              {reportType === "TUBD" && unbilledData.length > 0 && (
                <div className="bg-white shadow-md rounded-lg p-6 mb-6">
                  <h2 className="text-xl font-semibold mb-4">
                    Unbilled-Delivered Not-Received
                  </h2>
                  <GenericTable
                    columns={generateDynamicColumns(unbilledData)}
                    data={unbilledData}
                    enablePagination
                    defaultPageSize={20}
                    enableExport
                    exportConfig={{
                      csv: true,
                      excel: true,
                    }}
                    exportFileName="UnbilledDeliveredReport"
                    showSerialNumber={true}
                  />
                </div>
              )}

              {/* Total Unbilled Report */}
              {reportType === "TUB" && totalUnbilledData.length > 0 && (
                <div className="bg-white shadow-md rounded-lg p-6 mb-6">
                  <h2 className="text-xl font-semibold mb-4">
                    Total Unbilled Both
                  </h2>
                  <GenericTable
                    columns={generateDynamicColumns(totalUnbilledData)}
                    data={totalUnbilledData}
                    enablePagination
                    defaultPageSize={20}
                    enableExport
                    exportConfig={{
                      csv: true,
                      excel: true,
                    }}
                    exportFileName={`TotalUnbilledReport${
                      month ? `_${month}` : ""
                    }`}
                    showSerialNumber={true}
                  />
                </div>
              )}
            </>
          ))}
      </div>
    </DashboardLayout>
  );
}
