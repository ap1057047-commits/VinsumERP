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
import api from "@/lib/api";
import { useAppSelector } from "@/store/hooks";

type Option = {
  value: string;
  label: string;
};

type GridRow = Record<string, string>;

const validationSchema = Yup.object({
  branch: Yup.string().required("Validation: Please Select Branch First !"),
  latLong: Yup.string().required(
    "Validation: Please Enter Latitude For Branch !"
  ),
  addressBookCat: Yup.string().required(
    "Validation: Please Select Address Book Category !"
  ),
  addressBookType: Yup.string().required(
    "Validation: Please Select Branch Type !"
  ),
  radius: Yup.string().required(
    "Validation: Please Enter Radius For Branch !"
  ),
});

const AddressBookFleetxPage = () => {
  const { userDetail } = useAppSelector((state) => state.auth);
  const [branches, setBranches] = useState<Option[]>([]);
  const [gridRows, setGridRows] = useState<GridRow[]>([]);
  const [gridColumns, setGridColumns] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");
  const [isUpdate, setIsUpdate] = useState(false);

  useEffect(() => {
    const loadBranches = async () => {
      setLoading(true);
      const res = await api.get(`/Branch/dropdown`)
      setBranches(res.data);
      setLoading(false);
    };

    loadBranches();
  }, []);

  const handleBranchChange = async (
    branchCode: string,
    setFieldValue: any
  ) => {
    if (!branchCode) return;

    setLoading(true);

    const res = await api.get(`/fleetx/addressbook/${branchCode}`);
    const data = res.data;

    if (data && data.length > 0) {
      const row = data[0];

      setGridRows(data);
      setGridColumns(Object.keys(row));
      setIsUpdate(true);

      setFieldValue("branchAddress", row.address || "");
      setFieldValue(
        "latLong",
        row.lattitude && row.longitude
          ? `${row.lattitude},${row.longitude}`
          : ""
      );
      setFieldValue("addressBookCat", row.adressbooK_CAT || "");
      setFieldValue("addressBookType", row.adressbooK_TYPE || "");
      setFieldValue("radius", row.radius?.toString() || "");
    } else {
      setGridRows([]);
      setGridColumns([]);
      setIsUpdate(false);

      setFieldValue("branchAddress", "");
      setFieldValue("latLong", "");
      setFieldValue("addressBookCat", "");
      setFieldValue("addressBookType", "");
      setFieldValue("radius", "");
    }

    setLoading(false);
  };

  const handleSubmit = async (values: any) => {
    setLoading(true);

    const payload = {
      branchCode: values.branch,
      address: values.branchAddress,
      latLong: values.latLong,
      addressBookCat: values.addressBookCat,
      addressBookType: values.addressBookType,
      radius: Number(values.radius),
      userCode: userDetail?.userDetail
    };

    if (isUpdate)
      await api.put("/fleetx/addressbook", payload);
    else
      await api.post("/fleetx/addressbook", payload);

    alert(`${isUpdate ? "Update" : "Save"} Successfully !!`);
    window.location.reload();
  };

  return (
    <DashboardLayout>
      <div className={styles.container}>
        <h2 className={styles.title}>
          Address Book Fleetx (Branch Wise)
        </h2>

        <Formik
          initialValues={{
            branch: "",
            branchAddress: "",
            latLong: "",
            addressBookCat: "",
            addressBookType: "",
            radius: "",
          }}
          validationSchema={validationSchema}
          onSubmit={handleSubmit}
        >
          {({ values, setFieldValue }) => (
            <Form className={styles.formBox}>
              {message && (
                <div className={styles.message}>
                  {message}
                </div>
              )}

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Branch</FieldLabel>
                  <select
                    value={values.branch}
                    onChange={(e) => {
                      setFieldValue("branch", e.target.value);
                      if (e.target.value) {
                        handleBranchChange(e.target.value, setFieldValue);
                      }
                    }}
                    className={styles.dropdown}
                  >
                    <option value="">-- Select Branch --</option>
                    {branches.map((b) => (
                      <option key={b.value} value={b.value}>
                        {b.label}
                      </option>
                    ))}
                  </select>
                </div>

                <div>
                  <FieldLabel>Branch Address</FieldLabel>
                  <CustomInput
                    name="branchAddress"
                  />
                </div>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Latitude,Longitude</FieldLabel>
                  <CustomInput name="latLong" />
                </div>

                <div>
                  <FieldLabel>Radius</FieldLabel>
                  <CustomInput name="radius" type="number" />
                </div>
              </div>

              <div className={styles.formRow}>
                <div>
                  <FieldLabel>Address Book Category</FieldLabel>
                  <select
                    value={values.addressBookCat}
                    onChange={(e) =>
                      setFieldValue("addressBookCat", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    <option value="WAREHOUSE">WAREHOUSE</option>
                    <option value="OFFICE">OFFICE</option>
                  </select>
                </div>

                <div>
                  <FieldLabel>Address Book Type</FieldLabel>
                  <select
                    value={values.addressBookType}
                    onChange={(e) =>
                      setFieldValue("addressBookType", e.target.value)
                    }
                    className={styles.dropdown}
                  >
                    <option value="">Select</option>
                    <option value="BRANCH">BRANCH</option>
                    <option value="HUB">HUB</option>
                  </select>
                </div>
              </div>

              <div className={styles.buttonRow}>
                {!isUpdate && (
                  <CustomButton type="submit">
                    Save
                  </CustomButton>
                )}
                {isUpdate && (
                  <CustomButton type="submit">
                    Update
                  </CustomButton>
                )}
              </div>
            </Form>
          )}
        </Formik>

        {gridRows.length > 0 && (
          <div className={styles.tableWrapper}>
            <table className={styles.table}>
              <thead>
                <tr>
                  {gridColumns.map((c) => (
                    <th key={c}>{c.replaceAll("_", " ")}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {gridRows.map((r, idx) => (
                  <tr key={idx}>
                    {gridColumns.map((c) => (
                      <td key={c}>{r[c]}</td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {loading && <Loader />}
      </div>
    </DashboardLayout>
  );
};

export default AddressBookFleetxPage;
