"use client";

import { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import { Grid } from "@mui/material";
import styles from "./style.module.css";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import { MainLayout } from "@/components/Layout/MainLayout";

type TyreRow = {
  vehicleNo: string;
  tyreSerialNumber: string;
  tyrePosition: string;
  startingKm: number;
  endKm: number;
  attachDate: string;
  remarks: string;
};

export default function TyreAttachDetachReport() {
  const [loading, setLoading] = useState(false);
  const [vehicleOptions, setVehicleOptions] = useState<{ value: string; label: string }[]>([]);
  const [tableData, setTableData] = useState<TyreRow[]>([]);
  const [page, setPage] = useState(0);

  useEffect(() => {
    const fetchOptions = async () => {
      setLoading(true);
      const res = await fetch("/api/reports/tyre-attach-detach");
      const data = await res.json();
      setVehicleOptions(data.options || []);
      setLoading(false);
    };
    fetchOptions();
  }, []);

  const initialValues = { vehicleNo: "" };

  const validationSchema = Yup.object({
    vehicleNo: Yup.string().required("Vehicle selection is required"),
  });

  const handleSubmit = async (values: typeof initialValues) => {
    setLoading(true);
    const res = await fetch("/api/reports/tyre-attach-detach", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    setTableData(data.data || []);
    setLoading(false);
  };

  return (
    <MainLayout heading="Tyre Attach/Detach Report">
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
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 4 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Vehicle No :</FieldLabel>
                    <CustomSelect
                      sizes="medium"
                      name="vehicleNo"
                      options={vehicleOptions}
                    />
                  </div>
                </Grid>

                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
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

        {tableData.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Report Records</FieldLabel>
            <Datatabel
              Rowdata={tableData}
              ColumnData={[
                { id: "vehicleNo", label: "Vehicle No" },
                { id: "tyreSerialNumber", label: "Tyre Serial Number" },
                { id: "tyrePosition", label: "Tyre Position" },
                { id: "startingKm", label: "Starting KM" },
                { id: "endKm", label: "End KM" },
                { id: "attachDate", label: "Attach Date" },
                { id: "remarks", label: "Remarks" },
              ]}
              total={tableData.length}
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
