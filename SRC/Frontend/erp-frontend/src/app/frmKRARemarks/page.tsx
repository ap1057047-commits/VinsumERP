"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form, FieldArray } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };
type RemarkRow = {
  remarkId: number;
  remarkHeading: string;
  remark: string;
  status: string;
  remarkTypeId: number;
};

const schema = Yup.object({
  branch: Yup.string().required("Select Branch"),
  kraId: Yup.string().required("Select KRA Number"),
  date: Yup.string().required("Select Applicable Date"),
  remarks: Yup.array().of(
    Yup.object({
      remark: Yup.string().nullable(),
      status: Yup.string().required("Select Status"),
    })
  ),
});

export default function KRARemarksPage() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<Option[]>([]);
  const [kraNumbers, setKraNumbers] = useState<Option[]>([]);
  const [rows, setRows] = useState<RemarkRow[]>([]);

  useEffect(() => {
    (async () => {
      try {
        const res1 = await api.get("KRARemarks/branches");
        const res2 = await api.get("KRARemarks/kra-numbers");

        setBranches(
          res1.data?.map((b: any) => ({
            label: b.text,
            value: b.val,
          })) || []
        );

        setKraNumbers(
          res2.data?.map((k: any) => ({
            label: k.text,
            value: k.val,
          })) || []
        );
      } catch (err: any) {
        console.error("Init error:", err.message);
      }
    })();
  }, []);

  const handleShow = async (values: any) => {
    setLoading(true);
    try {
      const res = await api.get("KRARemarks/show", { params: values });
      setRows(res.data || []);
    } catch (err: any) {
      alert("Show error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async (values: any) => {
    setLoading(true);
    try {
      await api.post("KRARemarks/save", values);
      alert("Saved Successfully ✅");
      setRows([]);
    } catch (err: any) {
      alert("Save error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="KRA Remarks">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            branch: "",
            kraId: "",
            date: "",
            remarks: [],
          }}
          validationSchema={schema}
          onSubmit={handleSubmit}
        >
          {({ handleSubmit, values, setFieldValue }) => (
            <Form onSubmit={handleSubmit}  className={styles.form}>
              <Grid container rowSpacing={2} className={styles.Main_grid} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Branch</FieldLabel>
                  <CustomSelect name="branch" options={branches} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>KRA Number</FieldLabel>
                  <CustomSelect name="kraId" options={kraNumbers} sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Applicable Date</FieldLabel>
                  <CustomDatePicker name="date" sizes="medium" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{""}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleShow(values)}
                    >
                      Show
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>

              {rows.length > 0 && (
                <div className="mt-4">
                  <FieldArray
                    name="remarks"
                    render={() => (
                      <Grid container spacing={2}>
                        {rows.map((row, idx) => (
                          <React.Fragment key={idx}>
                            <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                              <FieldLabel>{row.remarkHeading}</FieldLabel>
                              <CustomInput
                                name={`remarks.${idx}.remark`}
                                // defaultValue={row.remark}
                                sizes="medium"
                              />
                            </Grid>
                            <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                              <FieldLabel>Status</FieldLabel>
                              <CustomSelect
                                name={`remarks.${idx}.status`}
                                options={[
                                  { label: "Active", value: "1" },
                                  { label: "Inactive", value: "0" },
                                ]}
                                // defaultValue={row.status}
                                sizes="medium"
                              />
                            </Grid>
                          </React.Fragment>
                        ))}
                      </Grid>
                    )}
                  />
                  <div className={styles.Btndiv}>
                    <CustomButton type="submit" sizes="medium">
                      Submit
                    </CustomButton>
                  </div>
                </div>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
