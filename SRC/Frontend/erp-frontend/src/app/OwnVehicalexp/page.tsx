"use client";

import { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Box, Grid } from "@mui/material";
import styles from "./style.module.css"
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type VehicleExpense = {
  vehicleNo: string;
  expenseType: string;
  expenseDate: string;
  amount: number;
};

export default function OwnVehicleExp() {
  const [loading, setLoading] = useState(false);
  const [tableData, setTableData] = useState<VehicleExpense[]>([]);
  const [detailsData, setDetailsData] = useState<any[]>([]);
  const [page, setPage] = useState(0);

  const initialValues = {
    vehicleNo: "",
    expenseType: "",
    ToDate: "",
    amount: "",
  };

  const validationSchema = Yup.object({
    vehicleNo: Yup.string().required("Vehicle No is required"),
    expenseType: Yup.string().required("Expense Type is required"),
    expenseDate: Yup.date().required("Expense Date is required"),
    amount: Yup.number()
      .required("Amount is required")
      .positive("Amount must be positive"),
  });

  const handleSubmit = async (values: typeof initialValues) => {
    setLoading(true);
    const res = await fetch( `${process.env.NEXT_PUBLIC_BASE_URL}VehicleExpense/GetExpenses`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    setTableData(data);
    setLoading(false);
  };

  const handleRowClick = async (fleetno: string) => {
    setLoading(true);
    const res = await fetch(`/api/vehicle-expenses/${fleetno}`);
    const data = await res.json();
    setDetailsData(data);
    setLoading(false);
  };

  return (
    <MainLayout heading="Own Vehicle Expense">
    <div className="p-6">
     
      {loading && <Loader />}

      <Formik
        initialValues={initialValues}
        validationSchema={validationSchema}
        onSubmit={handleSubmit}
      >
        {() => (
          <Form>
            <Grid className={styles.Main_grid} container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
              <Grid size={{ xs: 12, sm: 12, md: 1 }}>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                <div className={styles.input_div}>

                <FieldLabel>Vehicle No : </FieldLabel>
                <CustomInput 
                sizes="medium"
                name="vehicleNo" placeholder="Enter vehicle number" />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                <div className={styles.input_div}>
                <FieldLabel>Expense Type  : </FieldLabel>
                <CustomSelect
                sizes="medium"
                  name="expenseType"
                  options={[
                    { value: "fuel", label: "Fuel" },
                    { value: "service", label: "Service" },
                    { value: "repair", label: "Repair" },
                  ]}
                />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                <div className={styles.input_div}>

                <FieldLabel>Expense Date  : </FieldLabel>
                <CustomDatePicker 
                sizes="medium"
                 name="expenseDate" />
                 </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                <div className={styles.input_div}>

                <FieldLabel>Amount  : </FieldLabel>
                <CustomInput
                sizes="medium"
                
                  name="amount"
                  type="number"
                  placeholder="Enter amount"
                />
                </div>
              </Grid>

              <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                <div className={styles?.Btndiv}>
                <FieldLabel>{" "} </FieldLabel>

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
        <FieldLabel>Expense Records</FieldLabel>
        <Datatabel
          Rowdata={tableData.map((item) => ({
            vehicleNo: item.vehicleNo,
            expenseType: item.expenseType,
            expenseDate: item.expenseDate,
            amount: item.amount,
          }))}
          ColumnData={[
            { id: "vehicleNo", label: "Vehicle No" },
            { id: "expenseType", label: "Expense Type" },
            { id: "expenseDate", label: "Expense Date" },
            { id: "amount", label: "Amount" },
          ]}
          total={tableData.length}
          page={page}
          pageSize={10}
          onPageChange={(p) => setPage(p)}
        />
      </div>

      {detailsData.length > 0 && (
        <div style={{ marginTop: "2rem" }}>
          <FieldLabel>Expense Details</FieldLabel>
          <Datatabel
            Rowdata={detailsData}
            ColumnData={Object.keys(detailsData[0] || {}).map((key) => ({
              id: key,
              label: key,
            }))}
            total={detailsData.length}
            page={0}
            pageSize={10}
          />
        </div>
      )}
    </div>
    </MainLayout>
  );
}
