"use client";
import React, { useState, useEffect } from "react";
import { SelectInput } from "@/components/common/SelectInput";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import { packagingWareHouseInAPI } from "@/lib/api";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import { enqueueSnackbar } from "notistack";

interface InvoiceRow {
  UID: string;
  Request_No: string;
  Challan_No: string;
  OUT_DATE: string;
  Part_Name: string;
  FROM_CUSTOMER: string;
  TO_CUSTOMER: string;
}

export default function PackagingWareHouseInPage() {
  const [customers, setCustomers] = useState<
    Array<{ val: string; text: string }>
  >([]);
  const [selectedCustomer, setSelectedCustomer] = useState("select");
  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [errorCustomer, setErrorCustomer] = useState<string | null>(null);
  const [errorFromDate, setErrorFromDate] = useState<string | null>(null);
  const [errorToDate, setErrorToDate] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);
  const [invoices, setInvoices] = useState<InvoiceRow[]>([]);
  const [grnEntries, setGrnEntries] = useState<
    Map<string, { grnNumber: string; grnDate: string }>
  >(new Map());

  useEffect(() => {
    fetchCustomers();
  }, []);

  const fetchCustomers = async () => {
    try {
      const response = await packagingWareHouseInAPI.getCustomers();
      setCustomers(response.data);
    } catch (error: any) {
      enqueueSnackbar(
        error.response?.data?.error || "Failed to load customers",
        { variant: "error" },
      );
    }
  };

  const handleShow = async () => {
    setErrorFromDate(null);
    setErrorToDate(null);
    setErrorCustomer(null);

    if (selectedCustomer === "select") {
      setErrorCustomer("Please select a customer !");
      return;
    }

    if (!fromDate) {
      setErrorFromDate("Please Enter From Date !");
      return;
    }

    if (!toDate) {
      setErrorToDate("Please Enter To Date !");
      return;
    }

    try {
      setLoading(true);
      setShowTable(true);
      const response = await packagingWareHouseInAPI.getInvoices(
        selectedCustomer,
        fromDate,
        toDate,
      );
      setInvoices(response.data);
    } catch (error: any) {
      enqueueSnackbar(
        error.response?.data?.error ||
          error.message ||
          "Failed to load invoices",
        { variant: "error" },
      );
      setInvoices([]);
    } finally {
      setLoading(false);
    }
  };

  const handleGrnChange = (
    requestNo: string,
    field: "grnNumber" | "grnDate",
    value: string,
  ) => {
    const current = grnEntries.get(requestNo) || { grnNumber: "", grnDate: "" };
    setGrnEntries(
      new Map(grnEntries.set(requestNo, { ...current, [field]: value })),
    );
  };

  const handleSubmit = async () => {
    // Validate entries
    const entries: Array<{
      requestNo: string;
      grnNumber: string;
      grnDate: string;
    }> = [];

    for (const invoice of invoices) {
      const grnData = grnEntries.get(invoice.Request_No);
      if (grnData && (grnData.grnNumber || grnData.grnDate)) {
        if (!grnData.grnNumber) {
          enqueueSnackbar(
            "Please Enter GRN Number for all invoices with GRN Date!",
            { variant: "error" },
          );
          return;
        }
        if (!grnData.grnDate) {
          enqueueSnackbar(
            "Please Enter GRN Date for all invoices with GRN Number!",
            { variant: "error" },
          );
          return;
        }
        entries.push({
          requestNo: invoice.Request_No,
          grnNumber: grnData.grnNumber,
          grnDate: grnData.grnDate,
        });
      }
    }

    if (entries.length === 0) {
      enqueueSnackbar("Please enter GRN details for at least one invoice", {
        variant: "error",
      });
      return;
    }

    try {
      const response = await packagingWareHouseInAPI.submit(entries);
      enqueueSnackbar(response.data.message || "Saved Successfully!!", {
        variant: "success",
      });
      // Reload
      handleShow();
    } catch (error: any) {
      enqueueSnackbar(error.response?.data?.error || "Failed to submit", {
        variant: "error",
      });
    }
  };

  const columns = [
    {
      key: "Request_No" as keyof InvoiceRow,
      header: "Request No",
      align: "center" as const,
    },
    {
      key: "Challan_No" as keyof InvoiceRow,
      header: "Challan No",
      align: "center" as const,
    },
    {
      key: "OUT_DATE" as keyof InvoiceRow,
      header: "Out Date",
      align: "center" as const,
    },
    {
      key: "Part_Name" as keyof InvoiceRow,
      header: "Part Name",
      align: "center" as const,
    },
    {
      key: "FROM_CUSTOMER" as keyof InvoiceRow,
      header: "From Customer",
      align: "center" as const,
    },
    {
      key: "TO_CUSTOMER" as keyof InvoiceRow,
      header: "To Customer",
      align: "center" as const,
    },
    {
      key: "grn_number" as any,
      header: "GRN Number",
      align: "center" as const,
      render: (_value: any, row: InvoiceRow) => (
        <input
          type="text"
          placeholder="Enter GRN Number"
          value={grnEntries.get(row.Request_No)?.grnNumber || ""}
          onChange={(e) =>
            handleGrnChange(row.Request_No, "grnNumber", e.target.value)
          }
          className="w-full px-2 py-1 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
        />
      ),
    },
    {
      key: "grn_date" as any,
      header: "GRN Date",
      align: "center" as const,
      render: (_value: any, row: InvoiceRow) => (
        <input
          type="date"
          placeholder="Enter GRN Date"
          value={grnEntries.get(row.Request_No)?.grnDate || ""}
          onChange={(e) =>
            handleGrnChange(row.Request_No, "grnDate", e.target.value)
          }
          className="w-full px-2 py-1 border border-gray-300 rounded focus:outline-none focus:ring-2 focus:ring-blue-500"
        />
      ),
    },
  ];

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Warehouse Inward" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-3">
            <SelectInput
              label="Customer"
              value={selectedCustomer}
              onChange={(v) => {
                setSelectedCustomer(v);
                setErrorCustomer(null);
              }}
              options={[
                { value: "select", label: "--Select--" },
                ...customers.map((c) => ({ value: c.val, label: c.text })),
              ]}
              error={errorCustomer}
              required
              disabled={loading}
            />
          </div>
          <div className="col-span-3">
            <DateInput
              label="From Date"
              value={fromDate}
              onChange={(v) => {
                setFromDate(v);
                setErrorFromDate(null);
              }}
              error={errorFromDate}
              required
              disabled={loading}
            />
          </div>
          <div className="col-span-3">
            <DateInput
              label="To Date"
              value={toDate}
              onChange={(v) => {
                setToDate(v);
                setErrorToDate(null);
              }}
              error={errorToDate}
              required
              disabled={loading}
            />
          </div>
          <div className="col-span-3 flex gap-2">
            <ActionButton
              label="Show"
              color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
              onClick={handleShow}
              disabled={loading}
            />
            <ActionButton
              label="Submit"
              color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
              onClick={handleSubmit}
              disabled={loading}
            />
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={() => window.location.reload()}
              disabled={loading}
            />
          </div>
        </div>

        {showTable && (
          <>
            {loading ? (
              <Loader />
            ) : invoices.length === 0 ? (
              <NoData />
            ) : (
              <GenericTable
                columns={columns}
                data={invoices}
                enablePagination
                defaultPageSize={20}
                showSerialNumber={true}
              />
            )}
          </>
        )}
      </div>
    </DashboardLayout>
  );
}
