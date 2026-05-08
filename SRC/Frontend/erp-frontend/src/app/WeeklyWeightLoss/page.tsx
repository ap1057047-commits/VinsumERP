"use client";

import { useState } from "react";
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
  fleetNo: string;
  fleetDate: string;
  vehicleNo: string;
  vehicleType: string;
  origin: string;
  destination: string;
  challanNo: string;
  totalChallanWeight: number;
  kantaWeight: number;
  carryingCapacity: number;
  weightLoss: number;
  remarks: string;
};

export default function WeeklyWeightLossReport() {
  const [loading, setLoading] = useState(false);
  const [tableData, setTableData] = useState<ReportRow[]>([]);
  const [page, setPage] = useState(0);

  const initialValues = {
    fromDate: "",
    toDate: "",
    vehicleNo: "",
  };

  const validationSchema = Yup.object({
    fromDate: Yup.date().required("From Date is required"),
    toDate: Yup.date().required("To Date is required"),
    vehicleNo: Yup.string(),
  });

  const handleSubmit = async (values: typeof initialValues) => {
    setLoading(true);
    const res = await fetch("/api/reports/weekly-weight-loss", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    setTableData(data.data || []);
    setLoading(false);
  };

  return (
    <MainLayout heading="Weekly Weight Loss Report">
      <div className="p-6">
        {loading && <Loader />}

        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {() => (
            <Form>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={1}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 1 }} />

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>From Date :</FieldLabel>
                    <CustomDatePicker sizes="medium" name="fromDate" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>To Date :</FieldLabel>
                    <CustomDatePicker sizes="medium" name="toDate" />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Vehicle No :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="vehicleNo"
                      options={[
                        { value: "", label: "All" },
                        { value: "TRUCK123", label: "TRUCK123" },
                        { value: "TRUCK456", label: "TRUCK456" },
                      ]}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 1 }}>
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

        <div style={{ marginTop: "2rem" }}>
          <FieldLabel>Report Records</FieldLabel>
          <Datatabel
            Rowdata={tableData.map((item) => ({
              fleetNo: item.fleetNo,
              fleetDate: item.fleetDate,
              vehicleNo: item.vehicleNo,
              vehicleType: item.vehicleType,
              origin: item.origin,
              destination: item.destination,
              challanNo: item.challanNo,
              totalChallanWeight: item.totalChallanWeight,
              kantaWeight: item.kantaWeight,
              carryingCapacity: item.carryingCapacity,
              weightLoss: item.weightLoss,
              remarks: item.remarks,
            }))}
            ColumnData={[
              { id: "fleetNo", label: "Fleet No" },
              { id: "fleetDate", label: "Fleet Date" },
              { id: "vehicleNo", label: "Vehicle No" },
              { id: "vehicleType", label: "Vehicle Type" },
              { id: "origin", label: "Origin" },
              { id: "destination", label: "Destination" },
              { id: "challanNo", label: "Challan No" },
              { id: "totalChallanWeight", label: "Total Challan Weight" },
              { id: "kantaWeight", label: "Kanta Weight" },
              { id: "carryingCapacity", label: "Carrying Capacity" },
              { id: "weightLoss", label: "Weight Loss" },
              { id: "remarks", label: "Remarks" },
            ]}
            total={tableData.length}
            page={page}
            pageSize={10}
            onPageChange={(p) => setPage(p)}
          />
        </div>
      </div>
    </MainLayout>
  );
}
