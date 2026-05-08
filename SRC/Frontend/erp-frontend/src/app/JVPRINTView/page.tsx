"use client";
import React, { useEffect, useState } from "react";
import { useSearchParams } from "next/navigation";
import { Grid } from "@mui/material";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import api from "@/lib/api";

import styles from "./style.module.css";

export default function JVPrintViewPage() {
  const [loading, setLoading] = useState(false);
  const [voucher, setVoucher] = useState<any>(null);
  const [rows, setRows] = useState<any[]>([]);
  const params = useSearchParams();

  useEffect(() => {
    (async () => {
      setLoading(true);
      try {
        const res = await api.get("JVPrintView/details", {
          params: {
            VFyear: params.get("VFyear"),
            Vtype: params.get("Vtype"),
            Vdate: params.get("Vdate"),
            VBranchCode: params.get("VBranchCode"),
            VDocno: params.get("VDocno"),
          },
        });

        if (res.data && res.data.header) {
          setVoucher(res.data.header);
          setRows(res.data.lines || []);
        }
      } catch (err: any) {
        console.error("Error loading JV:", err.message);
      } finally {
        setLoading(false);
      }
    })();
  }, [params]);

  return (
    <MainLayout heading="Journal Voucher Print">
      {loading && <Loader />}
      <div className="p-6">
        {voucher && (
          <>
            <Grid container spacing={2} className={styles.Main_grid}>
              <Grid  item xs={6}>
                <FieldLabel>Branch: {voucher.branchCode}</FieldLabel>
              </Grid>
              <Grid item xs={6} style={{ textAlign: "right" }}>
                <FieldLabel>Doc Date: {voucher.docDate}</FieldLabel>
              </Grid>
              <Grid item xs={6}>
                <FieldLabel>Doc No: {voucher.docNo}</FieldLabel>
              </Grid>
              <Grid item xs={6} style={{ textAlign: "right" }}>
                <FieldLabel>Status: {voucher.docStatus}</FieldLabel>
              </Grid>
              <Grid item xs={12}>
                <FieldLabel>Narration: {voucher.narration}</FieldLabel>
              </Grid>
            </Grid>

            <Datatabel Rowdata={rows} />

            <div className="mt-4">
              <strong>Amount in Words:</strong> {voucher.amountInWords} Only
            </div>
          </>
        )}
      </div>
    </MainLayout>
  );
}
