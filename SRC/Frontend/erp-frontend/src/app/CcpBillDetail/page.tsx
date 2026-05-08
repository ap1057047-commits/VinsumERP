"use client";
import React, { useState } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import api from "@/lib/api";
import styles from "./style.module.css";

const schema = Yup.object().shape({
  billNo: Yup.string()
    .required("Bill Number is required")
    .matches(/^[A-Za-z0-9, ]+$/, "Only letters, numbers and commas allowed"),
});

export default function CcpBillDetailPage() {
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const handleSearch = async (billNo: string) => {
    if (!billNo.trim()) {
      alert("Please enter Bill No");
      return;
    }
    setLoading(true);
    try {
      const res = await api.get(
        `CcpBillDetail/bill-details?billNumbers=${billNo}`
      );
      if (res.data?.billDetails?.length) {
        setRows(res.data.billDetails);
      } else {
        alert("No Data Found");
        setRows([]);
      }
    } catch (err) {
      alert("Failed to fetch Bill details");
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="CCP Bill Detail">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ billNo: "" }}
          validationSchema={schema}
          onSubmit={(values) => handleSearch(values.billNo)}
        >
          {({ handleSubmit, values, setFieldValue,resetForm }) => (
            <Form
            className={styles.form}
            
            onSubmit={handleSubmit}>
              <Grid container className={styles.Main_grid}
              
               columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid
                  size={{ xs: 12, sm: 6, md: 2 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Bill Number</FieldLabel>
                    <CustomInput
                      name="billNo"
                      value={values.billNo}
                      placeholder="Enter Bill No(s)"
                      sizes="medium"
                      onChange={(e: any) =>
                        setFieldValue("billNo", e.target.value)
                      }
                    />
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 6, md: 2 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel> {"  "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Search
                    </CustomButton>
                  </div>
                </Grid>

                <Grid
                  size={{ xs: 12, sm: 6, md: 2 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.Reset_btn}>
                    <FieldLabel> </FieldLabel>
                   <CustomButton
  type="button"
  sizes="medium"
  onClick={() => {
    resetForm();
    setRows([]);
 
  }}
>
  Reset
</CustomButton>

                  </div>
                </Grid>
              </Grid>

              {rows.length > 0 && (
                <div style={{ marginTop: 20 }}>
                  <Datatabel Rowdata={rows} />
                </div>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
