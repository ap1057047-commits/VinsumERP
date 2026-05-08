"use client";

import { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type ReportRow = {
  bookletNo: string;
  from_Location: string;
  to_Location: string;
  dispatch_Date: string;
  from_Series: string;
  to_Series: string;
  quantity: number;
  used: number;
  missing: number;
  status: string;
  received_Branch: string;
};

export default function StationaryReport() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<{ value: string; label: string }[]>([]);
  const [reportTypes, setReportTypes] = useState<{ value: string; label: string }[]>([]);
  const [tableData, setTableData] = useState<ReportRow[]>([]);
  const [page, setPage] = useState(0);

  useEffect(() => {
    const fetchOptions = async () => {
      setLoading(true);
      const res = await fetch("/api/reports/stationary-report");
      const data = await res.json();
      setBranches([{ value: "", label: "ALL" }, ...(data.branches || [])]);
      setReportTypes(data.reportTypes || []);
      setLoading(false);
    };
    fetchOptions();
  }, []);

  const initialValues = {
    fromDate: "",
    toDate: "",
    branch: "",
    reportType: "",
  };

  const validationSchema = Yup.object({
    fromDate: Yup.string().required("From Date is required"),
    toDate: Yup.string().required("To Date is required"),
    branch: Yup.string(),
    reportType: Yup.string(),
  });

  const handleSubmit = async (values: typeof initialValues) => {
    setLoading(true);
    const res = await fetch("/api/reports/stationary-report", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    setTableData(data.data || []);
    setLoading(false);
  };

  return (
    <MainLayout heading="Stationary Report">
      <div className="p-6">
        {loading && <Loader />}

        <Formik initialValues={initialValues} validationSchema={validationSchema} onSubmit={handleSubmit}>
          {() => (
            <Form>
              <Grid className={styles.Main_grid} container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Date :</FieldLabel>
                    <CustomDatePicker name="fromDate" sizes="medium" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Date :</FieldLabel>
                    <CustomDatePicker name="toDate" sizes="medium" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch :</FieldLabel>
                    <CustomSelect sizes="medium" name="branch" options={branches} />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Report Type :</FieldLabel>
                    <CustomSelect sizes="medium" name="reportType" options={reportTypes} />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Search
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {tableData.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Report Records</FieldLabel>
            <Datatabel
              Rowdata={tableData}
              ColumnData={[
                { id: "bookletNo", label: "Booklet No" },
                { id: "from_Location", label: "From Branch" },
                { id: "to_Location", label: "To Branch" },
                { id: "dispatch_Date", label: "Dispatch Date" },
                { id: "from_Series", label: "From Series" },
                { id: "to_Series", label: "To Series" },
                { id: "quantity", label: "Quantity" },
                { id: "used", label: "Used" },
                { id: "missing", label: "Missing" },
                { id: "status", label: "Status" },
                { id: "received_Branch", label: "Received Branch" },
              ]}
              total={tableData.length}
              page={page}
              pageSize={10}
              onPageChange={(p) => setPage(p)}
            />
          </div>
        )}
      </div>
    </MainLayout>
  );
}
