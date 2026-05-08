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

const validationSchema = Yup.object({
  challanNo: Yup.string().required("Please Enter Challan No !"),
  tcsNo: Yup.string().required("Please Enter TCS No !"),
});

const AddChallanToTCS = () => {
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const handleSubmit = async (values: any, { resetForm }: any) => {
    setMessage("");
    setLoading(true);

    try {
      const payload = {
        challanNo: values.challanNo,
        tcsNo: values.tcsNo,
      };

      const res = await api.post("tcs/add-challan", payload);

      alert(res.data.message);

      resetForm();
    } catch (err: any) {
      const apiMessage =
        err?.response?.data?.message ||
        "Failed to update Challan in TCS !";

      setMessage(apiMessage);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Add Challan to TCS</h2>

        <Formik
          initialValues={{
            challanNo: "",
            tcsNo: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ resetForm, isSubmitting }) => (
            <Form>
              {/* Validation / Error Message (divMsg equivalent) */}
              {message && (
                <div className={styles.message}>
                  {message}
                </div>
              )}

              {/* Form Row */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Challan No</FieldLabel>
                  <CustomInput
                    name="challanNo"
                    placeholder="Enter Challan No"
                  />
                </div>

                <div>
                  <FieldLabel>TCS No</FieldLabel>
                  <CustomInput
                    name="tcsNo"
                    placeholder="Enter TCS No"
                  />
                </div>
              </div>

              {/* Buttons */}
              <div className={styles.buttonRow}>
                <CustomButton type="submit" disabled={isSubmitting}>
                  Save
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

export default AddChallanToTCS;
