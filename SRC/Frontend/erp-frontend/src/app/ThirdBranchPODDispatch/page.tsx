"use client";

import { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type DocketRow = {
  docketNo: string;
  bookingDate: string;
  bookingBasis: string;
  origin: string;
  destination: string;
  billcus: string;
  bookcus: string;
  concus: string;
  deltime: string;
};

export default function ThirdBranchPODDispatch() {
  const [loading, setLoading] = useState(false);
  const [tableData, setTableData] = useState<DocketRow[]>([]);
  const [page, setPage] = useState(0);

  const initialValues = {
    dwbNo: "",
    type: "POD",
    dispatchBranch: "GGCO",
    dispatchTo: "GGCO",
    dispatchMode: "",
    courierName: "",
    courierNo: "",
  };

  const validationSchema = Yup.object({
    dwbNo: Yup.string().required("DWB No is required"),
    dispatchMode: Yup.string().required("Dispatch Mode is required"),
    courierName: Yup.string().required("Courier Name is required"),
    courierNo: Yup.string().required("Courier No is required"),
    dispatchTo: Yup.string().required("Dispatch Branch is required"),
  });

  const handleSearch = async (values: typeof initialValues) => {
    setLoading(true);
    const res = await fetch("/api/reports/third-branch-pod-dispatch", {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ dwbNo: values.dwbNo, type: values.type }),
    });
    const data = await res.json();
    setTableData(data.data || []);
    setLoading(false);
  };

  const handleSubmit = async (values: typeof initialValues) => {
    if (tableData.length === 0) {
      alert("No dockets selected");
      return;
    }
    setLoading(true);
    const res = await fetch("/api/reports/third-branch-pod-dispatch", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        ...values,
        createdBy: "USER123",
        selectedDockets: tableData,
      }),
    });
    const data = await res.json();
    setLoading(false);
    if (data.success) {
      alert(`Saved Successfully!! Your STMT No is: ${data.dispatchId}`);
      setTableData([]);
    } else {
      alert(data.error || "Error while saving");
    }
  };

  return (
    <MainLayout heading="Third Branch POD Dispatch">
      <div className="p-6">
        {loading && <Loader />}

        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values }) => (
            <Form>
              <Grid className={styles.Main_grid} container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 4 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>DWB No :</FieldLabel>
                    <CustomInput name="dwbNo" placeholder="Enter DWB No" />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="button" sizes="medium" onClick={() => handleSearch(values)}>
                      Search
                    </CustomButton>
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 12, md: 4 }} />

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
                    <FieldLabel>Courier No :</FieldLabel>
                    <CustomInput name="courierNo" placeholder="Enter number" />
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
            <FieldLabel>Docket Records</FieldLabel>
            <Datatabel
              Rowdata={tableData}
              ColumnData={[
                { id: "docketNo", label: "Docket No" },
                { id: "bookingDate", label: "Booking Date" },
                { id: "bookingBasis", label: "Booking Basis" },
                { id: "origin", label: "Origin" },
                { id: "destination", label: "Destination" },
                { id: "billcus", label: "Bill Customer" },
                { id: "bookcus", label: "Booking Customer" },
                { id: "concus", label: "Consignee" },
                { id: "deltime", label: "Delivery Time" },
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
