"use client";

import { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type TcsRow = {
  tcsNo: string;
  tcsDate: string;
  origin: string;
  destination: string;
  vendor_name: string;
  vehicle_no: string;
  lorryHire: string;
};

export default function TCSDispatch() {
  const [loading, setLoading] = useState(false);
  const [tableData, setTableData] = useState<TcsRow[]>([]);
  const [page, setPage] = useState(0);

  const initialValues = {
    dispatchMode: "",
    courierName: "",
    courierNo: "",
    dispatchDate: "",
    dispatchTo: "",
    tcsNo: "",
  };

  const validationSchema = Yup.object({
    dispatchMode: Yup.string().required("Dispatch Mode is required"),
    courierName: Yup.string().required("Courier Name is required"),
    courierNo: Yup.string().required("Dispatch No is required"),
    dispatchDate: Yup.string().required("Dispatch Date is required"),
    dispatchTo: Yup.string().required("Dispatch To Branch is required"),
  });

  const handleSearch = async (values: typeof initialValues) => {
    if (!values.tcsNo) {
      alert("Enter TCS No");
      return;
    }
    setLoading(true);
    const res = await fetch("/api/reports/tcs-dispatch", {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ tcsNo: values.tcsNo, branch: "GGCO" }),
    });
    const data = await res.json();
    if (data.error) alert(data.error);
    else setTableData([...tableData, ...data.data]);
    setLoading(false);
  };

  const handleSubmit = async (values: typeof initialValues) => {
    if (tableData.length === 0) {
      alert("Please select at least one TCS");
      return;
    }
    setLoading(true);
    const res = await fetch("/api/reports/tcs-dispatch", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        ...values,
        dispatchFrom: "GGCO",
        createdBy: "USER123",
        selectedTcs: tableData,
      }),
    });
    const data = await res.json();
    setLoading(false);
    if (data.success) {
      alert(`TCS Dispatch Successfully! Dispatch No: ${data.dispatchId}`);
      setTableData([]);
    } else {
      alert(data.error || "Error while saving");
    }
  };

  return (
    <MainLayout heading="TCS Dispatch">
      <div className="p-6">
        {loading && <Loader />}

        <Formik initialValues={initialValues} validationSchema={validationSchema} onSubmit={handleSubmit}>
          {({ values }) => (
            <Form>
              <Grid className={styles.Main_grid} container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Dispatch Mode :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="dispatchMode"
                      options={[
                        { value: "", label: "Select" },
                        { value: "C", label: "Courier" },
                        { value: "V", label: "Vehicle" },
                        { value: "D", label: "Docket" },
                      ]}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Courier Name :</FieldLabel>
                    <CustomInput name="courierName" placeholder="Enter name" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Dispatch No :</FieldLabel>
                    <CustomInput name="courierNo" placeholder="Enter number" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Dispatch Date :</FieldLabel>
                    <CustomDatePicker name="dispatchDate" sizes="medium" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Dispatch To Branch :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="dispatchTo"
                      options={[
                        { value: "GGCO", label: "GGCO" },
                        { value: "XYZ", label: "XYZ" },
                      ]}
                    />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>TCS No :</FieldLabel>
                    <CustomInput name="tcsNo" placeholder="Enter TCS No" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="button" sizes="medium" onClick={() => handleSearch(values)}>
                      Search
                    </CustomButton>
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Submit
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {tableData.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>TCS Records</FieldLabel>
            <Datatabel
              Rowdata={tableData}
              ColumnData={[
                { id: "tcsNo", label: "TCS No" },
                { id: "tcsDate", label: "Date" },
                { id: "origin", label: "Origin" },
                { id: "destination", label: "Destination" },
                { id: "vendor_name", label: "Vendor Name" },
                { id: "vehicle_no", label: "Vehicle No" },
                { id: "lorryHire", label: "Lorry Hire" },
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
