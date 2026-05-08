"use client";

import { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type ContactRow = {
  branch: string;
  userName: string;
  dept: string;
  phone: string;
  correctBranch: string;
  correctUserName: string;
  correctDept: string;
  correctPhone: string;
};

export default function UserContactDetail() {
  const [loading, setLoading] = useState(false);
  const [tableData, setTableData] = useState<ContactRow[]>([]);
  const [page, setPage] = useState(0);

  const initialValues = { branch: "", userName: "" };

  const validationSchema = Yup.object({
    branch: Yup.string(),
    userName: Yup.string(),
  });

  const handleSubmit = async (values: typeof initialValues) => {
    setLoading(true);
    const res = await fetch("/api/reports/user-contact-detail", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    setTableData(data.data || []);
    setLoading(false);
  };

  const handleSave = async () => {
    setLoading(true);
    const res = await fetch("/api/reports/user-contact-detail", {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ updates: tableData }),
    });
    await res.json();
    setLoading(false);
    alert("Saved Successfully");
  };

  return (
    <MainLayout heading="User Contact Detail">
      <div className="p-6">
        {loading && <Loader />}

        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {() => (
            <Form>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={1}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 1.5 }} />

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Branch :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="branch"
                      options={[
                        { value: "", label: "All" },
                        { value: "BR001", label: "BR001 - Head Office" },
                        { value: "BR002", label: "BR002 - Depot" },
                      ]}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>User Name :</FieldLabel>
                    <CustomInput
                      sizes="medium"
                      name="userName"
                      placeholder="Enter username"
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Show
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        <div style={{ marginTop: "2rem" }}>
          <FieldLabel>Contact Records</FieldLabel>
          <Datatabel
            Rowdata={tableData.map((item) => ({
              branch: item.branch,
              userName: item.userName,
              dept: item.dept,
              phone: item.phone,
              correctBranch: item.correctBranch,
              correctUserName: item.correctUserName,
              correctDept: item.correctDept,
              correctPhone: item.correctPhone,
            }))}
            ColumnData={[
              { id: "branch", label: "Branch" },
              { id: "userName", label: "User Name" },
              { id: "dept", label: "Department" },
              { id: "phone", label: "Phone" },
              { id: "correctBranch", label: "Correct Branch" },
              { id: "correctUserName", label: "Correct User Name" },
              { id: "correctDept", label: "Correct Dept" },
              { id: "correctPhone", label: "Correct Phone" },
            ]}
            total={tableData.length}
            page={page}
            pageSize={10}
            onPageChange={(p) => setPage(p)}
          />
        </div>

        {tableData.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <CustomButton onClick={handleSave} sizes="medium">
              Save
            </CustomButton>
          </div>
        )}
      </div>
    </MainLayout>
  );
}
