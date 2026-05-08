// components/common/GenericTable.tsx
import { ReactNode, useMemo, useState } from "react";
import { TableColumn, SortDirection } from "@/interfaces/table";
import { ActionButton } from "@/components/common/ActionButton";
import * as XLSX from "xlsx";
import jsPDF from "jspdf";
import autoTable from "jspdf-autotable";
import { BUTTON_COLOR, BUTTON_HOVER_COLOR } from "@/constants/style.constant";
import Loader from "./Loader";
import { NoData } from "./NoData";

interface TableExportConfig {
  copy?: boolean;
  csv?: boolean;
  excel?: boolean;
  pdf?: boolean;
  print?: boolean;
}

interface GenericTableProps<T> {
  columns: TableColumn<T>[];
  data: T[];

  enablePagination?: boolean;
  pageSizeOptions?: number[];
  defaultPageSize?: number;
  /** GLOBAL SEARCH */
  enableGlobalSearch?: boolean;
  globalSearchPlaceholder?: string;
  globalSearchKeys?: (keyof T)[];
  /** Export Options */
  enableExport?: boolean;
  exportConfig?: TableExportConfig;
  exportFileName?: string;
  /** Show serial number */
  showSerialNumber?: boolean;
  serialHeader?: string;
  /** Loading state */
  loading?: boolean;
  loadingComponent?: ReactNode;
  /** Empty state */
  noDataMessage?: string;
  noDataDescription?: string;
}

const title = "Vinsum Axpress";

export default function GenericTable<T extends object>({
  columns,
  data,
  enablePagination = false,
  pageSizeOptions = [10, 20, 50, 100],
  defaultPageSize = 20,
  enableGlobalSearch = false,
  globalSearchPlaceholder = "Search...",
  globalSearchKeys = [],
  enableExport = false,
  exportConfig = {},
  exportFileName = "Vinsum Express",
  showSerialNumber = false,
  serialHeader = "S/No",
  loading = false,
  loadingComponent,
  noDataMessage = "No data available",
  noDataDescription = "There is no data to display in the table.",
}: GenericTableProps<T>) {
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(defaultPageSize);
  const [sortKey, setSortKey] = useState<keyof T | null>(null);
  const [sortDir, setSortDir] = useState<SortDirection>(null);
  const [filters, setFilters] = useState<Record<string, string>>({});
  const [globalSearch, setGlobalSearch] = useState("");

  /* ---------------- SORT ---------------- */
  const sortedData = useMemo(() => {
    if (!sortKey || !sortDir) return data;

    return [...data].sort((a, b) => {
      const av = a[sortKey];
      const bv = b[sortKey];

      if (av == null) return 1;
      if (bv == null) return -1;

      if (av < bv) return sortDir === "asc" ? -1 : 1;
      if (av > bv) return sortDir === "asc" ? 1 : -1;
      return 0;
    });
  }, [data, sortKey, sortDir]);

  /* ---------------- FILTER ---------------- */
  const filteredData = useMemo(() => {
    return sortedData.filter((row) => {
      /* COLUMN FILTERS */
      const columnMatch = columns.every((col) => {
        if (!col.filterable) return true;
        const filter = filters[col.key as string];
        if (!filter) return true;
        return String(row[col.key] ?? "")
          .toLowerCase()
          .includes(filter.toLowerCase());
      });

      if (!columnMatch) return false;

      /* GLOBAL SEARCH */
      if (!enableGlobalSearch || !globalSearch.trim()) return true;

      const keysToSearch =
        globalSearchKeys && globalSearchKeys.length > 0
          ? globalSearchKeys
          : columns.map((c) => c.key);

      return keysToSearch.some((key) =>
        String(row[key] ?? "")
          .toLowerCase()
          .includes(globalSearch.toLowerCase()),
      );
    });
  }, [
    sortedData,
    filters,
    globalSearch,
    enableGlobalSearch,
    globalSearchKeys,
    columns,
  ]);

  /* ---------------- PAGINATION ---------------- */
  const totalPages = useMemo(() => {
    return Math.max(1, Math.ceil(filteredData.length / pageSize));
  }, [filteredData.length, pageSize]);

  const paginatedData = useMemo(() => {
    if (!enablePagination) return filteredData;

    const start = (page - 1) * pageSize;
    return filteredData.slice(start, start + pageSize);
  }, [filteredData, page, pageSize, enablePagination]);

  // Reset to page 1 if current page exceeds total pages
  useMemo(() => {
    if (page > totalPages && totalPages > 0) {
      setPage(1);
    }
  }, [filteredData.length, totalPages, page]);

  const onSort = (key: keyof T, sortable?: boolean) => {
    if (!sortable) return;

    if (sortKey !== key) {
      setSortKey(key);
      setSortDir("asc");
    } else {
      setSortDir(
        sortDir === "asc" ? "desc" : sortDir === "desc" ? null : "asc",
      );
    }
  };

  /* ---------------- Export --------------------- */
  const fileName = exportFileName ?? "table-data";

  const getExportData = () => filteredData;

  const formatCellValue = (v: any) => {
    if (v === null || v === undefined) return "";
    if (typeof v === "object") return "";
    return String(v);
  };

  const escapeCsv = (s: string) => s.replace(/"/g, '""');

  const copyToClipboard = () => {
    const headerRow = columns.map((c) => c.header).join("\t");

    const dataRows = getExportData()
      .map((row) => columns.map((c) => formatCellValue(row[c.key])).join("\t"))
      .join("\n");

    const text = `${title}\n\n${headerRow}\n${dataRows}`;

    navigator.clipboard.writeText(text);
  };

  const downloadCSV = () => {
    const csv = [
      title,
      "",
      columns.map((c) => c.header).join(","),
      ...getExportData().map((row) =>
        columns
          .map((c) => `"${escapeCsv(formatCellValue(row[c.key]))}"`)
          .join(","),
      ),
    ].join("\n");

    const blob = new Blob([csv], { type: "text/csv;charset=utf-8;" });
    const url = URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = `${fileName}.csv`;
    a.click();
  };

  const downloadExcel = () => {
    const wsData = [
      [title],
      [],
      columns.map((c) => c.header),
      ...getExportData().map((row) =>
        columns.map((c) => formatCellValue(row[c.key])),
      ),
    ];

    const ws = XLSX.utils.aoa_to_sheet(wsData);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Report");

    XLSX.writeFile(wb, `${fileName}.xlsx`);
  };

  const printTable = () => {
    const win = window.open("", "", "height=700,width=900");
    if (!win) return;

    win.document.write(`
        <html>
        <head>
            <title>Print</title>
            <style>
            body {
                font-family: Arial, sans-serif;
                padding: 20px;
            }
            h2 {
                text-align: center;
                margin-bottom: 20px;
            }
            table {
                width: 100%;
                border-collapse: collapse;
                font-size: 12px;
            }
            th, td {
                border: 1px solid #000;
                padding: 6px;
                text-align: left;
            }
            th {
                background: #f0f0f0;
            }
            </style>
        </head>
        <body>
            <h2>${title}</h2>

            <table>
            <tr>
                ${columns.map((c) => `<th>${c.header}</th>`).join("")}
            </tr>
            ${getExportData()
              .map(
                (row) =>
                  `<tr>${columns
                    .map((c) => `<td>${formatCellValue(row[c.key])}</td>`)
                    .join("")}</tr>`,
              )
              .join("")}
            </table>
        </body>
        </html>
    `);

    win.document.close();
    win.focus();
    win.print();
  };

  const downloadPDF = () => {
    const doc = new jsPDF("l", "pt", "a4"); // landscape for wide tables
    const title = "Vinsum Axpress";

    doc.setFontSize(16);
    doc.text(title, 40, 40);

    const headers = columns.map((c) => c.header);
    const data = getExportData().map((row) =>
      columns.map((c) => formatCellValue(row[c.key])),
    );

    autoTable(doc, {
      startY: 60,
      head: [headers],
      body: data,
      styles: {
        fontSize: 8,
      },
      headStyles: {
        fillColor: [220, 220, 220],
      },
    });

    doc.save(`${fileName}.pdf`);
  };

  // Handle loading state
  if (loading) {
    return loadingComponent || <Loader />;
  }

  // Handle empty data state (before any filtering)
  if (data.length === 0) {
    return <NoData message={noDataMessage} description={noDataDescription} />;
  }

  return (
    <div className="border border-gray-300">
      {/* TOOLBAR */}
      {(enableGlobalSearch || enableExport) && (
        <div className="flex items-center justify-between gap-3 p-3 bg-gray-50 border-b flex-wrap border border-gray-300">
          {/* LEFT: EXPORT ACTIONS */}
          <div className="flex gap-2 flex-wrap">
            {enableExport && exportConfig?.copy && (
              <ActionButton
                label="Copy"
                color={`${BUTTON_COLOR.COPY} ${BUTTON_HOVER_COLOR.COPY}`}
                onClick={copyToClipboard}
              />
            )}
            {enableExport && exportConfig?.pdf && (
              <ActionButton
                label="PDF"
                color={`${BUTTON_COLOR.PDF} ${BUTTON_HOVER_COLOR.PDF}`}
                onClick={downloadPDF}
              />
            )}
            {enableExport && exportConfig?.csv && (
              <ActionButton
                label="CSV"
                color={`${BUTTON_COLOR.CSV} ${BUTTON_HOVER_COLOR.CSV}`}
                onClick={downloadCSV}
              />
            )}
            {enableExport && exportConfig?.excel && (
              <ActionButton
                label="Excel"
                color={`${BUTTON_COLOR.EXCEL} ${BUTTON_HOVER_COLOR.EXCEL}`}
                onClick={downloadExcel}
              />
            )}
            {enableExport && exportConfig?.print && (
              <ActionButton
                label="Print"
                color={`${BUTTON_COLOR.PRINT} ${BUTTON_HOVER_COLOR.PRINT}`}
                onClick={printTable}
              />
            )}
          </div>

          {/* RIGHT: GLOBAL SEARCH */}
          {enableGlobalSearch && (
            <input
              type="text"
              value={globalSearch}
              onChange={(e) => {
                setGlobalSearch(e.target.value);
                setPage(1);
              }}
              placeholder={globalSearchPlaceholder ?? "Search..."}
              className="border border-gray-300 px-3 py-1.5 text-xs w-56 rounded focus:outline-none focus:ring-1 focus:ring-blue-500"
            />
          )}
        </div>
      )}
      <div className="overflow-x-auto">
        <table className="w-full border-collapse text-[11px]">
          <thead className="bg-[#dc3545] text-white sticky top-0 z-10">
            <tr>
              {showSerialNumber && (
                <th className="border border-gray-300 px-2 py-2 text-center whitespace-nowrap">
                  {serialHeader}
                </th>
              )}
              {columns.map((col) => (
                <th
                  key={String(col.key)}
                  onClick={() => onSort(col.key, col.sortable)}
                  className={`border border-gray-300 px-2 py-2 whitespace-nowrap ${
                    col.sortable ? "cursor-pointer select-none" : ""
                  }`}
                  style={{ textAlign: col.align ?? "left" }}
                >
                  <div
                    className="flex items-center gap-1"
                    style={{
                      justifyContent:
                        col.align === "center"
                          ? "center"
                          : col.align === "right"
                            ? "flex-end"
                            : "flex-start",
                    }}
                  >
                    <div className="text-[13px]">{col.header}</div>

                    {/* SORT INDICATOR */}
                    {col.sortable && (
                      <span className="text-[10px] opacity-70">
                        {sortKey !== col.key && "⇅"}
                        {sortKey === col.key && sortDir === "asc" && "▲"}
                        {sortKey === col.key && sortDir === "desc" && "▼"}
                      </span>
                    )}
                  </div>
                </th>
              ))}
            </tr>

            {columns.some((c) => c.filterable) && (
              <tr className="bg-gray-200">
                {showSerialNumber && (
                  <th className="border border-gray-300 px-2 py-1"></th>
                )}
                {columns.map((col) => (
                  <th
                    key={String(col.key)}
                    className="border border-gray-300 px-2 py-1"
                  >
                    {col.filterable && (
                      <input
                        className="w-full px-2 py-1 text-black border border-gray-300 text-[11px] bg-white rounded focus:outline-none focus:ring-1 focus:ring-blue-500"
                        placeholder="Filter"
                        value={filters[col.key as string] || ""}
                        onChange={(e) =>
                          setFilters({
                            ...filters,
                            [col.key as string]: e.target.value,
                          })
                        }
                      />
                    )}
                  </th>
                ))}
              </tr>
            )}
          </thead>

          <tbody>
            {paginatedData.map((row, rowIndex) => (
              <tr key={rowIndex} className="bg-white hover:bg-gray-100">
                {showSerialNumber && (
                  <td className="border border-gray-300 px-2 py-1 text-center text-[11px]">
                    {enablePagination
                      ? (page - 1) * pageSize + rowIndex + 1
                      : rowIndex + 1}
                  </td>
                )}
                {columns.map((col) => (
                  <td
                    key={String(col.key)}
                    className="border border-gray-300 px-2 py-2 whitespace-nowrap"
                    style={{
                      textAlign: col.align ?? "left",
                    }}
                  >
                    <div className="text-[13px]">
                      {col.render
                        ? col.render(row[col.key], row, rowIndex)
                        : (() => {
                            const v = row[col.key];
                            if (v === null || v === undefined) return "";
                            if (typeof v === "object") return "";
                            return String(v);
                          })()}
                    </div>
                  </td>
                ))}
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* PAGINATION FOOTER */}
      {enablePagination && (
        <div className="flex items-center justify-between gap-3 p-3 text-xs bg-gray-50 border-t border-gray-300 flex-wrap">
          <div className="flex items-center gap-2">
            <span className="text-gray-700 font-medium">Rows per page:</span>
            <select
              value={pageSize}
              onChange={(e) => {
                setPageSize(Number(e.target.value));
                setPage(1);
              }}
              className="border border-gray-300 px-2 py-1 rounded focus:outline-none focus:ring-1 focus:ring-blue-500 bg-white"
            >
              {pageSizeOptions.map((s) => (
                <option key={s} value={s}>
                  {s}
                </option>
              ))}
            </select>
            <span className="text-gray-600 ml-2">
              Showing{" "}
              {filteredData.length === 0 ? 0 : (page - 1) * pageSize + 1} to{" "}
              {Math.min(page * pageSize, filteredData.length)} of{" "}
              {filteredData.length} entries
            </span>
          </div>

          <div className="flex items-center gap-2">
            <button
              disabled={page === 1}
              onClick={() => setPage((p) => Math.max(1, p - 1))}
              className="px-3 py-1 border border-gray-300 rounded bg-white hover:bg-gray-100 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
              title="Previous page"
            >
              Prev
            </button>
            <span className="text-gray-700 font-medium px-2">
              Page {page} of {totalPages}
            </span>
            <button
              disabled={page === totalPages}
              onClick={() => setPage((p) => Math.min(totalPages, p + 1))}
              className="px-3 py-1 border border-gray-300 rounded bg-white hover:bg-gray-100 disabled:opacity-50 disabled:cursor-not-allowed transition-colors"
              title="Next page"
            >
              Next
            </button>
          </div>
        </div>
      )}
    </div>
  );
}
