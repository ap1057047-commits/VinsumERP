"use client";
import React, { useState } from "react";
import { Grid, TextField } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import { MainLayout } from "@/components/Layout/MainLayout";
import Loader from "@/components/Uiparts/Loader";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import styles from "./style.module.css";
import api from "@/lib/api";

type Option = { label: string; value: string };
type BranchRow = {
  branchCode: string;
  branchName: string;
  zone: string;
  assigned: boolean;
};

type FormValues = {
  employee: string;
  role: string;
};

const schema = Yup.object({
  employee: Yup.string().required("Employee is required"),
  role: Yup.string().required("Role is required"),
});

export default function BranchAccessPage() {
  const [loading, setLoading] = useState(false);
  const [roles, setRoles] = useState<Option[]>([]);
  const [branches, setBranches] = useState<BranchRow[]>([]);

  // Fetch roles when employee selected
  const searchEmployee = async (searchTerm: string) => {
    try {
      const res = await api.get(`/BranchAccess/search-employee`, {
        params: { searchTerm },
      });
      const mapped = res.data?.map((r: any) => ({
        label: r.roleName,
        value: r.roleId,
      }));
      fetchRoles(mapped);
      return res.data || [];
    } catch (err) {
      console.error("Error searching employees", err);
      return [];
    }
  };
  const fetchRoles = async (employeeCode: string) => {
    try {
      const res = await api.get(`/BranchAccess/employee-roles/${employeeCode}`);
      const mapped = res.data?.map((r: any) => ({
        label: r.roleName,
        value: r.roleId,
      }));
      setRoles(mapped || []);
    } catch (err) {
      console.error("Error fetching roles", err);
      setRoles([]);
    }
  };

  // Fetch branch grid
  const fetchBranches = async (employeeCode: string, roleId: string) => {
    setLoading(true);
    try {
      const res = await api.get("BranchAccess/branch-access", {
        params: { employeeCode, roleId },
      });
      setBranches(res.data?.branches || []);
    } catch (err) {
      alert("Failed to load branches");
    } finally {
      setLoading(false);
    }
  };

  // Update access
  const updateAccess = async (employeeCode: string, roleId: string) => {
    setLoading(true);
    try {
      const res = await api.post("BranchAccess/update-access", {
        employeeCode,
        roleId,
        branches,
      });
      alert(res.data?.message || "Updated successfully!");
      await fetchBranches(employeeCode, roleId);
    } catch (err) {
      alert("Failed to update access");
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Branch Access">
      {loading && <Loader />}
      <div className="p-6">
        <Formik<FormValues>
          initialValues={{ employee: "", role: "" }}
          validationSchema={schema}
          onSubmit={async (values) => {
            const employeeCode = values.employee.split(">")[0];
            await fetchBranches(employeeCode, values.role);
          }}
        >
          {({ handleSubmit, values, setFieldValue }) => (
            <Form 
            className={styles.form}
            
            onSubmit={handleSubmit}>
              <Grid
                container
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
                className={styles.Main_grid}
              >
                {/* Employee Input */}
                <Grid
                  size={{ xs: 12, sm: 6, md: 4 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Employee</FieldLabel>
                    <TextField
                      name="employee"
                      placeholder="Search employee..."
                      onBlur={async (e: any) => {
                        const empText = e.target.value;
                        setFieldValue("employee", empText);
                        const employeeCode = empText.split(">")[0];
                        if (employeeCode) await fetchRoles(employeeCode);
                      }}
                    />
                  </div>
                </Grid>

                {/* Role Select */}
                <Grid
                  size={{ xs: 12, sm: 6, md: 3 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Role</FieldLabel>
                    <CustomSelect
                      name="role"
                      sizes="medium"
                      options={roles}
                      onChange={(e: any) => {
                        setFieldValue("role", e.target.value);
                      }}
                    />
                  </div>
                </Grid>

                {/* Show Branches Button */}
                <Grid
                  size={{ xs: 12, sm: 6, md: 2 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.Btndiv1}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show Branches
                    </CustomButton>
                  </div>
                </Grid>

                {/* Update Button */}
                <Grid
                  size={{ xs: 12, sm: 6, md: 2 }}
                  className={styles.Sub_grid}
                >
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={async () => {
                        const employeeCode = values.employee.split(">")[0];
                        await updateAccess(employeeCode, values.role);
                      }}
                    >
                      Update Access
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {/* Branches Grid */}
        {branches.length > 0 && (
          <Grid
            container
            rowSpacing={2}
            columnSpacing={{ xs: 1, sm: 2, md: 1 }}
          >
            <Grid size={{ xs: 12 }}>
              <div className={styles.input_div}>
                <FieldLabel>Branch Access</FieldLabel>
                <Datatabel
                  Rowdata={branches}
                  editable={true}
                  onRowChange={(updatedRows) => setBranches(updatedRows)}
                />
              </div>
            </Grid>
          </Grid>
        )}
      </div>
    </MainLayout>
  );
}
