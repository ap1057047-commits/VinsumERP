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
import { useAppSelector } from "@/store/hooks";

type Option = {
  value: string;
  label: string;
};

type GridRow = {
  GL_GROUP_CODE: string;
  GL_GROUP_DESC: string;
  SCHEDULE_CODE: string;
  IsActive: string;
  Update_User: string;
  Update_Date: string;
};

const validationSchema = Yup.object({
  nature: Yup.string().required("Validation: Nature Code Required !"),
  schedule: Yup.string().required("Validation: Schedule Code Required !"),
  groupCode: Yup.string().required("Validation: Group Code Required !"),
  glGroupCode: Yup.string().required("Validation: GL Group Code Required !"),
  glGroupDesc: Yup.string().required("Validation: GL Group Desc Required !"),
  status: Yup.string().required("Validation: Active Status Required !"),
});

const GLGroupMasterPage = () => {
  const { userDetail } = useAppSelector((state) => state.auth);
  const [natures, setNatures] = useState<Option[]>([]);
  const [schedules, setSchedules] = useState<Option[]>([]);
  const [groupCodes, setGroupCodes] = useState<Option[]>([]);
  const [gridRows, setGridRows] = useState<GridRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");
  const [isUpdate, setIsUpdate] = useState(false);

  useEffect(() => {
    loadNature();
  }, []);

  const loadNature = async () => {
    setLoading(true);

    const res = await api.get(`/finance/gl/nature`);

    if (res.data) {
      setNatures(res.data);
    } else {
      setMessage(`Something went wrong!`);
    }

    setLoading(false);
  };

  const loadSchedule = async (nature: string) => {
    setSchedules([]);
    setGroupCodes([]);
    setGridRows([]);

    if (!nature) return;

    setLoading(true);

    const res = await api.get(`/finance/gl/schedule?nature=${nature}`);
    if (res.data) {
      setSchedules(res.data);
    } else {
      setMessage(`Something went wrong!`);
    }

    setLoading(false);
  };

  const loadGroupCodes = async (
    nature: string,
    schedule: string,
    setFieldValue: any
  ) => {
    if (!schedule) return;

    setLoading(true);

    const res = await api.get(
      `/finance/gl/group-codes?nature=${nature}&schedule=${schedule}`
    );
    if (res.data) {
      setGroupCodes(res.data.groupCodes);
      setFieldValue("glGroupCode", res.data.newGroupCode);
    } else {
      setMessage(`Something went wrong!`);
    }

    const gridRes = await api.get(
      `/finance/gl/groups?nature=${nature}&schedule=${schedule}`
    );

    if (gridRes.data) {
      setGridRows(gridRes.data);
    } else {
      setMessage(`Something went wrong!`);
    }

    setLoading(false);
  };

  const handleGroupChange = (
    opt: Option,
    setFieldValue: any
  ) => {
    if (opt.label === "Add New Group") {
      setIsUpdate(false);
      setFieldValue("glGroupDesc", "");
    } else {
      setIsUpdate(true);
      setFieldValue("glGroupCode", opt.value);
      setFieldValue("glGroupDesc", opt.label);
    }
  };

  const handleSubmit = async (values: any, { resetForm }: any) => {
    setMessage("");
    setLoading(true);

    try {
      const payload = {
        nature: values.nature,
        schedule: values.schedule,
        groupCode: values.groupCode,
        groupDesc: values.groupDesc,
        status: values.status,
        userCode: userDetail?.userCode,
        isUpdate : isUpdate
      }
      const res = await api.post("/finance/gl/group", payload);

      if (res.data) {
        setMessage(
          `Record Successfully ${isUpdate ? "Updated" : "Inserted"}`
        );
        resetForm();
        setGridRows([]);
      } else {
        setMessage(
          `Something went wrong!`
        );
      }
    } catch {
      setMessage("Operation Failed !");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>GL Account Group Master</h2>

        <Formik
          initialValues={{
            nature: "",
            schedule: "",
            groupCode: "",
            groupDesc: "",
            status: "Y",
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
                  <FieldLabel>Nature Type</FieldLabel>
                  <select
                    value={values.nature}
                    onChange={(e) => {
                      setFieldValue("nature", e.target.value);
                      loadSchedule(e.target.value);
                    }}
                    className={styles.dropdown}
                  >
                    <option value="">Select Nature</option>
                    {natures.map((n) => (
                      <option key={n.value} value={n.value}>
                        {n.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Schedule Code</FieldLabel>
                  <select
                    value={values.schedule}
                    onChange={(e) => {
                      setFieldValue("schedule", e.target.value);
                      loadGroupCodes(
                        values.nature,
                        e.target.value,
                        setFieldValue
                      );
                    }}
                    className={styles.dropdown}
                  >
                    <option value="">Select Schedule Code</option>
                    {schedules.map((s) => (
                      <option key={s.value} value={s.value}>
                        {s.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Group Code</FieldLabel>
                  <select
                    value={values.groupCode}
                    onChange={(e) => {
                      const opt = groupCodes.find(
                        (g) => g.value === e.target.value
                      );
                      setFieldValue("groupCode", e.target.value);
                      if (opt) handleGroupChange(opt, setFieldValue);
                    }}
                    className={styles.dropdown}
                  >
                    <option value="">Select Group Code</option>
                    {groupCodes.map((g) => (
                      <option key={g.value} value={g.value}>
                        {g.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>GL Group Code</FieldLabel>
                  <CustomInput name="glGroupCode" disabled />
                </div>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>GL Group Description</FieldLabel>
                  <CustomInput name="glGroupDesc" />
                </div>

                <div>
                  <FieldLabel>Status</FieldLabel>
                  <select
                    value={values.status}
                    onChange={(e) =>
                      setFieldValue("status", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    <option value="Y">Active</option>
                    <option value="N">Inactive</option>
                  </select>
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit">
                  Submit
                </CustomButton>
              </div>
            </Form>
          )}
        </Formik>

        {/* Grid */}
        {gridRows.length > 0 && (
          <div className={styles.tableWrapper}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {Object.keys(gridRows[0]).map((c) => (
                    <th key={c}>{c.replaceAll("_", " ")}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {gridRows.map((r, i) => (
                  <tr key={i}>
                    {Object.values(r).map((v, j) => (
                      <td key={j}>{v}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default GLGroupMasterPage;
