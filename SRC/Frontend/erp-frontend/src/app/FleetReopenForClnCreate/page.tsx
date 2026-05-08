"use client";

import React, { useEffect, useState } from "react";
import { Grid, List, ListItem, ListItemText } from "@mui/material";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import { MainLayout } from "@/components/Layout/MainLayout";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import Banner from "@/components/Uiparts/Banner";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";

import api from "@/lib/api";
import styles from "./style.module.css";

type VehicleDetail = {
  fleetNo: string;
  vehicleNo: string;
  fleetDate: string;
  from: string;
  to: string;
};

const schema = Yup.object({
  vehicleNo: Yup.string().required("Please select Vehicle No"),
});

export default function FleetReopenForClnCreatePage() {
  const [vehicleList, setVehicleList] = useState<any[]>([]);
  const [vehicleDetail, setVehicleDetail] = useState<VehicleDetail | null>(
    null
  );
  const [challanData, setChallanData] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);
  const [banner, setBanner] = useState<{
    message: string;
    type: "success" | "error" | "info";
  } | null>(null);

  const fetchVehicles = async () => {
    setLoading(true);
    try {
      const res = await api.get("FleetReopenForClnCreate/vehicles");
      setVehicleList(
        res.data?.data.map((v: any) => ({ label: v, value: v })) || []
      );
    } catch (err: any) {
      setBanner({
        message: err.message || "Failed to load vehicles",
        type: "error",
      });
    } finally {
      setLoading(false);
    }
  };

  const fetchVehicleDetails = async (vehicleNo: string) => {
    if (!vehicleNo) return;
    setLoading(true);
    try {
      const res = await api.get("FleetReopenForClnCreate/fleet-details", {
        params: { vehicleNo },
      });
      setVehicleDetail(res.data.data || null);
      setChallanData(res.data.data.challans || []);
      setBanner({
        message: "Vehicle details loaded successfully",
        type: "success",
      });
    } catch (err: any) {
      setBanner({
        message: err.message || "Failed to load details",
        type: "error",
      });
    } finally {
      setLoading(false);
    }
  };

  const handleReopen = async (vehicleNo: string) => {
    if (!vehicleNo) {
      setBanner({ message: "Select Vehicle first", type: "error" });
      return;
    }
    setLoading(true);
    try {
      const res = await api.post("FleetReopenForClnCreate/reopen", {
        vehicleNo,
      });
      setBanner({
        message: res.data?.message || "Fleet Reopened Successfully",
        type: "success",
      });
      setVehicleDetail(null);
      setChallanData([]);
    } catch (err: any) {
      setBanner({ message: err.message || "Reopen failed", type: "error" });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchVehicles();
  }, []);

  return (
    <MainLayout heading="Fleet Reopen For CLN Create">
      {loading && <Loader />}
      {banner && <Banner message={banner.message} type={banner.type} />}
      <div className="p-6">
        <Formik
          initialValues={{ vehicleNo: "" }}
          validationSchema={schema}
          onSubmit={() => {}}
        >
          {({ values, setFieldValue }) => (
            <Form>
              <Grid
                container
                className={styles.Main_grid}
                rowSpacing={2}
                columnSpacing={{ xs: 1, sm: 2, md: 2 }}
              >
                <Grid
                  className={styles.Sub_grid}
                  size={{ xs: 12, sm: 6, md: 4 }}
                >
                  <div className={styles.input_div}>
                    <FieldLabel>Vehicle No</FieldLabel>
                    <CustomSelect
                      name="vehicleNo"
                      sizes="medium"
                      options={vehicleList}
                      value={values.vehicleNo}
                      onChange={(e: any) => {
                        const val = e.target.value;
                        setFieldValue("vehicleNo", val);
                        fetchVehicleDetails(val);
                      }}
                    />
                  </div>
                </Grid>

                {vehicleDetail && (
                  <Grid
                    className={styles.Sub_grid}
                    size={{ xs: 12, sm: 6, md: 2 }}
                  >
                    <div className={styles.Btndiv}>
                      <FieldLabel> </FieldLabel>
                      <CustomButton
                        type="button"
                        sizes="medium"
                        onClick={() => handleReopen(values.vehicleNo)}
                      >
                        Reopen Fleet
                      </CustomButton>
                    </div>
                  </Grid>
                )}
              </Grid>

              {vehicleDetail && (
                <div style={{ marginTop: "1.5rem" }}>
                  <FieldLabel>Vehicle Details</FieldLabel>

                  <List  dense>
                    <ListItem>
                      <ListItemText
                        primary={`Fleet No: ${vehicleDetail.fleetNo}`}
                        secondary={`Vehicle No: ${vehicleDetail.vehicleNo}`}
                      />
                    </ListItem>

                    <ListItem>
                      <ListItemText
                        primary={`Fleet Date: ${vehicleDetail.fleetDate}`}
                        secondary={`From: ${vehicleDetail.from} → To: ${vehicleDetail.to}`}
                      />
                    </ListItem>
                  </List>
                </div>
              )}

              {challanData.length > 0 && (
                <div style={{ marginTop: "2rem" }}>
                  <FieldLabel>Fleet CLN Details</FieldLabel>
                  <Datatabel
                    Rowdata={challanData}
                    total={challanData.length}
                    page={0}
                    pageSize={10}
                  />
                </div>
              )}
            </Form>
          )}
        </Formik>
      </div>
    </MainLayout>
  );
}
