"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";
import styles from "./style.module.css";
import CustomInput from "@/components/Uiparts/CustomInput";

const schema = Yup.object({
  fromDate: Yup.string()
    .required("From Date is required")
    .test("valid", "Invalid From Date", (val) => !!val && !isNaN(Date.parse(val))),

  toDate: Yup.string()
    .required("To Date is required")
    .test("valid", "Invalid To Date", (val) => !!val && !isNaN(Date.parse(val)))
    .when("fromDate", ([fromDate], schema) =>
      schema.test({
        name: "afterFromDate",
        message: "To Date must be after From Date",
        test: (toDate) => {
          if (!fromDate || !toDate) return true; // Skip validation if missing
          const from = new Date(fromDate);
          const to = new Date(toDate);
          return to >= from; 
        },
      })
    ),

  branches: Yup.string().required("Branch is required"),
  vehicleNo: Yup.string()
    .trim()
    .required("Vehicle Number is required")
    .matches(/^[A-Z]{2}\d{2}[A-Z]{1,2}\d{4}$/i, "Enter valid Vehicle Number"),
});


export default function ChallanFleetReport() {
  const [branches, setBranches] = useState<any[]>([]);
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("ChallanInFleetReport/branches");
        const mapped = res.data?.data?.map((b: any) => ({
          label: `${b.branch}`,
          value: b.branchCode,
        }));
        setBranches(mapped);
      } catch {}
    })();
  }, []);

  const fetchReport = async (values: any, resetForm: any) => {
    setLoading(true);
    try {
      const res = await api.get("ChallanInFleetReport/report", { params: values });
      setRows(res.data?.data || []);
      resetForm();
    } finally {
      setLoading(false);
    }
  };
const handleExport = async (values: any,resetForm: any) => {
  setLoading(true);
  try {
    const res = await api.get("ChallanInFleetReport/export-excel", {
      params: values,
    });

    if (res.data?.success && res.data?.fileUrl) {
      const link = document.createElement("a");
      link.href = res.data.fileUrl;
      link.setAttribute("download", "challan-fleet-report.xls");
      document.body.appendChild(link);
      link.click();
      link.remove();
    } else {
      alert("Failed to generate Excel file.");
    }
  } catch (err: any) {
    alert("Error while exporting Excel file");
    resetForm()
  } finally {
    setLoading(false);
  }
};

  return (
    <MainLayout heading="Challan In Fleet Report">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            fromDate: "",
            toDate: "",
            branches: "",
            vehicleNo: "",
          }}
          validationSchema={schema}
          onSubmit={(values, { resetForm }) => fetchReport(values, resetForm)}
        >
          {({ values, setFieldValue, handleSubmit ,resetForm}) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.4 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Date</FieldLabel>
                    <CustomDatePicker name="fromDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.4 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Date</FieldLabel>
                    <CustomDatePicker name="toDate" sizes="medium" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.4 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch</FieldLabel>
                    <CustomSelect
                      name="branches"
                      options={branches}
                      sizes="medium"
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2.4 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Vehicle No</FieldLabel>
                    <CustomInput
                      sizes="medium"
                      type="text"
                      name="vehicleNo"
                      value={values.vehicleNo}
                      placeholder="Enter Vehicle No (e.g. MH01AB1234)"
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1.1 }}>
                  <div className={styles.Btndiv1}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show Report
                    </CustomButton>
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 1.1 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                  <CustomButton
  type="button"
  sizes="medium"
  onClick={() => handleExport(values, resetForm)}
>
  Export Excel
</CustomButton>

                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <Grid
            className={styles.Main_grid}
            container
            rowSpacing={2}
            columnSpacing={{ xs: 1, sm: 2, md: 1 }}
            style={{ marginTop: 16 }}
          >
            <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 12 }}>
              <div className={styles.input_div}>
                <FieldLabel>Challan Fleet Report</FieldLabel>
                <Datatabel Rowdata={rows} />
              </div>
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
