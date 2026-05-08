"use client";

import React, { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";
import api from "@/lib/api";
import { useAppSelector } from "@/store/hooks";

const validationSchema = Yup.object({
  type: Yup.string().required("Please select Type"),
  groupInvoiceNumber: Yup.string().required(
    "Please Enter Group Invoice Number"
  ),
});

const CancelEInvoicePage = () => {
  const {userDetail} = useAppSelector((state) => state.auth);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const handleSubmit = async (values: any, { resetForm }: any) => {
    setMessage("");
    setLoading(true);

    try {
      const payload = {
        type: values.type,
        groupInvoiceNumber: values.groupInvoiceNumber,
        userCode: userDetail?.userCode
      };

      const res = await api.post("einvoice/cancel", payload);

      alert(res.data.message || "E-Invoice Successfully Cancel");

      resetForm();
    } catch (err: any) {
      const apiMessage =
        err?.response?.data?.message || "Validation :- Not Done !";

      setMessage(apiMessage);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Cancel E-Invoice</h2>

        <Formik
          initialValues={{
            type: "BILL",
            groupInvoiceNumber: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue, resetForm, isSubmitting }) => (
            <Form>
              {message && (
                <div className={styles.message}>
                  {message}
                </div>
              )}

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Type</FieldLabel>

                  <div className="flex gap-6 mt-2">
                    <label className={styles.radioLabel}>
                      <input
                        type="radio"
                        name="type"
                        value="BILL"
                        checked={values.type === "BILL"}
                        onChange={() => setFieldValue("type", "BILL")}
                      />
                      <span>BILL</span>
                    </label>

                    <label className={styles.radioLabel}>
                      <input
                        type="radio"
                        name="type"
                        value="CREDITNOTE"
                        checked={values.type === "CREDITNOTE"}
                        onChange={() =>
                          setFieldValue("type", "CREDITNOTE")
                        }
                      />
                      <span>CREDIT NOTE</span>
                    </label>
                  </div>
                </div>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>
                    {values.type === "BILL"
                      ? "Group Invoice Number"
                      : "Credit Note Number"}
                  </FieldLabel>
                  <CustomInput
                    name="groupInvoiceNumber"
                    placeholder="Enter Number"
                  />
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit" disabled={isSubmitting}>
                  Cancel E-Invoice
                </CustomButton>

                <CustomButton
                  type="button"
                  onClick={() => {
                    resetForm();
                    setMessage("");
                  }}
                >
                  Reset
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default CancelEInvoicePage;
