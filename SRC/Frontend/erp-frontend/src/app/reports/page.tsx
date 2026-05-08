"use client";

import React, { useEffect, useMemo, useState } from "react";
import { Formik, Form, ErrorMessage } from "formik";
import { validationSchema } from "@/components/Form/validation";
import SubtypeFetcher from "@/components/Services/SubcatagoryForDeliveryReport/Subtypes";
import CustomerSuggest from "@/components/Services/customersuggestForDeliveryReport/customersuggest";
import Banner from "@/components/Uiparts/Banner";
import FieldLabel from "@/components/Uiparts/FieldLabel";
import { FILTER_TYPES as BASE_FILTER_TYPES } from "@/components/Types/types";
import Loader from "@/components/Uiparts/Loader";
import CustomMutliSelect from "@/components/Uiparts/CustomMultiSelect";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomDatePicker from "@/components/Uiparts/CustomDatepicker";
import Grid from "@mui/material/Grid";
import DownloadIcon from "@mui/icons-material/Download";
import RestartAltIcon from "@mui/icons-material/RestartAlt";
import SearchIcon from "@mui/icons-material/Search";
import { Datatabel } from "@/components/Uiparts/ExcelTabel/Datatabel";
import styles from "@/components/Layout/style.module.css";
import CustomeList from "@/components/CustomList/page";
import type {
  FilterType,
  FormValues as TypesFormValues,
  BranchItem,
} from "@/components/Types/types";
import { toServerFilterType } from "@/components/Types/types";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import { fetchZones } from "@/components/Services/ZoneForDeliveryReports/ZoneservicesforDeliveryReports";
import { fetchBranches } from "@/components/Services/BranchesForDeliveryReports/BranchesServices";
import CustomeListBox from "@/components/Uiparts/CustomeListBox";
import { MainLayout } from "@/components/Layout/MainLayout";

type FormValues = TypesFormValues;

const userType = "CRPRT";
const userBranch = "";

const ColumnData = [
  { id: "DktNo", label: "DKT No." },
  { id: "DktDate", label: "DKT Date" },
  { id: "Origin", label: "Origin" },
  { id: "Destination", label: "Destination" },
];

export default function DeliveryReportPage(): React.JSX.Element {
  const [zones, setZones] = useState<string[]>([]);
  const [branches, setBranches] = useState<BranchItem[]>([]);
  const [branchesLoading, setBranchesLoading] = useState(false);
  const [subtypes, setSubtypes] = useState<string[]>([]);
  const [customerSug, setCustomerSug] = useState<string[]>([]);
  const [rows, setRows] = useState<Record<string, string | number | React.ReactNode>[]>([]);
  const [apiStatus, setApiStatus] = useState<{
    message: string;
    msgType: "info" | "success" | "error";
  } | null>(null);
  const [branchQuery, setBranchQuery] = useState<string>("");

  useEffect(() => {
    let mounted = true;
    (async () => {
      try {
        const [z, b] = await Promise.all([fetchZones(), fetchBranches("")]);

        if (mounted) {
          setZones(Array.isArray(z) ? z : []);
          setBranches(Array.isArray(b) ? b : []);
        }
      } catch {
        if (mounted) {
          setZones([]);
          setBranches([]);
        }
      }
    })();
    return () => {
      mounted = false;
    };
  }, []);

  useEffect(() => {
    let active = true;
    const id = setTimeout(async () => {
      try {
        setBranchesLoading(true);
        const b = await fetchBranches(branchQuery);
        if (active) setBranches(Array.isArray(b) ? b : []);
      } catch {
        if (active) setBranches([]);
      } finally {
        if (active) setBranchesLoading(false);
      }
    }, 300);
    return () => {
      active = false;
      clearTimeout(id);
    };
  }, [branchQuery]);

  const FILTER_TYPES = useMemo(() => {
    const hasDeliveryBrn = BASE_FILTER_TYPES.some(
      (f: { value: string }) => f.value === "delivery_brn"
    );
    return hasDeliveryBrn
      ? BASE_FILTER_TYPES
      : [
        ...BASE_FILTER_TYPES,
        { label: "Delivery Branch", value: "delivery_brn" },
      ];
  }, []);

  const branchOptions = useMemo(
    () =>
      Array.from(
        new Map(
          branches.map((b) => {
            const code = String(b.Branch_Code ?? "").trim();
            const name = String(b.Branch ?? "").trim();
            const value = `${code}${name}`;
            const label = `${code}${name || "(Unknown Branch)"}`;
            return [value, { label, value }];
          })
        ).values()
      ),
    [branches]
  );

  const initialValues: FormValues = {
    selectedZones: [],
    selectedBranches: [],
    filterType: "ALL",
    subType: "ALL",
    fromDate: "",
    toDate: "",
    customer: "",
  };

  const handleApiCall = async (
    values: FormValues,
    exportToExcel: boolean,
    setStatus: (
      v: { message: string; msgType: "info" | "success" | "error" } | null
    ) => void
  ) => {
    const request = {
      zones: values.selectedZones.map((z) => z.trim()),
      fromDate: values.fromDate,
      toDate: values.toDate,
      filterType: toServerFilterType(values.filterType as FilterType),
      customer: values.customer ?? "",
      branches: values.selectedBranches,
      subType: values.subType ?? "ALL",
      userType,
      userBranch: branchQuery,
    };

    const resp = await fetch(
      `${process.env.NEXT_PUBLIC_BASE_URL}DeliveryReport/generate`,
      {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Accept: exportToExcel
            ? "application/vnd.ms-excel"
            : "application/json",
        },
        body: JSON.stringify({ request, exportToExcel }),
      }
    );

    if (!resp.ok) {
      const err = await resp.json().catch(() => ({} as { error?: string }));
      setStatus({
        message: err?.error || `Server error ${resp.status}`,
        msgType: "error",
      });
      return;
    }

    if (exportToExcel) {
      const blob = await resp.blob();
      if (!blob || blob.size === 0) {
        setStatus({ message: "Empty file received.", msgType: "error" });
        return;
      }
      const url = URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "DeliveryReport.xls";
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      URL.revokeObjectURL(url);
      setStatus({
        message: "Excel file downloaded successfully!",
        msgType: "success",
      });
    } else {
      const data = await resp.json();
      if (Array.isArray(data?.data) && data?.data.length > 0) {
        setRows(data.data);
        setStatus({ message: "Data loaded successfully!", msgType: "success" });
      } else {
        setRows([]);
        setStatus({ message: "No Data Found.", msgType: "error" });
      }
    }
  };

  const touchAllShape = {
    fromDate: true,
    toDate: true,
    filterType: true,
    subType: true,
    selectedBranches: true,
    customer: true,
    selectedZones: true,
  } as const;

  return (
    <Formik<FormValues>
      initialValues={initialValues}
      validationSchema={validationSchema}
      validateOnMount
      onSubmit={async (values, { setSubmitting, validateForm, setTouched }) => {
        try {
          setApiStatus(null);
          const errs = await validateForm();
          if (Object.keys(errs).length) {
            setTouched(touchAllShape);
            return;
          }
          await handleApiCall(values, true, setApiStatus);
        } finally {
          setSubmitting(false);
        }
      }}
    >
      {({
        values,
        setFieldValue,
        isSubmitting,
        handleSubmit,
        resetForm,
        validateForm,
        setTouched,
      }) => {
        const needsCustomer = ["SHIPPER_CODE", "CONSIGNEE_CODE"].includes(
          values.filterType
        );
        const needsBranches = [
          "Origin",
          "DESTINATION",
          "delivery_brn",
        ].includes(values.filterType);
        const needsSubType = ["PRODUCT_CODE", "PAYMENT_TYPE"].includes(
          values.filterType
        );

        return (
          <MainLayout heading="Delivery Report">
            <SubtypeFetcher setSubtypes={setSubtypes} />
            <CustomerSuggest setCustomerSug={setCustomerSug} />

            {apiStatus?.message && (
              <Banner message={apiStatus.message} type={apiStatus.msgType} />
            )}

            <Form className={styles.main_form} onSubmit={handleSubmit}>
              <div className="p-6">
                <Grid
                  container
                  rowSpacing={1}
                  columnSpacing={{ xs: 1, sm: 2, md: 3 }}
                >
                  <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                    <div className={styles.label}>
                      <FieldLabel>From Date</FieldLabel>
                    </div>
                    <CustomDatePicker name="fromDate" />
                  </Grid>

                  <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                    <div className={styles.label}>
                      <FieldLabel>To Date</FieldLabel>
                    </div>
                    <CustomDatePicker name="toDate" />
                  </Grid>

                  <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                    <div className={styles.label}>
                      <FieldLabel>Filter Type</FieldLabel>
                    </div>
                    <CustomSelect
                      name="filterType"
                      options={FILTER_TYPES.map((f: { label: string; value: string }) => ({
                        label: f.label,
                        value: f.value,
                      }))}
                    />
                  </Grid>

                  <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                    <div className={styles.label}>
                      <FieldLabel>Customer</FieldLabel>
                    </div>
                    <CustomeList
                      customerSug={customerSug}
                      value={values.customer}
                      onChange={(val) => setFieldValue("customer", val)}
                      disabled={!needsCustomer}
                    />
                    <ErrorMessage name="customer">
                      {(msg) => (
                        <div
                          className="error_msg"
                          style={{ color: "#e20608", fontSize: 12 }}
                        >
                          {msg}
                        </div>
                      )}
                    </ErrorMessage>
                  </Grid>

                  <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                    <div className={styles.label}>
                      <FieldLabel>Branch</FieldLabel>
                    </div>
                    <CustomeListBox
                      name="selectedBranches"
                      value={values.selectedBranches}
                      options={branchOptions}
                      onSearch={setBranchQuery}

                      onChange={(vals) =>
                        setFieldValue("selectedBranches", vals)
                      }
                      disabled={!needsBranches}
                    />
                  </Grid>

                  <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                    <div className={styles.label}>
                      <FieldLabel>Delivery Zone</FieldLabel>
                    </div>
                    <CustomMutliSelect
                      name="selectedZones"
                      value={values.selectedZones}
                      label={values.selectedZones}
                      options={zones.map((z) => ({
                        label: z,
                        value: z.trim(),
                      }))}
                      onChange={(e: { target: { value: string | string[] } }) => {
                        const next = Array.isArray(e?.target?.value)
                          ? (e.target.value as string[])
                          : typeof e?.target?.value === "string"
                            ? (e.target.value as string).split(",")
                            : [];
                        const dedup = Array.from(
                          new Set(next.map((v) => v.trim()))
                        );
                        setFieldValue("selectedZones", dedup);
                      }}
                    />
                  </Grid>

                  <Grid size={{ xs: 12, sm: 12, md: 6 }}>
                    <div className={styles.label}>
                      <FieldLabel>Sub Type</FieldLabel>
                    </div>
                    <CustomSelect
                      name="subType"
                      includeAllOption
                      options={subtypes.map((v) => ({
                        label: v,
                        value: v,
                      }))}
                      disabled={!needsSubType}
                    />
                  </Grid>

                  <Grid size={12}>
                    <div className={styles.btndiv}>
                      <CustomButton
                        size="large"
                        type="button"
                        icon={<SearchIcon />}
                        isLoading={isSubmitting}
                        disabled={isSubmitting}
                        className={styles.container_btn_file}
                        onClick={async () => {
                          const errs = await validateForm();
                          if (Object.keys(errs).length) {
                            (setTouched as (values: Record<string, boolean>) => void)({
                              fromDate: true,
                              toDate: true,
                              filterType: true,
                              subType: true,
                              selectedBranches: true,
                              customer: true,
                              selectedZones: true,
                            });
                            return;
                          }
                          setApiStatus(null);
                          await handleApiCall(values, false, setApiStatus);
                        }}
                      >
                        Show
                      </CustomButton>

                      <CustomButton
                        size="large"
                        type="submit"
                        icon={<DownloadIcon />}
                        isLoading={isSubmitting}
                        loadingText="Exporting…"
                        disabled={isSubmitting}
                        className={styles.container_btn_file}
                      >
                        Export to Excel
                      </CustomButton>

                      <CustomButton
                        size="large"
                        type="button"
                        variant="secondary"
                        icon={<RestartAltIcon />}
                        onClick={() => {
                          resetForm();
                          setRows([]);
                          setApiStatus(null);
                          setBranchQuery("");
                        }}
                        disabled={isSubmitting}
                        className={styles.Reset_btn}
                      >
                        Reset
                      </CustomButton>
                    </div>
                  </Grid>

                  <Grid size={12}>
                    {rows.length > 0 && <Datatabel Rowdata={rows} />}
                  </Grid>
                </Grid>
              </div>
            </Form>

            {isSubmitting && <Loader />}
          </MainLayout>
        );
      }}
    </Formik>
  );
}
