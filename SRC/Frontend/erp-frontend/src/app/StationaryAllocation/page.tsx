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

type StationaryRow = {
  bookletNo: string;
  type: string;
  from_Series: string;
  to_Series: string;
  total_Quantity: number;
  entry_By: string;
  entry_Date: string;
  entry_Branch: string;
  stationaryType: string;
};

export default function StationaryAllocation() {
  const [loading, setLoading] = useState(false);
  const [branches, setBranches] = useState<{ value: string; label: string }[]>([]);
  const [types, setTypes] = useState<{ value: string; label: string }[]>([]);
  const [dates, setDates] = useState<{ value: string; label: string }[]>([]);
  const [tableData, setTableData] = useState<StationaryRow[]>([]);
  const [page, setPage] = useState(0);

  useEffect(() => {
    const fetchOptions = async () => {
      setLoading(true);
      const res = await fetch("/api/reports/stationary-allocation");
      const data = await res.json();
      setBranches([{ value: "", label: "[Select]" }, ...(data.branches || [])]);
      setTypes(data.types || []);
      setDates(data.dates || []);
      setLoading(false);
    };
    fetchOptions();
  }, []);

  const initialValues = {
    toLocation: "",
    dispatchDate: "",
    type: "0",
  };

  const validationSchema = Yup.object({
    toLocation: Yup.string().required("Dispatch Branch is required"),
    dispatchDate: Yup.string().required("Dispatch Date is required"),
    type: Yup.string().notOneOf(["0"], "Stationary Type is required"),
  });

  const handleSearch = async (values: typeof initialValues) => {
    setLoading(true);
    const res = await fetch("/api/reports/stationary-allocation", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(values),
    });
    const data = await res.json();
    setTableData(data.data || []);
    setLoading(false);
  };

  const handleSave = async (values: typeof initialValues) => {
    if (tableData.length === 0) {
      alert("No data selected");
      return;
    }
    setLoading(true);
    const res = await fetch("/api/reports/stationary-allocation", {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ ...values, selected: tableData }),
    });
    const data = await res.json();
    setLoading(false);
    if (data.success) {
      alert(data.message);
      setTableData([]);
    } else {
      alert(data.error || "Error while saving");
    }
  };

  return (
    <MainLayout heading="Stationary Allocation">
      <div className="p-6">
        {loading && <Loader />}

        <Formik initialValues={initialValues} validationSchema={validationSchema} onSubmit={handleSave}>
          {({ values }) => (
            <Form>
              <Grid className={styles.Main_grid} container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 1 }}>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 4 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Dispatch To Branch :</FieldLabel>
                    <CustomSelect sizes="medium" name="toLocation" options={branches} />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Dispatch Date :</FieldLabel>
                    <CustomSelect sizes="medium" name="dispatchDate" options={dates} />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 3 }}>
                  <div className={styles.input_div}>
                    <FieldLabel>Stationary Type :</FieldLabel>
                    <CustomSelect sizes="medium" name="type" options={types} />
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="button" sizes="medium" onClick={() => handleSearch(values)}>
                      Search
                    </CustomButton>
                  </div>
                </Grid>
                <Grid className={styles.Sub_grid} size={{ xs: 12, sm: 12, md: 2 }}>
                  <div className={styles.Btndiv}>
                    <FieldLabel> </FieldLabel>
                    <CustomButton type="submit" sizes="medium">
                      Save
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </Form>
          )}
        </Formik>

        {tableData.length > 0 && (
          <div style={{ marginTop: "2rem" }}>
            <FieldLabel>Available Stationary</FieldLabel>
            <Datatabel
              Rowdata={tableData}
              ColumnData={[
                { id: "bookletNo", label: "Booklet No" },
                { id: "type", label: "Type" },
                { id: "from_Series", label: "From Series" },
                { id: "to_Series", label: "To Series" },
                { id: "total_Quantity", label: "Total Qty" },
                { id: "entry_By", label: "Entry By" },
                { id: "entry_Date", label: "Entry Date" },
                { id: "entry_Branch", label: "Entry Branch" },
                { id: "stationaryType", label: "Stationary Type" },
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
