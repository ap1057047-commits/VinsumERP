"use client";

import React from "react";
import {
  Table, TableBody, TableCell, TableContainer, TableHead, TableRow,
  Pagination, Box
} from "@mui/material";
import Paper from "@mui/material/Paper";
import styles from "./style.module.css";

interface Column {
  id?: string;
  accessor?: string;
  label: string;
  align?: "right" | "left" | "center";
}

interface Row {
  [key: string]: string | number | React.ReactNode;
}

interface DatatabelProps {
  Rowdata: Row[];
  ColumnData?: Column[];
  total?: number;
  page?: number;        // zero-based
  pageSize?: number;
  onPageChange?: (page: number) => void; // zero-based
}

export const Datatabel: React.FC<DatatabelProps> = ({
  Rowdata,
  ColumnData,
  total,
  page = 0,
  pageSize = 10,
  onPageChange,
}) => {
  const cols = React.useMemo<Column[]>(() => {
    if (ColumnData && ColumnData.length) return ColumnData;
    if (!Rowdata?.length) return [];
    const order: string[] = [];
    const seen = new Set<string>();
    Rowdata.forEach(r => {
      Object.keys(r).forEach(k => {
        if (!seen.has(k)) { seen.add(k); order.push(k); }
      });
    });
    return order.map(k => ({ id: k, label: k }));
  }, [Rowdata, ColumnData]);

  const getKey = (col: Column) => (col.id ?? col.accessor) as string;

  const effectiveTotal = typeof total === "number" ? total : Rowdata.length;
  const pageCount = Math.max(1, Math.ceil((effectiveTotal || 0) / pageSize));

  return (
    <div className={styles.mainTabel_div}>
      <TableContainer component={Paper}>
        <Table sx={{ minWidth: 800 }} aria-label="dynamic table">
          <TableHead className={styles.tabel_heading}>
            <TableRow>
              {cols.map((col) => (
                <TableCell key={getKey(col)} align={col.align || "left"}>
                  {col.label}
                </TableCell>
              ))}
            </TableRow>
          </TableHead>
          <TableBody>
            {Rowdata.map((row, idx) => (
              <TableRow key={idx} className={styles.tabel_row}>
                {cols.map((col) => {
                  const k = getKey(col);
                  const val = row[k] ?? "";
                  return (
                    <TableCell key={k} align={col.align || "left"}>
                      {String(val)}
                    </TableCell>
                  );
                })}
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>

      <Box display="flex" justifyContent="center" mt={2}>
        <Pagination
          count={pageCount}
          page={page + 1}
          onChange={(_, p) => onPageChange?.(p - 1)}
          shape="rounded"
        />
      </Box>
    </div>
  );
};
