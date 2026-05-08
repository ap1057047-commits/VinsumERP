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
import api from "@/lib/api";
import styles from "./style.module.css";

const validationSchema = Yup.object().shape({
  currentPassword: Yup.string().required("Current password is required"),
  newPassword: Yup.string()
    .required("New password is required")
    .min(5, "Password must be at least 5 characters")
    .notOneOf(["12345"], "New password cannot be the default password"),
  confirmPassword: Yup.string()
    .required("Confirm password is required")
    .oneOf([Yup.ref("newPassword")], "Passwords must match"),
});

export default function ChangePasswordPage() {
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (values: any, { resetForm }: any) => {
    setLoading(true);
    try {
      const res = await api.post("ChangePassword/change", values);
      alert(res.data?.message || "Password changed successfully");
      resetForm();
    } catch (err: any) {
      alert(err.response?.data?.message || "Failed to change password");
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Change Password">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{
            currentPassword: "",
            newPassword: "",
            confirmPassword: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, handleSubmit, setFieldValue }) => (
            <Form className={styles.form} onSubmit={handleSubmit}>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3.2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Current Password</FieldLabel>
                    <CustomInput
                      name="currentPassword"
                      sizes="medium"
                      type="password"
                      placeholder="Enter Current Password"
                      value={values.currentPassword}
                      onChange={(e: any) =>
                        setFieldValue("currentPassword", e.target.value)
                      }
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3.2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>New Password</FieldLabel>
                    <CustomInput
                      name="newPassword"
                      sizes="medium"
                      type="password"
                      placeholder="Enter New Password"
                      value={values.newPassword}
                      onChange={(e: any) =>
                        setFieldValue("newPassword", e.target.value)
                      }
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 3.2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Confirm Password</FieldLabel>
                    <CustomInput
                      name="confirmPassword"
                      sizes="medium"
                      type="password"
                      placeholder="Confirm New Password"
                      value={values.confirmPassword}
                      onChange={(e: any) =>
                        setFieldValue("confirmPassword", e.target.value)
                      }
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 6, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Change Password
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
