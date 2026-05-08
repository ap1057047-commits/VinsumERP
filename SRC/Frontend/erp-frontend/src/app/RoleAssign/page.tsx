"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";
import api from "@/lib/api";
import { useAppDispatch, useAppSelector } from "@/store/hooks";

type RoleOption = {
  roleId: string;
  roleName: string;
};

type MenuRow = {
  mainMenu: string;
  subMenu: string;
  formName: string;
  menu_no: string;
  roleAssign: "Assigned" | "NotAssigned";
};

const validationSchema = Yup.object({
  roleId: Yup.string().required("Please select Role"),
});

const RoleAssignPage = () => {
  const { userDetail } = useAppSelector((state) => state.auth);
  const [roles, setRoles] = useState<RoleOption[]>([]);
  const [menus, setMenus] = useState<MenuRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  useEffect(() => {
    const loadRoles = async () => {
      setLoading(true);
      const res = await api.get("admin/roles");
      setRoles(res.data.data);
      setLoading(false);
    };
    loadRoles();
  }, []);

  const loadMenus = async (roleId: string) => {
    setLoading(true);
    setMessage("");

    const res = await api.get(`admin/roles/${roleId}/menus`);
    setMenus(res.data.data);

    setLoading(false);
  };

  const handleSubmit = async (values: any) => {
    setMessage("");
    setLoading(true);

    try {
      const menuIds = menus
        .filter((m) => m.roleAssign === "Assigned")
        .map((m) => m.menu_no);

      await api.post("admin/roles/assign", {
        roleId: values.roleId,
        menuIds,
        userCode: userDetail?.userCode
      });

      alert("Record Saved");
      window.location.reload();
    } catch (err: any) {
      setMessage(
        err?.response?.data?.message ||
        "Failed to save role assignment!"
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Role Assign</h2>

        <Formik
          initialValues={{ roleId: "" }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => (
            <Form>
              {message && (
                <div className={styles.message}>
                  {message}
                </div>
              )}

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Select Role</FieldLabel>
                  <select
                    value={values.roleId}
                    onChange={(e) => {
                      const val = e.target.value;
                      setFieldValue("roleId", val);
                      if (val) loadMenus(val);
                      else setMenus([]);
                    }}
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    {roles.map((r) => (
                      <option key={r.roleId} value={r.roleId}>
                        {r.roleName}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {menus.length > 0 && (
                <div className={styles.tableWrapper}>
                  <table className={styles.table}>
                    <thead>
                      <tr>
                        <th>Main Menu</th>
                        <th>Sub Menu</th>
                        <th>Form Name</th>
                        <th>Status</th>
                        <th>Select</th>
                      </tr>
                    </thead>
                    <tbody>
                      {menus.map((row, idx) => (
                        <tr
                          key={idx}
                          className={
                            row.roleAssign === "Assigned"
                              ? styles.assignedRow
                              : ""
                          }
                        >
                          <td>{row.mainMenu}</td>
                          <td>{row.subMenu}</td>
                          <td>{row.formName}</td>
                          <td>{row.roleAssign}</td>
                          <td>
                            <input
                              type="checkbox"
                              checked={row.roleAssign === "Assigned"}
                              onChange={(e) => {
                                const updated = [...menus];
                                updated[idx].roleAssign = e.target.checked
                                  ? "Assigned"
                                  : "NotAssigned";
                                setMenus(updated);
                              }}
                            />
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}

              {menus.length > 0 && (
                <div className={styles.buttonRow}>
                  <CustomButton type="submit">
                    Save
                  </CustomButton>
                </div>
              )}
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default RoleAssignPage;
