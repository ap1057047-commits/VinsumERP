"use client";
import React, { useState, useEffect } from "react";
import { Formik, Form, FieldArray } from "formik";
import * as Yup from "yup";

import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import styles from "./style.module.css";
import { Grid } from "@mui/material";
import api from "@/lib/api";

interface ChargeRow {
  chargeID: string;
  chargeDesc: string;
  rangeFrom: string;
  rangeTo: string;
  minCharge: string;
  amount: string | "";
}

interface FreightForm {
  searchDocket: string;
  docketNo: string;
  date: string;
  origin: string;
  destination: string;
  basis: string;
  consignor: string;
  consignee: string;
  billing: string;
  billingGSTIN: string;
  actualWeight: string;
  chargeWeight: string;
  mode: string;
  serviceType: string;
  tax: string;
  rate: string;
  charges: ChargeRow[];
  total: string;
}

const schema = Yup.object().shape({
  searchDocket: Yup.string()
    .required("Please enter docket no")
    .min(8, "Must be at least 8 characters"),
  docketNo: Yup.string().required("Docket number is required"),
  mode: Yup.string().required("Mode is required"),
  serviceType: Yup.string().required("Service Type is required"),
  chargeWeight: Yup.number().required("Chargeable weight required").positive(),
  rate: Yup.number().required("Rate is required"),
  tax: Yup.string().required("Tax selection required"),
  charges: Yup.array().of(
    Yup.object().shape({
      chargeID: Yup.string().required(),
      amount: Yup.number()
        .typeError("Required")
        .min(0, "Invalid")
        .test(
          "within-range",
          "Amount not within range",
          function (val) {
            const { rangeFrom, rangeTo } = this.parent;
            if (!val) return false;
            return (
              parseFloat(val) >= parseFloat(rangeFrom) &&
              parseFloat(val) <= parseFloat(rangeTo)
            );
          }
        ),
    })
  ),
});

export default function Add1019Page() {
  const [loading, setLoading] = useState(false);
  const [rows, setRows] = useState<any[]>([]);
  const [charges, setCharges] = useState<ChargeRow[]>([]);
  const [modes, setModes] = useState<{ label: string; value: string }[]>([]);
  const [services, setServices] = useState<{ label: string; value: string }[]>(
    []
  );
  const [taxes, setTaxes] = useState<{ label: string; value: string }[]>([]);
  const [message, setMessage] = useState("");
  const Branchcode = sessionStorage.getItem("BranchCode");

  useEffect(() => {
    (async () => {
      try {
        const { data } = await api.get(`Add_1019/pending?branchCode=${"MAIN"}`);
        setRows(data.rows || []);
      } catch {
        setMessage("Failed to fetch pending records");
      }
    })();

    (async () => {
      try {
        const { data } = await api.get("Add_1019/service-modes");

        const mapped = data.map((b: any) => ({
          label: b.branchName,
          value: b.branchCode,
        }));
        setModes(mapped || []);
      } catch { }
    })();
  }, []);

  const handleSearch = async (
    docketNo: string,
    setValues: any,
    branchCode: string
  ) => {
    if (docketNo.length < 8) {
      setMessage("Docket No must be at least 8 characters");
      return;
    }
    setLoading(true);
    try {
      const { data } = await api.post("Add_1019/search", {
        docketNo,
        branchCode: "MAIN",
      });

      if (!data.success) {
        setMessage(data.message || "Error while searching docket");
        return;
      }

      setMessage("");
      const d = data.data;
      setValues({
        searchDocket: "",
        docketNo: d.docketNo,
        date: d.date,
        origin: d.origin,
        destination: d.destination,
        basis: d.basis,
        consignor: d.consignor,
        consignee: d.consignee,
        billing: d.billing,
        billingGSTIN: d.customerGSTIN,
        actualWeight: d.actualWeight,
        chargeWeight: d.chargeableWeight,
        mode: d.mode,
        serviceType: d.serviceMode,
        tax: "",
        rate: "",
        charges: d.charges || [],
        total: d.totalSumValue || "",
      });
      setCharges(d.charges || []);
    } catch {
      setMessage("Search request failed");
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async (values: FreightForm) => {
    setLoading(true);
    try {
      const { data } = await api.post("/add-1019/update", values);
      if (data.error) {
        setMessage(data.error);
        return;
      }
      setMessage("Freight updated successfully");
      const p = await api.get("/add-1019/pending");
      setRows(p.data.rows || []);
    } catch {
      setMessage("Update failed");
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Add 1019 - Freight Update">
      {loading && <Loader />}
      <div className="p-6">
        <Formik<FreightForm>
          initialValues={{
            searchDocket: "",
            docketNo: "",
            date: "",
            origin: "",
            destination: "",
            basis: "",
            consignor: "",
            consignee: "",
            billing: "",
            billingGSTIN: "",
            actualWeight: "",
            chargeWeight: "",
            mode: "",
            serviceType: "",
            tax: "",
            rate: "",
            charges: [],
            total: "",
          }}
          validationSchema={schema}
          onSubmit={(values) => handleUpdate(values)}
        >
          {({ handleSubmit, values, setFieldValue, setValues, resetForm }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              {/* Search Row */}
              <Grid container className={styles.Main_grid}>
                <Grid size={{ xs: 12, sm: 6, md: 3 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>Search Docket</FieldLabel>
                    <CustomInput
                      name="searchDocket"
                      placeholder="Enter Docket No"
                      sizes="medium"
                    />
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1 }} className={styles.Sub_grid}>
                  <div className={styles.Btndiv1}>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleSearch(values.searchDocket, setValues)}
                    >
                      Search
                    </CustomButton>
                  </div>
                </Grid>
                <Grid size={{ xs: 12, sm: 6, md: 1 }} className={styles.Sub_grid}>
                  <div className={styles.Reset_btn}>
                    <CustomButton type="button" sizes="medium" onClick={() => resetForm()}>
                      Reset
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>

              {/* Docket Details */}
              {values.docketNo && (
                <>
                  <Grid container className={styles.Main_grid} style={{ marginTop: 16 }}>
                    {[
                      { label: "Docket No", name: "docketNo" },
                      { label: "Date", name: "date" },
                      { label: "From", name: "origin" },
                      { label: "To", name: "destination" },
                      { label: "Basis", name: "basis" },
                      { label: "Customer GSTIN", name: "billingGSTIN" },
                      { label: "Consignor", name: "consignor" },
                      { label: "Consignee", name: "consignee" },
                      { label: "Billing Party", name: "billing" },
                      { label: "Actual Weight", name: "actualWeight" },
                    ].map((f) => (
                      <Grid key={f.name} size={{ xs: 12, sm: 6, md: 3 }} className={styles.Sub_grid}>
                        <div className={styles.input_div}>
                          <FieldLabel>{f.label}</FieldLabel>
                          <CustomInput name={f.name} disabled sizes="medium" />
                        </div>
                      </Grid>
                    ))}
                  </Grid>

                  {/* Mode / Service / Tax */}
                  <Grid container className={styles.Main_grid} style={{ marginTop: 16 }}>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                      <FieldLabel>Mode</FieldLabel>
                      <CustomSelect
                        name="mode"
                        sizes="medium"
                        options={[{ label: "Select", value: "" }, ...modes]}
                        onChange={async (e: any) => {
                          setFieldValue("mode", e.target.value);
                          const { data } = await api.get("/add-1019/service-types", {
                            params: { mode: e.target.value },
                          });
                          setServices(data || []);
                        }}
                      />
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                      <FieldLabel>Service Type</FieldLabel>
                      <CustomSelect
                        name="serviceType"
                        sizes="medium"
                        options={[{ label: "Select", value: "" }, ...services]}
                        onChange={async (e: any) => {
                          setFieldValue("serviceType", e.target.value);
                          const { data } = await api.get("/add-1019/taxes", {
                            params: {
                              mode: values.mode,
                              origin: values.origin,
                              destination: values.destination,
                              gstin: values.billingGSTIN,
                            },
                          });
                          setTaxes(data || []);
                        }}
                      />
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                      <FieldLabel>Tax</FieldLabel>
                      <CustomSelect
                        name="tax"
                        sizes="medium"
                        options={[{ label: "Select", value: "" }, ...taxes]}
                      />
                    </Grid>
                  </Grid>

                  {/* Weights + Rate */}
                  <Grid container className={styles.Main_grid} style={{ marginTop: 16 }}>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                      <FieldLabel>Chargeable Weight</FieldLabel>
                      <CustomInput name="chargeWeight" type="number" sizes="medium" />
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                      <FieldLabel>Rate</FieldLabel>
                      <CustomInput name="rate" type="number" sizes="medium" />
                    </Grid>
                  </Grid>

                  {/* Charges Grid */}
                  <Grid container className={styles.Main_grid} style={{ marginTop: 16 }}>
                    <Grid size={{ xs: 12 }} className={styles.Sub_grid}>
                      <FieldArray
                        name="charges"
                        render={() => (
                          <div>
                            {(values.charges || []).map((c, i) => (
                              <Grid container key={i} spacing={2}>
                                <Grid size={{ xs: 12, sm: 6, md: 6 }}>
                                  <FieldLabel>{c.chargeDesc}</FieldLabel>

                                </Grid>
                                <Grid size={{ xs: 12, sm: 6, md: 6 }}>
                                  <FieldLabel>Amount</FieldLabel>
                                  <CustomInput
                                    name={`charges.${i}.amount`}
                                    type="number"
                                    sizes="medium"
                                    onChange={(e: any) => {
                                      setFieldValue(`charges.${i}.amount`, e.target.value);
                                      const sum = values.charges.reduce(
                                        (acc, c: any) => acc + (Number(c.amount) || 0),
                                        0
                                      );
                                      setFieldValue("total", String(sum));
                                    }}
                                  />
                                </Grid>
                              </Grid>
                            ))}
                          </div>
                        )}
                      />
                    </Grid>
                  </Grid>

                  {/* Total + Update */}
                  <Grid container className={styles.Main_grid} style={{ marginTop: 16 }}>
                    <Grid size={{ xs: 12, sm: 6, md: 4 }}>
                      <FieldLabel>Total</FieldLabel>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }}>
                      <CustomButton type="submit" sizes="medium">
                        Freight Update
                      </CustomButton>
                    </Grid>
                  </Grid>
                </>
              )}
            </Form>
          )}
        </Formik>

        {/* Pending Freight Grid */}
        <Grid container style={{ marginTop: 32 }}>
          <Grid size={{ xs: 12 }}>
            <div className="bg-red-600 text-white p-2 text-center font-bold">
              DWB Pending for Updation
            </div>
            <Datatabel Rowdata={rows} />
          </Grid>
        </Grid>
      </div>
    </MainLayout>
  );
}
