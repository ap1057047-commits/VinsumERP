"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";
import api from "@/lib/api";

type Option = {
  value: string;
  label: string;
};

type GridRow = {
  requirement_Type: string;
  requirement_Name: string;
  createdOn?: string;
};

const validationSchema = Yup.object({
  requirementType: Yup.string().required(
    "Please Select the Requirement Type !!"
  ),
  requirementName: Yup.string().required(
    "Please Enter the Requirement !!"
  ),
});

const BranchRequirementMasterPage = () => {
  const [requirementTypes, setRequirementTypes] = useState<Option[]>([]);
  const [rows, setRows] = useState<GridRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  useEffect(() => {
    loadRequirementTypes();
    loadGrid();
  }, []);

  const loadRequirementTypes = async () => {
    setLoading(true);
    const res = await api.get("/branch-requirement/types");

    const options = res.data.map((x: any) => ({
      value: x.requirement_Type,
      label: x.requirement_Type,
    }));

    setRequirementTypes(options);
    setLoading(false);
  };

  const loadGrid = async () => {
    setLoading(true);
    const res = await api.get("/branch-requirement");
    setRows(res.data);
    setLoading(false);
  };

  const handleSubmit = async (values: any, { resetForm }: any) => {
    setMessage("");
    setLoading(true);

    try {
      const res = await api.post("/branch-requirement", {
        requirementType: values.requirementType,
        requirementName: values.requirementName,
        createdBy: "ADMIN",
      });

      if (res.data.message === "Success") {
        alert("Data Saved Successfully !");
        resetForm();
        loadGrid();
      } else {
        setMessage("Unable to Save Data !");
      }
    } catch (err) {
      console.error(err);
      setMessage("Unable to Save Data !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>
          Branch Requirement Master
        </h2>

        <Formik
          initialValues={{
            requirementType: "",
            requirementName: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => (
            <Form className={styles.formBox}>
              {message && (
                <div className={styles.message}>
                  {message}
                </div>
              )}

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Requirement Type</FieldLabel>
                  <select
                    name="requirementType"
                    className={styles.dropdown}
                    value={values.requirementType}
                    onChange={(e) =>
                      setFieldValue("requirementType", e.target.value)
                    }
                  >
                    {requirementTypes.map((r) => (
                      <option key={r.value} value={r.value}>
                        {r.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Requirement Name</FieldLabel>
                  <CustomInput
                    name="requirementName"
                    placeholder="Enter Requirement"
                  />
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Save
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        <div className={styles.gridWrapper}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Requirement Type</th>
                <th>Requirement Name</th>
                <th>Created On</th>
              </tr>
            </thead>
            <tbody>
              {rows.length === 0 && (
                <tr>
                  <td colSpan={3} className={styles.noData}>
                    -- No Data Found --
                  </td>
                </tr>
              )}

              {rows.map((r, idx) => (
                <tr key={idx}>
                  <td>{r.requirement_Type}</td>
                  <td>{r.requirement_Name}</td>
                  <td>{r.createdOn ? r.createdOn.split('T')[0] : ''}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default BranchRequirementMasterPage;
