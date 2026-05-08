"use client";
import React, { useState, useEffect } from "react";
import { Grid } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

import api from "@/lib/api";
import styles from "./style.module.css";

type Option = { label: string; value: string };

const schema = Yup.object({
  dwbNo: Yup.string().required("Enter Docket Number"),
  billBranch: Yup.string().required("Select Bill Branch"),
  billCustomer: Yup.string().required("Select Billing Customer"),
});

export default function OtherBillingPartyChangePage() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<Option[]>([]);
  const [customers, setCustomers] = useState<Option[]>([]);
  const [rows, setRows] = useState<any[]>([]);
  const [showUpdate, setShowUpdate] = useState(false);

  useEffect(() => {
    (async () => {
      try {
        const res = await api.get("OtherBillingPartyChange/branches");
        setBranches(
          res.data?.map((b: any) => ({
            label: `${b.branchCode} > ${b.branchName}`,
            value: b.branchCode,
          })) || []
        );
      } catch (err: any) {
        console.error("Branch load error:", err.message);
      }
    })();
  }, []);

  const handleSearch = async (values: any, { setFieldValue }: any) => {
    setLoading(true);
    try {
      const res = await api.get("OtherBillingPartyChange/search", {
        params: { dwbNo: values.dwbNo },
      });
      setRows(res.data?.data || []);

      if (res.data?.data?.length > 0) {
        setShowUpdate(true);
      }
    } catch (err: any) {
      alert("Search error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleCustomerLoad = async (branchCode: string) => {
    try {
      const res = await api.get("OtherBillingPartyChange/customers", {
        params: { branch: branchCode },
      });
      setCustomers(
        res.data?.map((c: any) => ({
          label: `${c.customerName} > ${c.customerCode}`,
          value: c.customerCode,
        })) || []
      );
    } catch (err: any) {
      console.error("Customer load error:", err.message);
    }
  };

  const handleUpdate = async (values: any) => {
    setLoading(true);
    try {
      await api.post("OtherBillingPartyChange/update", values);
      alert("Billing Party updated successfully ✅");
      setShowUpdate(false);
      setRows([]);
    } catch (err: any) {
      alert("Update error: " + err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Other Billing Party Change">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ dwbNo: "", billBranch: "", billCustomer: "" }}
          validationSchema={schema}
          onSubmit={handleSearch}
        >
          {({ handleSubmit, values, setFieldValue }) => (
            <Form onSubmit={handleSubmit} className={styles.form}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <FieldLabel>Docket No</FieldLabel>
                  <CustomInput name="dwbNo" sizes="medium" placeholder="Enter Docket No(s)" />
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Search
                    </CustomButton>
                  </div>
                </Grid>

                {showUpdate && (
                  <>
                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                      <FieldLabel>Bill Branch</FieldLabel>
                      <CustomSelect
                        name="billBranch"
                        options={branches}
                        sizes="medium"
                        onChange={(val: any) => {
                          setFieldValue("billBranch", val?.target?.value);
                          handleCustomerLoad(val?.target?.value);
                        }}
                      />
                    </Grid>

                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3 }}>
                      <FieldLabel>Billing Customer</FieldLabel>
                      <CustomSelect
                        name="billCustomer"
                        options={customers}
                        sizes="medium"
                      />
                    </Grid>

                    <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                      <div className={styles.Btndiv}>
                        <FieldLabel>{" "}</FieldLabel>
                        <CustomButton
                          type="button"
                          sizes="medium"
                          onClick={() => handleUpdate(values)}
                        >
                          Update
                        </CustomButton>
                      </div>
                    </Grid>
                  </>
                )}
              </Grid>
            </Form>
          )}
        </Formik>

        {rows.length > 0 && (
          <Grid
            className={styles.Main_grid}
            container
            style={{ marginTop: 16 }}
          >
            <Grid className={styles.Sub_grid} size={{ xs: 12 }}>
              <FieldLabel>Result</FieldLabel>
              <Datatabel Rowdata={rows} />
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
