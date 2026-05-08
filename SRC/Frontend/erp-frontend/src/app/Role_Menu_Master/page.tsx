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

type Option = {
  value: string;
  label: string;
};

type RoleRow = {
  roleId: string;
  roleDept: string;
  roleName: string;
  checked: boolean;
};

const validationSchema = Yup.object({
  mainMenu: Yup.string().required("Please Select a Main Menu !"),
});

const RoleMenuMasterPage = () => {
  const [mainMenus, setMainMenus] = useState<Option[]>([]);
  const [subMenus, setSubMenus] = useState<Option[]>([]);
  const [childMenus, setChildMenus] = useState<Option[]>([]);
  const [roles, setRoles] = useState<RoleRow[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  /* Page_Load */
  useEffect(() => {
    init();
  }, []);

  const init = async () => {
    setLoading(true);

    /**
     * GET /api/admin/role-menu/init
     */
    await new Promise((r) => setTimeout(r, 600));

    setMainMenus([
      { value: "", label: "Select" },
      { value: "1", label: "Dashboard" },
      { value: "2", label: "Masters" },
      { value: "NEW", label: "New Main Menu" },
    ]);

    setRoles([
      {
        roleId: "1",
        roleDept: "IT",
        roleName: "Admin",
        checked: false,
      },
      {
        roleId: "2",
        roleDept: "OPS",
        roleName: "User",
        checked: false,
      },
    ]);

    setLoading(false);
  };

  const loadSubMenus = async (mainMenu: string) => {
    setLoading(true);

    /**
     * GET /api/admin/role-menu/submenus?mainMenu=
     */
    await new Promise((r) => setTimeout(r, 400));

    setSubMenus([
      { value: "", label: "Select" },
      { value: "10", label: "User Master" },
      { value: "NEW", label: "New Sub Menu" },
    ]);

    setChildMenus([]);
    setLoading(false);
  };

  const loadChildMenus = async (mainMenu: string, subMenu: string) => {
    setLoading(true);

    /**
     * GET /api/admin/role-menu/children
     */
    await new Promise((r) => setTimeout(r, 400));

    setChildMenus([
      { value: "", label: "Select" },
      { value: "100", label: "Create User" },
      { value: "NEW", label: "New Menu" },
    ]);

    setLoading(false);
  };

  const handleSubmit = async (values: any) => {
    setMessage("");
    setLoading(true);

    /**
     * POST /api/admin/role-menu/save
     */
    await new Promise((r) => setTimeout(r, 1200));

    alert("Record Saved !");
    window.location.reload();
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Role Menu Master</h2>

        {message && <div className={styles.message}>{message}</div>}

        <Formik
          initialValues={{
            mainMenu: "",
            subMenu: "",
            childMenu: "",
            menuName: "",
            menuUrl: "",
            access: "Y",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => {
            const isNewMain = values.mainMenu === "NEW";
            const isNewSub = values.subMenu === "NEW";
            const isNewChild = values.childMenu === "NEW";

            return (
              <Form>
                {/* Menu hierarchy */}
                <div className={styles.formGrid}>
                  <div>
                    <FieldLabel>Main Menu</FieldLabel>
                    <select
                      className={styles.dropdown}
                      value={values.mainMenu}
                      onChange={(e) => {
                        setFieldValue("mainMenu", e.target.value);
                        setFieldValue("subMenu", "");
                        setFieldValue("childMenu", "");
                        loadSubMenus(e.target.value);
                      }}
                    >
                      {mainMenus.map((m) => (
                        <option key={m.value} value={m.value}>
                          {m.label}
                        </option>
                      ))}
                    </select>
                  </div>

                  {values.mainMenu && values.mainMenu !== "NEW" && (
                    <div>
                      <FieldLabel>Sub Menu</FieldLabel>
                      <select
                        className={styles.dropdown}
                        value={values.subMenu}
                        onChange={(e) => {
                          setFieldValue("subMenu", e.target.value);
                          setFieldValue("childMenu", "");
                          loadChildMenus(
                            values.mainMenu,
                            e.target.value
                          );
                        }}
                      >
                        {subMenus.map((s) => (
                          <option key={s.value} value={s.value}>
                            {s.label}
                          </option>
                        ))}
                      </select>
                    </div>
                  )}

                  {values.subMenu &&
                    values.subMenu !== "NEW" && (
                      <div>
                        <FieldLabel>Menu</FieldLabel>
                        <select
                          className={styles.dropdown}
                          value={values.childMenu}
                          onChange={(e) =>
                            setFieldValue(
                              "childMenu",
                              e.target.value
                            )
                          }
                        >
                          {childMenus.map((c) => (
                            <option
                              key={c.value}
                              value={c.value}
                            >
                              {c.label}
                            </option>
                          ))}
                        </select>
                      </div>
                    )}

                  <div>
                    <FieldLabel>Menu Name</FieldLabel>
                    <CustomInput
                      name="menuName"
                      disabled={
                        !isNewMain &&
                        !isNewSub &&
                        !isNewChild
                      }
                    />
                  </div>

                  <div>
                    <FieldLabel>Menu URL</FieldLabel>
                    <CustomInput
                      name="menuUrl"
                      disabled={!isNewChild}
                    />
                  </div>

                  <div>
                    <FieldLabel>Access</FieldLabel>
                    <select
                      className={styles.dropdown}
                      value={values.access}
                      onChange={(e) =>
                        setFieldValue("access", e.target.value)
                      }
                    >
                      <option value="Y">ACTIVE</option>
                      <option value="N">INACTIVE</option>
                    </select>
                  </div>
                </div>

                {/* Roles grid */}
                <div className={styles.tableWrapper}>
                  <table className={styles.table}>
                    <thead>
                      <tr>
                        <th>Select</th>
                        <th>Role ID</th>
                        <th>Department</th>
                        <th>Role Name</th>
                      </tr>
                    </thead>
                    <tbody>
                      {roles.map((r, i) => (
                        <tr key={r.roleId}>
                          <td>
                            <input
                              type="checkbox"
                              checked={r.checked}
                              onChange={(e) => {
                                const copy = [...roles];
                                copy[i].checked =
                                  e.target.checked;
                                setRoles(copy);
                              }}
                            />
                          </td>
                          <td>{r.roleId}</td>
                          <td>{r.roleDept}</td>
                          <td>{r.roleName}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>

                <div className={styles.buttonRow}>
                  <CustomButton type="submit">
                    Submit
                  </CustomButton>
                </div>
              </Form>
            );
          }}
        </Formik>

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default RoleMenuMasterPage;
