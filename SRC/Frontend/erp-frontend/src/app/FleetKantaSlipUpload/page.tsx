"use client";

import React, { useEffect, useState } from "react";
import { Formik, Form } from "formik";
import * as Yup from "yup";

import DashboardLayout from "@/components/DashboardLayout";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import Loader from "@/components/Uiparts/Loader";

import styles from "./style.module.css";

type Option = {
  value: string;
  label: string;
};

const validationSchema = Yup.object({
  vehicleNo: Yup.string().required("Please Select Vehicle No"),
  kantaWeight: Yup.number()
    .typeError("Please Enter Kanta Slip Weight")
    .positive("Please Enter Kanta Slip Weight not Less than Zero")
    .required("Please Enter Kanta Slip Weight"),
  kantaFile: Yup.mixed().required("Please Choose Kanta Weight Slip File"),
});

const FleetKantaSlipUploadPage = () => {
  const [vehicles, setVehicles] = useState<Option[]>([]);
  const [fleetDetails, setFleetDetails] = useState<any>(null);
  const [disableSubmit, setDisableSubmit] = useState(false);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  /* Load Vehicles */
  useEffect(() => {
    loadVehicles();
  }, []);

  const loadVehicles = async () => {
    setLoading(true);

    /**
     * GET /api/fleet/vehicles
     */
    await new Promise((r) => setTimeout(r, 400));

    setVehicles([
      { value: "", label: "--Select--" },
      { value: "DL01AB1234", label: "DL01AB1234" },
      { value: "MH02CD5678", label: "MH02CD5678" },
    ]);

    setLoading(false);
  };

  const handleVehicleChange = async (
    vehicleNo: string,
    setFieldValue: any
  ) => {
    setFleetDetails(null);
    setDisableSubmit(false);
    setMessage("");

    if (!vehicleNo) return;

    setLoading(true);

    /**
     * GET /api/fleet/open-fleet?vehicleNo=
     */
    await new Promise((r) => setTimeout(r, 700));

    // ---- MOCK RESPONSE ----
    const kantaAlreadyUploaded = false;

    if (kantaAlreadyUploaded) {
      setDisableSubmit(true);
      setMessage(
        "Kanta Weight Slip already uploaded for this Fleet No"
      );
      setLoading(false);
      return;
    }

    setFleetDetails({
      fleetNo: "FLT20250123",
      vehicleNo,
      origin: "Delhi",
      destination: "Mumbai",
    });

    setLoading(false);
  };

  const handleSubmit = async (values: any) => {
    setMessage("");
    setLoading(true);

    try {
      const file = values.kantaFile;

      if (
        !["application/pdf", "image/jpeg", "image/png"].includes(
          file.type
        )
      ) {
        setMessage("Invalid File Type (Only PDF, JPG, PNG allowed)");
        return;
      }

      if (file.size > 512000) {
        setMessage("File Size should be less than 500 KB");
        return;
      }

      const formData = new FormData();
      formData.append("vehicleNo", values.vehicleNo);
      formData.append("fleetNo", fleetDetails.fleetNo);
      formData.append("kantaWeight", values.kantaWeight);
      formData.append("file", file);

      /**
       * POST /api/fleet/kanta-slip/upload
       */
      await new Promise((r) => setTimeout(r, 1000));

      alert("Successfully Saved !");
      window.location.reload();
    } catch {
      setMessage("Error while uploading Kanta Slip");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>Fleet Kanta Slip Upload</h2>

        {message && (
          <div className={styles.message}>
            {message}
          </div>
        )}

        <Formik
          initialValues={{
            vehicleNo: "",
            kantaWeight: "",
            kantaFile: null,
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ setFieldValue }) => (
            <Form className={styles.formBox}>
              {/* Vehicle */}
              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Vehicle No</FieldLabel>
                  <select
                    name="vehicleNo"
                    className={styles.dropdown}
                    onChange={(e) => {
                      setFieldValue("vehicleNo", e.target.value);
                      handleVehicleChange(
                        e.target.value,
                        setFieldValue
                      );
                    }}
                  >
                    {vehicles.map((v) => (
                      <option key={v.value} value={v.value}>
                        {v.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {/* Fleet Details */}
              {fleetDetails && (
                <div className={styles.detailsBox}>
                  <div>
                    <b>Fleet No:</b> {fleetDetails.fleetNo}
                  </div>
                  <div>
                    <b>Vehicle No:</b> {fleetDetails.vehicleNo}
                  </div>
                  <div>
                    <b>Origin:</b> {fleetDetails.origin}
                  </div>
                  <div>
                    <b>Destination:</b> {fleetDetails.destination}
                  </div>
                </div>
              )}

              {/* Upload */}
              {fleetDetails && (
                <>
                  <div className={styles.formRow}>
                    <div>
                      <FieldLabel>Kanta Weight</FieldLabel>
                      <CustomInput
                        name="kantaWeight"
                        type="number"
                      />
                    </div>
                  </div>

                  <div className={styles.formRow}>
                    <div>
                      <FieldLabel>Kanta Slip File</FieldLabel>
                      <input
                        type="file"
                        accept=".pdf,.jpg,.jpeg,.png"
                        onChange={(e: any) =>
                          setFieldValue(
                            "kantaFile",
                            e.currentTarget.files[0]
                          )
                        }
                      />
                    </div>
                  </div>

                  <div className={styles.buttonRow}>
                    <CustomButton
                      type="submit"
                      disabled={disableSubmit}
                    >
                      Submit
                    </CustomButton>
                  </div>
                </>
              )}
            </Form>
          )}
        </Formik>

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default FleetKantaSlipUploadPage;
