"use client";

import { useState } from "react";
import { Grid } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

export default function UploadFleetExp() {
  const [loading, setLoading] = useState(false);
  const [tableData, setTableData] = useState<any[]>([]);
  const [duplicates, setDuplicates] = useState<any[]>([]);
  const [page, setPage] = useState(0);

  const handleUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    if (!e.target.files?.length) return;
    const file = e.target.files[0];

    const formData = new FormData();
    formData.append("file", file);

    setLoading(true);
    const res = await fetch("/api/reports/upload-fleet-exp", {
      method: "POST",
      body: formData,
    });
    const data = await res.json();
    setTableData(data.inserted || []);
    setDuplicates(data.duplicates || []);
    setLoading(false);
  };

  const fetchTodayData = async () => {
    setLoading(true);
    const res = await fetch("/api/reports/upload-fleet-exp");
    const data = await res.json();
    setTableData(data.data || []);
    setLoading(false);
  };

  return (
    <MainLayout heading="Upload Fleet Expense Details">
      <div className="p-6">
        {loading && <Loader />}

        <Grid
          className={styles.Main_grid}
          container
          rowSpacing={1}
          columnSpacing={{ xs: 1, sm: 2, md: 1 }}
        >
          <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 6 }}>
            <div className={styles.input_div}>
              <FieldLabel>Upload Excel File :</FieldLabel>
              <input
                type="file"
                accept=".xls,.xlsx"
                onChange={handleUpload}
              />
            </div>
          </Grid>

          <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
            <div className={styles.Btndiv}>
              <FieldLabel> </FieldLabel>
              <CustomButton sizes="medium" onClick={fetchTodayData}>
                Show Today’s Records
              </CustomButton>
            </div>
          </Grid>
        </Grid>

        {tableData.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Uploaded Records</FieldLabel>
            <Datatabel
              Rowdata={tableData}
              ColumnData={Object.keys(tableData[0] || {}).map((key) => ({
                id: key,
                label: key,
              }))}
              total={tableData.length}
              page={page}
              pageSize={10}
              onPageChange={(p) => setPage(p)}
            />
          </div>
        )}

        {duplicates.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Duplicate Records</FieldLabel>
            <Datatabel
              Rowdata={duplicates}
              ColumnData={Object.keys(duplicates[0] || {}).map((key) => ({
                id: key,
                label: key,
              }))}
              total={duplicates.length}
              page={0}
              pageSize={10}
            />
          </div>
        )}
      </div>
    </MainLayout>
  );
}
