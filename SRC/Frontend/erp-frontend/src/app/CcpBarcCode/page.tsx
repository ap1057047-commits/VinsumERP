"use client";
import React, { useState } from "react";
import { Grid, Checkbox } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { MainLayout } from "@/components/Layout/MainLayout";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import api from "@/lib/api";
import styles from "./style.module.css";

interface StickerRow {
  cnsNo: string;
  toBranch: string;
  vehicleNo: string;
  stickerId: string;
  outScan: string;
  scannedBy: string;
  scanTime: string;
}

interface LrDetails {
  lrNumber: string;
  totalBoxes: number;
  scannedBoxes: number;
  unscannedBoxes: number;
  details: StickerRow[];
}

const schema = Yup.object().shape({
  lrNo: Yup.string()
    .required("LR Number is required")
    .matches(/^[A-Za-z0-9\-\/]+$/, "Invalid LR Number format"),
});

export default function CcpBarcCodePage() {
  const [details, setDetails] = useState<LrDetails | null>(null);
  const [selectedIds, setSelectedIds] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);

  const fetchDetails = async (lrNo: string) => {
    setLoading(true);
    try {
      const res = await api.get(`/CcpBarcode/lr-details/${lrNo}`);
      setDetails(res.data);
      setSelectedIds([]); // reset selections
    } catch {
      alert("Failed to fetch LR details.");
    } finally {
      setLoading(false);
    }
  };

  const handleCheckboxChange = (id: string) => {
    setSelectedIds((prev) =>
      prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]
    );
  };

  const handleManualScan = async (lrNo: string) => {
    if (!selectedIds.length) {
      alert("Please select at least one unscanned box.");
      return;
    }
    setLoading(true);
    try {
      await api.post("/CcpBarcode/manual-scan", {
        lrNumber: lrNo,
        stickerIds: selectedIds,
      });
      alert("Manual scan updated successfully.");
      fetchDetails(lrNo);
    } catch {
      alert("Manual scan update failed.");
    } finally {
      setLoading(false);
    }
  };

  const handleGenerate = async (lrNo: string) => {
    if (!lrNo) {
      alert("Enter LR Number first.");
      return;
    }
    setLoading(true);
    try {
      await api.post("/CcpBarcode/generate-stickers", { lrNumber: lrNo });
      alert("Barcodes generated successfully.");
      fetchDetails(lrNo);
    } catch {
      alert("Failed to generate barcodes.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <MainLayout heading="Manual CCP Barcode Scan">
      {loading && <Loader />}
      <div className="p-6">
        <Formik
          initialValues={{ lrNo: "" }}
          validationSchema={schema}
          onSubmit={(values) => fetchDetails(values.lrNo)}
        >
          {({ values, handleSubmit, setFieldValue }) => (
            <Form 
            className={styles.form}
            
            onSubmit={handleSubmit}>
              <Grid container className={styles.Main_grid}
              
               columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                  <div className={styles.input_div}>
                    <FieldLabel>LR Number</FieldLabel>
                    <CustomInput
                      name="lrNo"
                      value={values.lrNo}
                      sizes="medium"
                      placeholder="Enter LR Number"
                      onChange={(e: any) => setFieldValue("lrNo", e.target.value)}
                    />
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Search
                    </CustomButton>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                  <div className={styles.Btndiv}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => handleGenerate(values.lrNo)}
                    >
                      Generate
                    </CustomButton>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                  <div className={styles.Reset_btn}>
                    <FieldLabel>{" "}</FieldLabel>
                    <CustomButton
                      type="button"
                      sizes="medium"
                      onClick={() => window.location.reload()}
                    >
                      Reload
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>

              {details && (
                <>
                  <Grid container className={styles.Main_grid} style={{ marginTop: 16 }}>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>Total Boxes</FieldLabel>
                        <CustomInput
                          name="totalBoxes"
                          value={details.totalBoxes.toString()}
                          sizes="medium"
                          disabled
                        />
                      </div>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>Scanned Boxes</FieldLabel>
                        <CustomInput
                          name="scannedBoxes"
                          value={details.scannedBoxes.toString()}
                          sizes="medium"
                          disabled
                        />
                      </div>
                    </Grid>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                      <div className={styles.input_div}>
                        <FieldLabel>Unscanned Boxes</FieldLabel>
                        <CustomInput
                          name="unscannedBoxes"
                          value={details.unscannedBoxes.toString()}
                          sizes="medium"
                          disabled
                        />
                      </div>
                    </Grid>
                  </Grid>

                  <div style={{ marginTop: 20 }}>
                    <Datatabel
                      Rowdata={details.details.map((s) => ({
                        ...s,
                        select: (
                          <Checkbox
                            checked={selectedIds.includes(s.stickerId)}
                            disabled={s.outScan === "Y"}
                            onChange={() => handleCheckboxChange(s.stickerId)}
                          />
                        ),
                        outScan: s.outScan === "Y" ? "✅" : "❌",
                      }))}
                    />
                  </div>

                  <Grid container className={styles.Main_grid} style={{ marginTop: 16 }}>
                    <Grid size={{ xs: 12, sm: 6, md: 2 }} className={styles.Sub_grid}>
                      <div className={styles.Btndiv}>
                        <CustomButton
                          type="button"
                          sizes="medium"
                          onClick={() => handleManualScan(values.lrNo)}
                        >
                          Update Manual Scan
                        </CustomButton>
                      </div>
                    </Grid>
                  </Grid>
                </>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
