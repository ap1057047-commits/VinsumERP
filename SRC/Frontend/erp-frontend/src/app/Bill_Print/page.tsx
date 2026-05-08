"use client";

import { useState } from "react";
import PageHeader from "@/components/common/PageHeader";
import PrintWrapper from "@/components/common/PrintWrapper";
import BillSearchBar from "@/components/billPrint/BillSearchBar";
import BillHeader from "@/components/billPrint/BillHeader";
import BillPartyDetails from "@/components/billPrint/BillPartyDetails";
import BillSummary from "@/components/billPrint/BillSummary";
import BillFooter from "@/components/billPrint/BillFooter";
import { billPrintAPI } from "@/lib/api";
import GenericTable from "@/components/common/GenericTable";
import { billItemColumns } from "@/columns/billItemColumns";
import { BillItem, PaymentItem } from "@/interfaces/billPrint";
import { ActionButton } from "@/components/common/ActionButton";
import DashboardLayout from "@/components/DashboardLayout";
import { paymentColumns } from "@/columns/paymentColumns";
import { BUTTON_COLOR, BUTTON_HOVER_COLOR } from "@/constants/style.constant";
import Loader from "@/components/common/Loader";

export default function BillPrintPage() {
  const [billNo, setBillNo] = useState("");
  const [type, setType] = useState("OD");
  const [show, setShow] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [paymentRows, setPaymentRows] = useState<any>(null);
  const [headerInfo, setHeaderInfo] = useState<any>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const search = async () => {
    try {
      if (!billNo) {
        setError("Please enter a bill number");
        return;
      }
      setError(null);

      setLoading(true);
      let res: any;
      if (type === "OD") {
        res = await billPrintAPI.getOdBillPrintDetails(billNo);
      } else if (type === "DWI") {
        res = await billPrintAPI.getDwiBillPrintDetails(billNo);
      } else if (type === "DWP") {
        res = await billPrintAPI.getDwpBillPrintDetails(billNo);
      }

      // fetch payment info
      const paymentRes = await billPrintAPI.getBillPrintPaymentInfo(billNo);

      // fetch header info
      const headerRes = await billPrintAPI.getBillPrintHeaderInfo(billNo);

      setHeaderInfo(headerRes.data || null);
      setRows(res.data || []);
      setPaymentRows(paymentRes.data || null);
      setShow(true);
    } catch (err) {
      console.error("Error fetching bill data:", err);
      setRows([]);
      setShow(false);
    } finally {
      setLoading(false);
    }
  };

  const downloadBillAsWord = () => {
    const content = document.getElementById("bill-print-area");
    if (!content) return;

    const html = `
    <html xmlns:o="urn:schemas-microsoft-com:office:office"
          xmlns:w="urn:schemas-microsoft-com:office:word"
          xmlns="http://www.w3.org/TR/REC-html40">
      <head>
        <meta charset="utf-8" />
        <title>Bill Print</title>

        <!-- Word document settings -->
        <!--[if gte mso 9]>
        <xml>
          <w:WordDocument>
            <w:View>Print</w:View>
            <w:Zoom>100</w:Zoom>
            <w:DoNotOptimizeForBrowser/>
          </w:WordDocument>
        </xml>
        <![endif]-->

        <style>
          body {
            font-family: Arial, sans-serif;
            font-size: 12px;
            color: #000;
          }

          table {
            width: 100%;
            border-collapse: collapse;
            table-layout: fixed;
          }

          th, td {
            border: 1px solid #000;
            padding: 6px;
            text-align: left;
            vertical-align: middle;
          }

          th {
            background: #f0f0f0;
          }

          img {
            display: block;
            max-width: 260px;
            max-height: 120px;
            width: auto;
            height: auto;
          }

          .text-right {
            text-align: right;
          }

          .text-center {
            text-align: center;
          }

          .no-border {
            border: none !important;
          }
        </style>
      </head>

      <body>
        ${content.outerHTML}
      </body>
    </html>
  `;

    const blob = new Blob(["\ufeff", html], {
      type: "application/msword",
    });

    const url = URL.createObjectURL(blob);

    const link = document.createElement("a");
    link.href = url;
    link.download = `Bill_Print_${Date.now()}.doc`;

    document.body.appendChild(link);
    link.click();

    document.body.removeChild(link);
    URL.revokeObjectURL(url);
  };

  const printBill = () => {
    const content = document.getElementById("bill-print-area");
    if (!content) return;

    const win = window.open("", "", "height=700,width=900");
    if (!win) return;

    win.document.open();
    win.document.write(`
    <html>
      <head>
        <title>Bill Print</title>
        <style>
          body {
            font-family: Arial, sans-serif;
            padding: 20px;
            color: #000;
          }

          table {
            width: 100%;
            border-collapse: collapse;
            font-size: 12px;
            page-break-inside: avoid;
          }

          th, td {
            border: 1px solid #000;
            padding: 6px;
            text-align: left;
            vertical-align: top;
          }

          th {
            background: #f0f0f0;
          }

          .text-right {
            text-align: right;
          }

          .text-center {
            text-align: center;
          }

          .no-border {
            border: none !important;
          }

          img {
            max-width: 260px;
            max-height: 120px;
            width: auto;
            height: auto;
            object-fit: contain;
            page-break-inside: avoid;
            break-inside: avoid;
          }

          @media print {
            @page {
              size: A4;
              margin: 12mm;
            }

            body {
              padding: 0;
            }
          }
        </style>
      </head>
      <body>
        ${content.outerHTML}
      </body>
    </html>
  `);

    win.document.close();

    // ✅ WAIT FOR IMAGES TO LOAD BEFORE PRINTING
    const images = win.document.images;
    let loaded = 0;

    if (images.length === 0) {
      win.print();
      win.close();
      return;
    }

    for (const img of images) {
      if (img.complete) {
        loaded++;
      } else {
        img.onload = img.onerror = () => {
          loaded++;
          if (loaded === images.length) {
            win.print();
            win.close();
          }
        };
      }
    }

    if (loaded === images.length) {
      win.print();
      win.close();
    }
  };

  return (
    <div className="p-4">
      <DashboardLayout>
        <PageHeader title="BILL PRINT" />

        <BillSearchBar
          billNo={billNo}
          setBillNo={setBillNo}
          type={type}
          setType={setType}
          onSearch={search}
          dataLoading={loading}
          error={error}
        />

        {loading ? (
          <Loader />
        ) : (
          show && (
            <>
              <div className="flex gap-2 mb-2 max-w-[1400px] mx-auto justify-end">
                <ActionButton
                  label="Print"
                  color={`${BUTTON_COLOR.PRINT} ${BUTTON_HOVER_COLOR.PRINT}`}
                  onClick={printBill}
                />
                <ActionButton
                  label="Word"
                  color={`${BUTTON_COLOR.WORD} ${BUTTON_HOVER_COLOR.WORD}`}
                  onClick={downloadBillAsWord}
                />
                <ActionButton
                  label="Reload"
                  color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
                  onClick={() => window.location.reload()}
                />
              </div>
              <div id="bill-print-area">
                <PrintWrapper>
                  <BillHeader />
                  <BillPartyDetails
                    info={{
                      billNo: headerInfo?.billno,
                      billDate: headerInfo?.invoicedate,
                      billBranch: headerInfo?.branch,
                      customerName: headerInfo?.customername,
                      customerCode: headerInfo?.customercode,
                      address: headerInfo?.address,
                      city: headerInfo?.city,
                    }}
                  />
                  {/* <BillItemsTable items={rows} /> */}
                  <GenericTable<BillItem>
                    columns={billItemColumns}
                    data={rows}
                  />
                  <BillSummary
                    info={{
                      totalAmount: headerInfo?.totalamount,
                      sbtax: headerInfo?.sbtax,
                      stax: headerInfo?.stax,
                      kktax: headerInfo?.kktax,
                      billAmount: headerInfo?.billamount,
                    }}
                  />
                  <BillFooter />
                  <GenericTable<PaymentItem>
                    columns={paymentColumns}
                    data={paymentRows}
                  />
                </PrintWrapper>
              </div>
            </>
          )
        )}
      </DashboardLayout>
    </div>
  );
}
