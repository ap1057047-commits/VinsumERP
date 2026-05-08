// src/components/Form/validation.ts
import * as Yup from "yup";
import { FILTER_TYPES } from "../Types/types";
import type { FilterType } from "../Types/types";

// helpers
const trimmed = () =>
  Yup.string().transform((v) => (typeof v === "string" ? v.trim() : v));

const codeLike = trimmed().matches(/^[A-Za-z0-9_-]+$/, {
  message: "Only letters, numbers, _ and - are allowed",
});

const dedup = (arr: unknown) => {
  const a = Array.isArray(arr) ? arr : [];
  const cleaned = a
    .map((s) => (typeof s === "string" ? s.trim() : s))
    .filter((s) => typeof s === "string" && s !== "");
  return Array.from(new Set(cleaned as string[]));
};

// dynamic filters derived from FILTER_TYPES
const branchFilters: FilterType[] = FILTER_TYPES.filter(
  (f) => f.value === "Origin" || f.value === "DESTINATION" || f.value === "delivery_brn"
).map((f) => f.value as FilterType);

const customerFilters: FilterType[] = FILTER_TYPES.filter(
  (f) => f.value === "SHIPPER_CODE" || f.value === "CONSIGNEE_CODE"
).map((f) => f.value as FilterType);

const subTypeFilters: FilterType[] = FILTER_TYPES.filter(
  (f) => f.value === "PRODUCT_CODE" || f.value === "PAYMENT_TYPE"
).map((f) => f.value as FilterType);

// ------------------- Booking Report -------------------
export const validationSchema = Yup.object({
  fromDate: trimmed()
    .required("Enter From Date")
    .matches(/^\d{4}-\d{2}-\d{2}$/, "Use YYYY-MM-DD")
    .test("from-not-future", "From Date cannot be in the future", (value) => {
      if (!value) return true;
      const today = new Date().toISOString().slice(0, 10);
      return value <= today;
    }),

  toDate: trimmed()
    .required("Enter To Date")
    .matches(/^\d{4}-\d{2}-\d{2}$/, "Use YYYY-MM-DD")
    .test(
      "date-order-inline",
      "To Date must be same or after From Date",
      function (value) {
        const { fromDate } = this.parent as { fromDate?: string };
        if (!fromDate || !value) return true;
        return value >= fromDate;
      }
    )
    .test("to-not-future", "To Date cannot be in the future", (value) => {
      if (!value) return true;
      const today = new Date().toISOString().slice(0, 10);
      return value <= today;
    }),

  filterType: Yup.mixed<FilterType>()
    .oneOf(FILTER_TYPES.map((f) => f.value as FilterType), "Select Filter Type")
    .required("Select Filter Type"),

  subType: Yup.string().when("filterType", {
    is: (v: FilterType) => subTypeFilters.includes(v),
    then: (s) =>
      s.notOneOf(["ALL", ""], "Select Mode or Basis").required("Select Mode or Basis"),
    otherwise: (s) => s.optional(),
  }),

  selectedBranches: Yup.mixed<string | string[]>().when("filterType", {
    is: (v: FilterType) => branchFilters.includes(v),
    then: (schema) =>
      schema.test("branch-required", "Select Branch", (val) => {
        if (Array.isArray(val)) return val.filter(Boolean).length >= 1;
        if (typeof val === "string") return val !== "" && val !== "ALL";
        return false;
      }),
    otherwise: (s) => s.optional(),
  }),

  customer: Yup.string().when("filterType", {
    is: (v: FilterType) => customerFilters.includes(v),
    then: (s) =>
      s.matches(/^.+$/, "Select Customer").required("Select Customer"),
    otherwise: (s) => s.optional(),
  }),

  selectedZones: Yup.array()
    .of(Yup.string())
    .min(1, "Select at least one zone")
    .required("Select at least one zone"),
}).test(
  "date-order",
  "From Date must be <= To Date",
  (values?: { fromDate?: string; toDate?: string }) => {
    if (!values?.fromDate || !values?.toDate) return true;
    return values.fromDate <= values.toDate;
  }
);

// ------------------- Stock -------------------
export const stockValidationSchema = Yup.object({
  origin: codeLike.required("Origin is required"),
  destinations: Yup.array()
    .of(codeLike.required("Invalid destination"))
    .transform((_v, originalValue) => dedup(originalValue))
    .min(1, "Select at least one Destination")
    .required("Destination is required"),
  mode: codeLike.required("Mode is required"),
});

// ------------------- Login -------------------
export const LoginSchema = Yup.object({
  username: Yup.string().required("Username is required"),
  password: Yup.string().required("Password is required"),
});

// ------------------- Profile -------------------
export const profileSchema = Yup.object({
  emailid: Yup.string()
    .required("Please enter official/personal mail ID")
    .email("Please enter a valid email address"),
  mobile_no: Yup.string()
    .required("Please enter official/personal mobile number")
    .matches(/^[0-9]{10}$/, "Mobile number must be 10 digits"),
});

// ------------------- DWB -------------------
export const DwdvalidationSchema = Yup.object({
  chgWeight: Yup.number().required("CHGWeight is required"),
  ratePerKg: Yup.number().required("Rate is required"),
  taxSelect: Yup.string().required("Please select a tax"),
});
