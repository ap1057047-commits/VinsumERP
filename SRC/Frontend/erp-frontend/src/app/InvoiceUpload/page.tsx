"use client";
import React, { useEffect, useRef, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import styles from "./style.module.css";
import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import api from "@/lib/api";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import { useAppSelector } from "@/store/hooks";
import { debounceFn } from "@/lib/common";

const InvoiceUpload = () => {
  const debouncedFetchRef = useRef<(dwbNo: string) => void>(null);
  const [invoiceList, setInvoiceList] = useState<
    { label: string; value: string }[]
  >([]);
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [previewUrl, setPreviewUrl] = useState<string>("");
  const [message, setMessage] = useState("");
  const [loading, setLoading] = useState(false);
  const { userDetail } = useAppSelector((state) => state.auth);

  const validationSchema = Yup.object({
    dwbNo: Yup.string().required("Please enter DWB No!"),
    invoiceNo: Yup.string().required("Please select Invoice No!"),
    file: Yup.mixed().required("Please select a file!"),
  });

  const handleFetchInvoices = async (dwbNo: string) => {
    setMessage("");

    try {
      const res = await api.get(`/invoice/invoices/${dwbNo}`);
      const data = res.data || [];
      setInvoiceList(
        data.map((i: any) => ({ label: i.text, value: i.val }))
      );
      if (!data.length) setMessage("No invoices found for entered DWB No!");
    } catch (err: any) {
      console.error(err);
      setMessage(err.response?.data?.message || "Failed to fetch invoices!");
    }
  };

  const handleUpload = async (values: any) => {
    setLoading(true);
    setMessage("");

    try {
      const file = values.file;

      const allowed = [".jpg", ".jpeg", ".png", ".bmp", ".gif", ".pdf"];
      const ext = file.name.substring(file.name.lastIndexOf(".")).toLowerCase();
      if (!allowed.includes(ext)) {
        setMessage("Invalid file type! Allowed: JPG, PNG, PDF, etc.");
        setLoading(false);
        return;
      }

      if (file.size > 520000) {
        setMessage("File size should be less than 500KB!");
        setLoading(false);
        return;
      }

      const formData = new FormData();
      formData.append("DwbNo", values.dwbNo);
      formData.append("InvoiceNo", values.invoiceNo);
      formData.append("UserCode", userDetail?.userCode);
      formData.append("File", file);
      await api.post("/invoice/upload", formData, {
        headers: { "Content-Type": "multipart/form-data" },
      });

      setPreviewUrl(URL.createObjectURL(file));
    } catch (err: any) {
      console.error(err);
      setMessage(err.response?.data?.message || "Failed to upload file!");
    } finally {
      setLoading(false);
    }
  };

  const handleDownload = async (values: any) => {
    setLoading(true);
    setMessage("");

    try {
      setMessage(`Downloading ${values.invoiceNo}...`);

      const response = await api.get(
        `/invoice/download`,
        {
          params: {
            dwbNo: values.dwbNo,
            invoiceNo: values.invoiceNo,
          },
          responseType: "blob",
          validateStatus: () => true,
        }
      );

      const contentType = response.headers["content-type"];

      if (contentType?.includes("application/json")) {
        const text = await response.data.text();
        const json = JSON.parse(text);

        setMessage(json.message || "Download failed");
        return;
      }

      const blob = new Blob([response.data], {
        type: "application/pdf",
      });

      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");

      a.href = url;
      a.download = `${values.dwbNo}_${values.invoiceNo}.pdf`;
      document.body.appendChild(a);
      a.click();

      a.remove();
      window.URL.revokeObjectURL(url);

      setMessage("Download completed");
    } catch (err) {
      console.error(err);
      setMessage("Failed to download file!");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    debouncedFetchRef.current = debounceFn(
      (dwbNo: string) => {
        handleFetchInvoices(dwbNo);
      },
      500
    );
  }, []);

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Invoice Upload</h2>

        <Formik
          initialValues={{ dwbNo: "", invoiceNo: "", file: null }}
          validationSchema={validationSchema}
          onSubmit={handleUpload}
        >
          {({ values, setFieldValue, resetForm, isSubmitting }) => (
            <Form>
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>DWB No.</FieldLabel>
                  <CustomInput
                    name="dwbNo"
                    placeholder="Enter DWB No"
                    value={values.dwbNo}
                    onChange={(e) => {
                      const value = e.target.value;

                      setFieldValue("dwbNo", value);
                      setInvoiceList([]);
                      setMessage("");

                      if (value.length > 3) {
                        debouncedFetchRef.current?.(value);
                      }
                    }}
                  />
                </div>

                <div>
                  <FieldLabel>Invoice No.</FieldLabel>
                  <select
                    name="invoiceNo"
                    value={values.invoiceNo}
                    onChange={(e) => setFieldValue("invoiceNo", e.target.value)}
                    className={styles.dropdown}
                  >
                    <option value="">Select Invoice</option>
                    {invoiceList.map((inv) => (
                      <option key={inv.value} value={inv.value}>
                        {inv.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Select file</FieldLabel>
                  <input
                    type="file"
                    accept=".jpg,.jpeg,.png,.gif,.bmp,.pdf"
                    onChange={(e) => {
                      const file = e.target.files?.[0] || null;
                      setSelectedFile(file);
                      setFieldValue("file", file);
                      if (file) setPreviewUrl(URL.createObjectURL(file));
                    }}
                    className={styles.fileInput}
                  />
                </div>
              </div>

              <div className={styles.buttonRow}>
                <CustomButton type="submit" disabled={isSubmitting}>
                  Upload
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={() => handleDownload(values)}
                  disabled={!values.invoiceNo}
                >
                  Download
                </CustomButton>
                <CustomButton
                  type="button"
                  onClick={() => {
                    resetForm();
                    setInvoiceList([]);
                    setPreviewUrl("");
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
        {message && <div className={styles.message}>{message}</div>}

        {previewUrl && (
          <div className={styles.previewContainer}>
            {selectedFile?.type.includes("pdf") ? (
              <iframe src={previewUrl} width="100%" height="500px" />
            ) : (
              <img
                src={previewUrl}
                alt="Preview"
                className={styles.previewImage}
              />
            )}
          </div>
        )}
      </div>
    </DashboardLayout>
  );
};

export default InvoiceUpload;
