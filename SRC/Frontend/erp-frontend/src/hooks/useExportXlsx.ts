import { useCallback } from "react";
import * as XLSX from "xlsx";

type AnyRow = Record<string, any>;

function isIsoDateString(value: any) {
  if (typeof value !== "string") return false;
  return /^\d{4}-\d{2}-\d{2}(T.*Z?)?$/.test(value);
}

function computeColumnWidths(rows: AnyRow[], headers: string[]) {
  const maxLens = headers.map((h) => Math.max(h.length, 10));
  rows.forEach((r) => {
    headers.forEach((h, i) => {
      const v = r[h];
      const len =
        v === null || v === undefined
          ? 0
          : typeof v === "number"
          ? v.toString().length
          : String(v).length;
      if (len > maxLens[i]) maxLens[i] = len;
    });
  });

  return maxLens.map((l) => ({ wch: Math.min(Math.max(l + 2, 10), 60) }));
}

export const useExportXlsx = () => {
  const exportXlsx = useCallback((data: AnyRow[], fileName = "report.xlsx") => {
    if (!data || !data.length) {
      console.error("No data to export");
      return;
    }

    const headers = Object.keys(data[0]);

    const processed = data.map((row) => {
      const newRow: AnyRow = {};
      headers.forEach((h) => {
        let v = row[h];

        if (typeof v === "string" && isIsoDateString(v)) {
          const d = new Date(v);
          if (!isNaN(d.getTime())) {
            v = d;
          }
        }

        if (v === null || v === undefined) v = "";

        newRow[h] = v;
      });
      return newRow;
    });

    const worksheet = XLSX.utils.json_to_sheet(processed, {
      header: headers,
      skipHeader: false,
    });

    worksheet["!cols"] = computeColumnWidths(processed, headers);

    const workbook: XLSX.WorkBook = {
      SheetNames: ["Report"],
      Sheets: {
        Report: worksheet,
      },
    };

    const wbout = XLSX.write(workbook, { bookType: "xlsx", type: "array" });

    const blob = new Blob([wbout], {
      type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
    });

    const url = window.URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    const safeName = fileName.endsWith(".xlsx") ? fileName : `${fileName}.xlsx`;
    a.download = safeName;
    document.body.appendChild(a);
    a.click();
    a.remove();
    window.URL.revokeObjectURL(url);
  }, []);

  return { exportXlsx };
};
