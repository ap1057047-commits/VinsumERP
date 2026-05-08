"use client";

import React from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";
import Grid from "@mui/material/Grid";
import DashboardLayout from "@/components/DashboardLayout";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomInput from "@/components/Uiparts/CustomInput";
import styles from "@/components/Layout/style.module.css";

const movementTypes = [
  { label: "Pickup", value: "PICKUP" },
  { label: "Delivery", value: "DELIVERY" },
  { label: "Transfer", value: "TRANSFER" },
];

const fromTypes = [
  { label: "Branch", value: "BRANCH" },
  { label: "Customer", value: "CUSTOMER" },
];

const vehicleTypes = [
  { label: "TATA 407", value: "TATA_407" },
  { label: "LCV", value: "LCV" },
  { label: "Truck", value: "TRUCK" },
];

const packTypes = [
  { label: "Bag", value: "BAG" },
  { label: "Box", value: "BOX" },
  { label: "Crate", value: "CRATE" },
];

const schema = Yup.object({
  placementDate: Yup.string().required("Required"),
  movementType: Yup.string().required("Required"),
  fromType: Yup.string().required("Required"),
  fromLocationName: Yup.string().required("Required"),
  fromLocationDetail: Yup.string().required("Required"),
  toType: Yup.string().required("Required"),
  toLocationName: Yup.string().required("Required"),
  toLocationDetail: Yup.string().required("Required"),
  requiredVehicle: Yup.string().required("Required"),
  material: Yup.string().required("Required"),
  packType: Yup.string().required("Required"),
  numPkgs: Yup.number().typeError("Enter a number").required("Required"),
  weight: Yup.number().typeError("Enter a number").required("Required"),
  availableVehNo: Yup.string().optional(),
});

export default function PlacementPage(): React.JSX.Element {
  return (
    <DashboardLayout>
      <div className={styles.headerBar}>Order for vehicle placement</div>

      <Formik
        initialValues={{
          placementDate: "",
          movementType: "",
          fromType: "BRANCH",
          fromLocationName: "",
          fromLocationDetail: "",
          toType: "BRANCH",
          toLocationName: "",
          toLocationDetail: "",
          requiredVehicle: "",
          material: "",
          packType: "",
          numPkgs: "",
          weight: "",
          availableVehNo: "",
        }}
        validationSchema={schema}
        onSubmit={async (values) => {
          alert(JSON.stringify(values, null, 2));
        }}
      >
        {({ handleSubmit, setFieldValue, values }) => (
          <Form onSubmit={handleSubmit}>
            <div className="p-0">
              <Grid container rowSpacing={0} columnSpacing={{ xs: 0, sm: 0, md: 0 }}>
                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>Placement Date*</div>
                      <CustomDatePicker name="placementDate" />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>Movement Type*</div>
                      <CustomSelect name="movementType" options={movementTypes} />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>From (Branch/Customer)*</div>
                      <div>
                        <div style={{ width: 140 }}>
                          <CustomSelect name="fromType" options={fromTypes} />
                        </div>
                      </div>
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>From Customer/Branch Name*</div>
                      <CustomInput name="fromLocationName" placeholder="Name" />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>From Location (City / Area / Pincode)*</div>
                      <CustomInput name="fromLocationDetail" placeholder="City / Area / Pincode" />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>To (Branch/Customer)*</div>
                      <div>
                        <div style={{ width: 140 }}>
                          <CustomSelect name="toType" options={fromTypes} />
                        </div>
                      </div>
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>To Customer/Branch Name*</div>
                      <CustomInput name="toLocationName" placeholder="Name" />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>To Location (City / Area / Pincode)*</div>
                      <CustomInput name="toLocationDetail" placeholder="City / Area / Pincode" />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>Required Vehicle Type*</div>
                      <CustomSelect name="requiredVehicle" options={vehicleTypes} />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>Material*</div>
                      <CustomInput name="material" placeholder="Material Description" />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 4, md: 2 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>Pack Type*</div>
                      <CustomSelect name="packType" options={packTypes} />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 4, md: 2 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>No. of PKGS*</div>
                      <CustomInput name="numPkgs" placeholder="0" />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 4, md: 2 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>Weight (Kg)*</div>
                      <CustomInput name="weight" placeholder="0.00" />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12, sm: 6, md: 3 }}>
                  <div className={`${styles.cellBox} ${styles.compactCell}`}>
                    <div style={{ width: "100%" }}>
                      <div className={styles.compactLabel}>Available Vehicle No</div>
                      <CustomInput name="availableVehNo" placeholder="Vehicle Number" />
                    </div>
                  </div>
                </Grid>

                <Grid size={{ xs: 12 }}>
                  <div style={{ padding: 8, display: "flex", gap: 8, justifyContent: "flex-end" }}>
                    <CustomButton className={styles.BtnBlue} type="submit" sizes="large">
                      Submit
                    </CustomButton>
                    <CustomButton className={styles.Reset_btn} type="button" sizes="large" onClick={() => window.location.reload()}>
                      Reset
                    </CustomButton>
                  </div>
                </Grid>
              </Grid>
            </div>
          </Form>
        )}
      </Formik>
    </DashboardLayout>
  );
}
