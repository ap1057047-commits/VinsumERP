"use client";

import { useEffect, useState } from "react";
import FilterBar from "@/components/balanceSheet/FilterBar";
import BalanceSheetTable from "@/components/balanceSheet/BalanceSheetTable";
import { fetchBalanceSheet } from "@/services/balanceSheetApi";
import { BalanceSheetData } from "@/interfaces/balanceSheet";
import PageHeader from "@/components/common/PageHeader";

export default function BalanceSheetReportPage() {
  const [data, setData] = useState<BalanceSheetData | null>(null);

  useEffect(() => {
    fetchBalanceSheet().then(setData);
  }, []);

  return (
    <div className="p-2">

      <PageHeader title="Balance Sheet Report" />

      <FilterBar
        onShow={() => fetchBalanceSheet().then(setData)}
        onExcel={() => alert("Export to Excel (mock)")}
      />

      {data && (
        <>
          <div className="text-center my-4 text-sm font-semibold">
            {data.companyName}
            <div>
              Balance Sheet upto {data.uptoDate}
            </div>
          </div>

          <div className="grid grid-cols-2 text-center font-bold mb-1">
            <div>Liabilities</div>
            <div>Assets</div>
          </div>

          <BalanceSheetTable
            left={data.liabilities}
            right={data.assets}
          />
        </>
      )}

    </div>
  );
}
