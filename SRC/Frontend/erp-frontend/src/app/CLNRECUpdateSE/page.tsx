"use client";
import React, { useState } from "react";
import { Grid, Checkbox } from "@mui/material";
import { Formik, Form, FieldArray } from "formik";
import * as Yup from "yup";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";
import api from "@/lib/api";
import styles from "./style.module.css";

interface DocketItem {
  mnfHdrId: string;
  docketNo: string;
  docketDate: string;
  origin: string;
  destination: string;
  consignor: string;
  consignee: string;
  productCode: string;
  totalPcs: number;
  actualWeight: number;
  shortPcs: number;
  extraPcs: number;
  remark: string;
  selected: boolean;
}

interface FormValues {
  challanNo: string;
  dockets: DocketItem[];
}

const schema = Yup.object({
  challanNo: Yup.string()
    .required("Challan No is required")
    .matches(/^[A-Za-z0-9-]+$/, "Invalid Challan No"),
  dockets: Yup.array().of(
    Yup.object().shape({
      shortPcs: Yup.number().min(0, "Short cannot be negative"),
      extraPcs: Yup.number().min(0, "Extra cannot be negative"),
      remark: Yup.string().when(["shortPcs", "extraPcs"], {
        is: (s: number, e: number) => s > 0 || e > 0,
        then: (schema) => schema.required("Remark required"),
      }),
    })
  ),
});

export default function CLNRECUpdateSEPage() {
  const [details, setDetails] = useState<any>(null);
  const [loading, setLoading] = useState(false);

  const fetchChallan = async (challanNo: string, setFieldValue: any) => {
    if (!challanNo) {
      alert("Enter Challan No");
      return;
    }
    setLoading(true);
    try {
      const res = await api.get(`/CLNRECUpdateSE/challan/${challanNo}`);
      setDetails(res.data);
      setFieldValue(
        "dockets",
        res.data.dockets.map((d: any) => ({
          ...d,
          shortPcs: 0,
          extraPcs: 0,
          remark: "",
          selected: false,
        }))
      );
    } catch {
      alert("No data found for this Challan");
      setDetails(null);
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async (values: FormValues, resetForm: any) => {
    if (!details) {
      alert("Search Challan first");
      return;
    }
    setLoading(true);
    try {
      await api.post(`CLNRECUpdateSE/receive/`, values);
      alert("Challan updated successfully");
      resetForm();
      setDetails(null);
    } catch {
      alert("Update failed");
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="CLN REC Update (SE)">
      {loading && <Loader />}
      <div className="p-6">
        <Formik<FormValues>
          initialValues={{ challanNo: "", dockets: [] }}
          validationSchema={schema}
          onSubmit={(values, { resetForm }) => handleUpdate(values, resetForm)}
        >
          {({ values, setFieldValue, handleSubmit }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid 
              columnSpacing={{ xs: 12, sm: 6, md: 2 }} 
              container className={styles.Main_grid}>
                <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Challan No</FieldLabel>
                    <CustomInput
                      name="challanNo"
                      sizes="medium"
                      placeholder="Enter Challan No"
                      value={values.challanNo}
                      onChange={(e: any) =>
                        setFieldValue("challanNo", e.target.value)
                      }
                    />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => fetchChallan(values.challanNo, setFieldValue)}
                    >
                      Search
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>

              {details && (
                <>
                  <Grid 
              columnSpacing={{ xs: 12, sm: 6, md: 2 }} 
                  style={{marginTop:"32px"}}
                  container className={styles.Main_grid}>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <FieldLabel>Challan Date</FieldLabel>
                      <CustomInput
                        name="challanDate"
                        sizes="medium"
                        value={details.challanDate}
                        disabled
                      />
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <FieldLabel>From</FieldLabel>
                      <CustomInput
                        name="origin"
                        sizes="medium"
                        value={details.origin}
                        disabled
                      />
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <FieldLabel>To</FieldLabel>
                      <CustomInput
                        name="destination"
                        sizes="medium"
                        value={details.destination}
                        disabled
                      />
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <FieldLabel>Mode</FieldLabel>
                      <CustomInput
                        name="mode"
                        sizes="medium"
                        value={details.mode}
                        disabled
                      />
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <FieldLabel>Vehicle No</FieldLabel>
                      <CustomInput
                        name="lorryId"
                        sizes="medium"
                        value={details.lorryId}
                        disabled
                      />
                    </Grid>
                  </Grid>

                  <div style={{ marginTop: 40 }}>
                    <FieldArray name="dockets">
                      {() => (
                        <Datatabel
                          Rowdata={values.dockets.map((d, i) => ({
                            ...d,
                            select: (
                              <Checkbox
                                checked={d.selected}
                                onChange={() =>
                                  setFieldValue(
                                    `dockets.${i}.selected`,
                                    !d.selected
                                  )
                                }
                              />
                            ),
                            shortPcs: (
                              <CustomInput
                                name={`dockets.${i}.shortPcs`}
                                type="number"
                                sizes="medium"
                                value={d.shortPcs.toString()}
                                onChange={(e: any) =>
                                  setFieldValue(
                                    `dockets.${i}.shortPcs`,
                                    e.target.value
                                  )
                                }
                              />
                            ),
                            extraPcs: (
                              <CustomInput
                                name={`dockets.${i}.extraPcs`}
                                type="number"
                                sizes="medium"
                                value={d.extraPcs.toString()}
                                onChange={(e: any) =>
                                  setFieldValue(
                                    `dockets.${i}.extraPcs`,
                                    e.target.value
                                  )
                                }
                              />
                            ),
                            remark: (
                              <CustomInput
                                name={`dockets.${i}.remark`}
                                sizes="medium"
                                value={d.remark}
                                onChange={(e: any) =>
                                  setFieldValue(
                                    `dockets.${i}.remark`,
                                    e.target.value
                                  )
                                }
                              />
                            ),
                          }))}
                        />
                      )}
                    </FieldArray>
                  </div>

                  <Grid container className={styles.Main_grid}>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Btndiv}>
                      <CustomButton type="submit" sizes="medium">
                        Update
                      </CustomButton>
                    </Grid>
                  </Grid>
                </>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
