"use client";

import { useState } from "react";
import TopActions from "@/components/milkRunInvoice/TopActions";
import InvoiceHeader from "@/components/milkRunInvoice/InvoiceHeader";
import InvoiceMeta from "@/components/milkRunInvoice/InvoiceMeta";
import InvoiceTable from "@/components/milkRunInvoice/InvoiceTable";
import InvoiceTotals from "@/components/milkRunInvoice/InvoiceTotals";
import { InvoiceItem } from "@/interfaces/milkRunInvoice";
import InvoiceFooter from "@/components/milkRunInvoice/InvoiceFooter";
import PageHeader from "@/components/common/PageHeader";
import DashboardLayout from "@/components/DashboardLayout";
import { milkRunInvoiceAPI } from "@/lib/api";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";

export default function MilkrunInvoicePage() {
  const [billNo, setBillNo] = useState("");
  const [sesNumber, setSesNumber] = useState("");
  const [sesError, setSesError] = useState<string | null>(null);
  const [header, setHeader] = useState<any>(null);
  const [items, setItems] = useState<InvoiceItem[]>([]);
  const [loading, setLoading] = useState(false);

  const handleSearch = async () => {
    try {
      setLoading(true);
      const headerResponse =
        await milkRunInvoiceAPI.getMilkRunInvoiceHeaderDetails(billNo);
      const lineItemsResponse =
        await milkRunInvoiceAPI.getMilkRunInvoiceLineItems(billNo);

      setHeader(headerResponse.data || null);
      setItems(lineItemsResponse.data || []);
    } catch (err) {
      console.error("Error fetching MilkRun Invoice data:", err);
      setHeader(null);
      setItems([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="p-2">
      <DashboardLayout>
        <PageHeader title="MilkRun GST Bill Print" />
        <TopActions
          billNo={billNo}
          setBillNo={setBillNo}
          sesNumber={sesNumber}
          sesError={sesError}
          setSesError={setSesError}
          onSearch={handleSearch}
          loading={loading}
        />

        {loading ? (
          <Loader />
        ) : !header ? (
          <NoData
            message="No invoice"
            description="Search by Bill No to view invoice."
          />
        ) : (
          <div id="bill-print">
            <table className="w-full border text-xs">
              <InvoiceHeader header={header} />
              <InvoiceMeta
                header={header}
                sesNumber={sesNumber}
                setSesNumber={setSesNumber}
                sesError={sesError}
                setSesError={setSesError}
              />
            </table>

            <InvoiceTable items={items} />
            <InvoiceTotals header={header} />
            <InvoiceFooter header={header} />
          </div>
        )}
      </DashboardLayout>
    </div>
  );
}
