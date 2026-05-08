"use client";

import { useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type FileRow = {
  fileName: string;
  fileVersion: string;
};

export default function UploadFileToServer() {
  const [loading, setLoading] = useState(false);
  const [files, setFiles] = useState<FileRow[]>([]);
  const [page, setPage] = useState(0);

  const initialValues = {
    file: null as File | null,
    version: "",
    remark: "",
    requestedBy: "",
  };

  const validationSchema = Yup.object({
    file: Yup.mixed().required("File is required"),
    version: Yup.string().required("Version is required"),
    remark: Yup.string().required("Remark is required"),
    requestedBy: Yup.string().required("Requested By is required"),
  });

  const handleSubmit = async (values: typeof initialValues) => {
    if (!values.file) return;

    const payload = new FormData();
    payload.append("file", values.file);
    payload.append("version", values.version);
    payload.append("remark", values.remark);
    payload.append("requestedBy", values.requestedBy);

    setLoading(true);
    try {
      const res = await fetch("/api/reports/upload-file-to-server", {
        method: "POST",
        body: payload,
      });
      const data = await res.json();
      alert(data.message || data.error);
      fetchFiles();
    } catch (err) {
      console.error("Upload failed", err);
    }
    setLoading(false);
  };

  const fetchFiles = async () => {
    setLoading(true);
    try {
      const res = await fetch("/api/reports/upload-file-to-server");
      const data = await res.json();
      setFiles(data.data || []);
    } catch (err) {
      console.error("Fetch failed", err);
    }
    setLoading(false);
  };

  return (
    <MainLayout heading="Upload File To Server">
      <div className="p-6">
        {loading && <Loader />}

        <Formik
          initialValues={initialValues}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ setFieldValue }) => (
            <Form>
              <Grid
                className={styles.Main_grid}
                container
                rowSpacing={1}
                columnSpacing={{ xs: 1, sm: 2, md: 1 }}
              >
                <Grid size={{ xs: 12, sm: 12, md: 1 }} />
                
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>File :</FieldLabel>
                    <input
                      type="file"
                      name="file"
                      onChange={(e: React.ChangeEvent<HTMLInputElement>) => {
                        if (e.currentTarget.files) {
                          setFieldValue("file", e.currentTarget.files[0]);
                        }
                      }}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Version :</FieldLabel>
                    <CustomInput
                      name="version"
                      placeholder="Enter version no"
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Requested By :</FieldLabel>
                    <CustomInput
                      name="requestedBy"
                      placeholder="Enter requester"
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Remark :</FieldLabel>
                    <CustomInput
                      name="remark"
                      placeholder="Enter remark"
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Upload
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {files.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Uploaded Files</FieldLabel>
            <Datatabel
              Rowdata={files}
              ColumnData={[
                { id: "fileName", label: "File Name" },
                { id: "fileVersion", label: "Version" },
              ]}
              total={files.length}
              page={page}
              pageSize={10}
              onPageChange={(p) => setPage(p)}
            />
          </div>
        )}
      </div>
    </MainLayout>
  );
}
