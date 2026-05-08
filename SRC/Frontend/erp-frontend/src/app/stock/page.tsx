"use client";

import React, { useEffect, useState, useCallback } from "react";
import { Formik, Form } from "formik";
import Banner from "@/components/Uiparts/Banner";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomMultiSelect from "@/components/Uiparts/CustomMultiSelect";
import CutomSelect from "@/components/Uiparts/CustomSelect";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import DownloadIcon from "@mui/icons-material/Download";
import SearchIcon from "@mui/icons-material/Search";
import RestartAltIcon from "@mui/icons-material/RestartAlt";
import Grid from "@mui/material/Grid";
import styles from "./style.module.css";
import { stockValidationSchema } from "@/components/Form/validation";

import { fetchModes, ModeItem } from "@/components/Services/ModeForAll/mode";
import { MainLayout } from "@/components/Layout/MainLayout";
import type { BranchItem } from "@/components/Services/BrancesForStockReports/BranchesServices";
import { fetchBranchesforstock } from "@/components/Services/BrancesForStockReports/BranchesServices";

export type StockRow = Record<string, any>;
type FormValues = { origin: string; destinations: string[]; mode: string };

export default function StockIntransitPage(): React.ReactElement {
  const [branches, setBranches] = useState<BranchItem[]>([]);
  const [modes, setModes] = useState<ModeItem[]>([]);
  const [rows, setRows] = useState<StockRow[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(0);
  const [pageSize, setPageSize] = useState(25);
  const [status, setStatus] = useState<{
    message: string;
    msgType: "success" | "error" | "info";
  } | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  const [action, setAction] = useState<"show" | "export">("show");

  useEffect(() => {
    (async () => {
      try {
        const list = await fetchBranchesforstock();
        console.log(list);
        
        setBranches(list);
      } catch {
        setStatus({ message: "Could not load branches.", msgType: "error" });
      }
    })();
  }, []);

  useEffect(() => {
    (async () => {
      try {
        const data = await fetchModes();
        setModes([{ Code: "", Product_Name: "ALL" }, ...data]);
      } catch {
        setStatus({
          message: "Could not load service modes.",
          msgType: "error",
        });
      }
    })();
  }, []);

  const fetchData = useCallback(
    async (values: FormValues, p: number, ps: number) => {
      const payload = {
        FromBranch: values.origin || "",
        ToBranches: values.destinations || [],
        Mode: values.mode || "",
        Page: p,
        PageSize: ps,
        Export: false,
      };
      const r = await fetch(
        `${process.env.NEXT_PUBLIC_BASE_URL}StockReport/data`,
        {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify(payload),
        }
      );
      if (!r.ok) throw new Error(`Server error: ${r.status}`);
      const data = await r.json();
      const items = data.rows || data.data || data.items || [];
      const count =
        data.total ?? data.totalCount ?? data.count ?? items.length ?? 0;
      setRows(items);
      setTotal(Number(count) || 0);
    },
    []
  );

  const handleShow = useCallback(
    async (values: FormValues) => {
      try {
        setIsLoading(true);
        setStatus(null);
        setPage(0);
        await fetchData(values, 0, pageSize);
        if (!rows?.length && total === 0)
          setStatus({ message: "Error : No data found !", msgType: "error" });
      } catch (e) {
        const msg = e instanceof Error ? e.message : String(e);
        setStatus({ message: `Error: ${msg}`, msgType: "error" });
      } finally {
        setIsLoading(false);
      }
    },
    [fetchData, pageSize, rows?.length, total]
  );

  const handleExport = useCallback(
    async (values: FormValues) => {
      try {
        setIsLoading(true);
        setStatus(null);
        const payload = {
          FromBranch: values.origin || "",
          ToBranches: values.destinations || [],
          Mode: values.mode || "",
          Page: page,
          PageSize: pageSize,
          Export: true,
        };
        const resp = await fetch(
          `${process.env.NEXT_PUBLIC_BASE_URL}StockReport/export`,
          {
            method: "POST",
            headers: {
              "Content-Type": "application/json",
              Accept: "application/vnd.ms-excel, application/json",
            },
            body: JSON.stringify(payload),
          }
        );
        if (!resp.ok) throw new Error(`Server error: ${resp.status}`);
        const blob = await resp.blob();
        const url = URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = url;
        a.download = `IntransitStockReport.xls`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
        setStatus({
          message: "Excel file downloaded successfully!",
          msgType: "success",
        });
      } catch (e) {
        const msg = e instanceof Error ? e.message : String(e);
        setStatus({ message: `Error: ${msg}`, msgType: "error" });
      } finally {
        setIsLoading(false);
      }
    },
    [page, pageSize]
  );

  return (
    <MainLayout heading="Stock Report Intransit">
      {status?.message && (
        <Banner message={status.message} type={status.msgType} />
      )}
      <Formik<FormValues>
        initialValues={{ origin: "", destinations: [], mode: "" }}
        validationSchema={stockValidationSchema}
        onSubmit={async (values) => {
          if (action === "show") {
            await handleShow(values);
          } else {
            await handleExport(values);
          }
        }}
      >
        {({ values, setFieldValue, resetForm, submitForm, validateForm, setTouched }) => (
          <Form >
            <div className="p-6">
              <Grid 
                  className={styles.Main_grid}
               container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                
                {/* Origin */}
                <Grid
                className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Origin</FieldLabel>
                    <CutomSelect
                      name="origin"
                      sizes="medium"
                      options={branches.map((b) => ({
                        label: b.Branch,
                        value: b.Branch_Code,
                      }))}
                    />
                  </div>
                </Grid>

                {/* Destinations */}
                <Grid
                className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Destination</FieldLabel>
                    <CustomMultiSelect
                      name="destinations"
                      sizes="medium"

                      value={values.destinations}
                      options={branches.map((b) => ({
                        label: b.Branch,
                        value: b.Branch_Code,
                      }))}
                      onChange={(e) =>
                        setFieldValue(
                          "destinations",
                          typeof e.target.value === "string"
                            ? e.target.value.split(",")
                            : e.target.value
                        )
                      }
                    />
                  </div>
                </Grid>

                {/* Mode */}
                <Grid 
                className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Mode</FieldLabel>
                    <CutomSelect
                      name="mode"
                                          sizes="medium"

                      options={modes.map((m) => ({
                        label: m.Product_Name,
                        value: m.Code,
                      }))}
                    />
                  </div>
                </Grid>

                {/* Show Button */}
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 1.5 }}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel>{" "} </FieldLabel>
                    <CustomButton
                      sizes="medium"
                      type="button"
                      icon={<SearchIcon />}
                      onClick={async () => {
                        setAction("show");
                        const errs = await validateForm();
                        setTouched({ origin: true, destinations: true, mode: true }, true);
                        if (Object.keys(errs).length) return;
                        await submitForm();
                      }}
                    >
                      Show
                    </CustomButton>
                  </div>
                </Grid>

                {/* Export Button */}
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 1.5 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> {" "}</FieldLabel>
                    <CustomButton
                      sizes="medium"
                      type="button"
                      icon={<DownloadIcon />}
                      onClick={async () => {
                        setAction("export");
                        const errs = await validateForm();
                        setTouched({ origin: true, destinations: true, mode: true }, true);
                        if (Object.keys(errs).length) return;
                        await submitForm();
                      }}
                    >
                      Export to Excel
                    </CustomButton>
                  </div>
                </Grid>

                {/* Reset Button */}
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 1.5 }}>
                  <div className={styles.Reset_btn}>
                    <FieldLabel>{" "} </FieldLabel>
                    <CustomButton
                      sizes="medium"
                      type="button"
                      variant="contained"
                      icon={<RestartAltIcon />}
                      onClick={() => {
                        resetForm();
                        setRows([]);
                        setStatus(null);
                        setTotal(0);
                        setPage(0);
                      }}
                    >
                      Reset
                    </CustomButton>
                  </div>
                </Grid>

                {/* Table */}
                <Grid size={{ xs: 12, sm: 12, md: 12 }}>
                  <Datatabel
                    Rowdata={rows}
                    total={total}
                    page={page}
                    pageSize={pageSize}
                    onPageChange={async (np) => {
                      setPage(np);
                      setIsLoading(true);
                      try {
                        await fetchData(values, np, pageSize);
                      } finally {
                        setIsLoading(false);
                      }
                    }}
                  />
                </Grid>
              </Grid>
            </div>
          </Form>
        )}
      </Formik>
      {isLoading && <Loader />}
    </MainLayout>
  );
}
