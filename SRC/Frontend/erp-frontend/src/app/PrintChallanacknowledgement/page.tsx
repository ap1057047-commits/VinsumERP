"use client";
import React, { useMemo, useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import CustomInput from "@/components/Uiparts/CustomInput";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";

type Row = {
  MnfHdrId: number;
  MnfNo: string;
  ManifestDate: string;
  Mode: string;
  ManifestType: string;
  RefNo: string | null;
  lorryid: string | null;
  AWBNO: string | null;
  FromBrn: string;
  ToBrn: string;
  dkt: number;
  manifestpcs: number;
  ManifestWeight: number;
  status: "Intransit" | "Received";
};

const branchOptions = [
  { label: "ALL", value: "" },
  { label: "B1 - Branch 1", value: "B1" },
  { label: "B2 - Branch 2", value: "B2" },
];

const challanTypeOptions = [
  { label: "ALL", value: "" },
  { label: "Pickup (PC)", value: "PC" },
  { label: "Local In (LCI)", value: "LCI" },
  { label: "Local Out (LCO)", value: "LCO" },
  { label: "Local In Pending (LCIP)", value: "LCIP" },
  { label: "Local Out Pending (LCOP)", value: "LCOP" },
  { label: "Route In (RCI)", value: "RCI" },
  { label: "Route Out (RCO)", value: "RCO" },
  { label: "Route In Pending (RCIP)", value: "RCIP" },
  { label: "Route Out Pending (RCOP)", value: "RCOP" },
  { label: "Delivery (DRS)", value: "DRS" },
  { label: "Delivery Pending (DRSP)", value: "DRSP" },
];

const schema = Yup.object({
  fromDate: Yup.string().required("From Date is required"),
  toDate: Yup.string().required("To Date is required"),
  branch: Yup.string().nullable(),
  challanType: Yup.string().nullable(),
});

export default function Page() {
  const [rows, setRows] = useState<Row[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(0);        // zero-based
  const [pageSize] = useState(10);
  const [loading, setLoading] = useState(false);

  const columns = useMemo(
    () => [
      { id: "MnfNo", label: "Challan No" },
      { id: "ManifestDate", label: "Manifest Date" },
      { id: "ManifestType", label: "Type" },
      { id: "Mode", label: "Mode" },
      { id: "FromBrn", label: "From" },
      { id: "ToBrn", label: "To" },
      { id: "lorryid", label: "Vehicle/AWB" },
      { id: "dkt", label: "DKT" },
      { id: "manifestpcs", label: "PCS" },
      { id: "ManifestWeight", label: "Weight" },
      { id: "status", label: "Status" },
      { id: "action", label: "Action", align: "center" as const },
    ],
    []
  );

  
  const fetchList = async (
    values: { fromDate: string; toDate: string; branch: string; challanType: string },
    nextPage = page
  ) => {
    setLoading(true);
    try {
      const { data } = await api.post("Challan/search", {
        ...values,
        page: nextPage,
        pageSize,
      });

      setRows(
        (data?.rows ?? []).map((r: Row) => ({
          ...r,
          action: (
            <CustomButton
              sizes="small"
              onClick={() =>
                window.open(
                  `Challan_Acknowledge_Print.aspx?ChallanNo=${r.MnfHdrId}`,
                  "popup_window",
                  "width=1000,height=600,left=100,top=100,resizable=yes"
                )
              }
            >
              View
            </CustomButton>
          ),
        }))
      );
      setTotal(data?.total ?? 0);
      setPage(data?.page ?? 0);
    } finally {
      setLoading(false);
    }
  };

  const validateAndOpen = async (challanNo: string) => {
    if (!challanNo) return;
    setLoading(true);
    try {
      const { data } = await api.get(`Challan/validate?challanNo=${encodeURIComponent(challanNo)}`);
      if (data?.exists) {
        window.open(
          `Challan_Acknowledge_Print.aspx?ChallanNo=${challanNo}`,
          "popup_window",
          "width=1000,height=600,left=100,top=100,resizable=yes"
        );
      } else {
        alert("Invalid Challan No!");
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Print Challan Acknowledgement">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ fromDate: "", toDate: "", branch: "", challanType: "" }}
          validationSchema={schema}
          onSubmit={(values) => fetchList(values, 0)}
        >
          {({ handleSubmit, values }) => (
            <Form onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 1 }} />
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Date</FieldLabel>
                    <CustomDatePicker sizes="medium" name="fromDate" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Date</FieldLabel>
                    <CustomDatePicker sizes="medium" name="toDate" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="branch"
                      options={branchOptions}
                      includeAllOption
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Challan Type</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="challanType"
                      options={challanTypeOptions}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton sizes="medium" type="submit">
                      Show List
                    </CustomButton>
                  </div>
                </Grid>
                 <Grid size={{ xs: 12, sm: 12, md: 1 }} />
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 4 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Challan No (MnfHdrId)</FieldLabel>
                    <CustomInput name="challanNo" sizes="medium" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      sizes="medium"
                      type="button"
                      onClick={() => validateAndOpen((values as any).challanNo)}
                    >
                      Print / View
                    </CustomButton>
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 12, md: 2 }} />   
              </Grid>

           
            </Form>
          )}
        </Formik>

        <div style={{ marginTop: 20 }}>
          <Datatabel
            Rowdata={rows}
            ColumnData={columns}
            total={total}
            page={page}
            pageSize={pageSize}
            onPageChange={(p) => {
              const form = document.querySelector("form");
              if (!form) return;
              const formData = new FormData(form as HTMLFormElement);
              const values = {
                fromDate: String(formData.get("fromDate") || ""),
                toDate: String(formData.get("toDate") || ""),
                branch: String(formData.get("branch") || ""),
                challanType: String(formData.get("challanType") || ""),
              };
              fetchList(values, p);
            }}
          />
        </div>
      </div>
    </MainLayout>
  );
}
