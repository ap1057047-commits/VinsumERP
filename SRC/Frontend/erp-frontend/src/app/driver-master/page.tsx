"use client";

import { useEffect, useState } from "react";
import DashboardLayout from "@/components/DashboardLayout";
import PageHeader from "@/components/common/PageHeader";
import { TextInput } from "@/components/common/TextInput";
import { SelectInput } from "@/components/common/SelectInput";
import { DateInput } from "@/components/common/DateInput";
import { ActionButton } from "@/components/common/ActionButton";
import Loader from "@/components/common/Loader";
import Message from "@/components/common/Message";
import GenericTable from "@/components/common/GenericTable";
import { TableColumn } from "@/interfaces/table";
import { driverAPI } from "@/lib/api";
import { BUTTON_COLOR, BUTTON_HOVER_COLOR } from "@/constants/style.constant";

export default function DriverMasterPage() {
  const [dlNo, setDlNo] = useState("");
  const [dob, setDob] = useState("");
  const [driverName, setDriverName] = useState("");
  const [fatherName, setFatherName] = useState("");
  const [mobile, setMobile] = useState("");
  const [cardNo, setCardNo] = useState("");
  const [aadhar, setAadhar] = useState("");
  const [vehicleNo, setVehicleNo] = useState("");
  const [vehicleOptions, setVehicleOptions] = useState<
    { label: string; value: string }[]
  >([]);
  const [address, setAddress] = useState("");
  const [dlIssue, setDlIssue] = useState("");
  const [dlValid, setDlValid] = useState("");
  const [issueAuth, setIssueAuth] = useState("");
  const [foremanId, setForemanId] = useState("");
  const [foremenOptions, setForemenOptions] = useState<
    { label: string; value: string }[]
  >([]);
  const [blacklisted, setBlacklisted] = useState("N");
  const [blkRemarks, setBlkRemarks] = useState("");
  const [driverStatus, setDriverStatus] = useState("Y");
  const [dlPhoto, setDlPhoto] = useState<File | null>(null);
  const [dlPhotoPreview, setDlPhotoPreview] = useState<string>("");
  const normalizePhotoUrl = (v?: string | null) => {
    if (!v) return "";
    try {
      if (String(v).startsWith("data:") || String(v).startsWith("http"))
        return String(v);
    } catch (e) {
      return "";
    }
    const base =
      (process.env.NEXT_PUBLIC_API_BASE_URL as string) ||
      window.location.origin;
    return `${base.replace(/\/$/, "")}/${String(v).replace(/^\/+/, "")}`;
  };
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState<{
    type: "info" | "error" | "success";
    text: string;
  } | null>(null);
  const [errors, setErrors] = useState<Record<string, string | null>>({});
  const [showDetails, setShowDetails] = useState(false);
  const [showCreate, setShowCreate] = useState(false);
  const [showUpdate, setShowUpdate] = useState(false);
  const [drivers, setDrivers] = useState<any[]>([]);
  const [driverColumns, setDriverColumns] = useState<TableColumn<any>[]>([]);
  const [driversLoading, setDriversLoading] = useState(false);

  useEffect(() => {
    driverAPI
      .getVehicles()
      .then((res) => setVehicleOptions(res.data || []))
      .catch((e) => console.error(e));
    driverAPI
      .getForemen()
      .then((res) => setForemenOptions(res.data || []))
      .catch((e) => console.error(e));
    setDriversLoading(true);
    driverAPI
      .getList()
      .then((res) => {
        const data = res.data || [];
        setDrivers(data);
        if (data.length > 0) {
          const keys = Object.keys(data[0]);
          const lowerToOriginal: Record<string, string> = {};
          keys.forEach((k) => (lowerToOriginal[k.toLowerCase()] = k));

          // Preferred ordered columns to match ASPX view
          const preferred: { key: string; header: string }[] = [
            { key: "DRIVER_ID", header: "ID" },
            { key: "DRIVER_NAME", header: "Driver Name" },
            { key: "FOREMAN_NAME", header: "Foreman" },
            { key: "VEHICLE_NO", header: "Vehicle" },
            { key: "CARD_NO", header: "Card No" },
            { key: "AADHAR_CARD_NO", header: "Aadhar" },
            { key: "MOBILE_NO", header: "Mobile" },
            { key: "DL_NO", header: "DL No" },
            { key: "DOB", header: "DOB" },
            { key: "DL_ISSUE_DATE", header: "DL Issue Date" },
            { key: "DL_VALID_UPTO", header: "DL Valid Upto" },
            { key: "ADDRESS", header: "Address" },
            { key: "ACTIVE_STATUS", header: "Active" },
            { key: "BLACK_LISTED_STATUS", header: "Blacklisted" },
            { key: "BalackList_Reason", header: "Remarks" },
          ];

          const cols: TableColumn<any>[] = [];
          // add preferred columns if present (case-insensitive)
          preferred.forEach((p) => {
            const orig = lowerToOriginal[p.key.toLowerCase()];
            if (orig) cols.push({ key: orig as any, header: p.header });
          });

          // add remaining columns that were not included
          keys.forEach((k) => {
            if (!cols.find((c) => c.key === k))
              cols.push({ key: k as any, header: k.replace(/_/g, " ") });
          });

          setDriverColumns(cols);
        } else {
          setDriverColumns([]);
        }
      })
      .catch((e) => console.error(e))
      .finally(() => setDriversLoading(false));
  }, []);

  const setFieldError = (field: string, msg: string | null) => {
    setErrors((prev) => ({ ...prev, [field]: msg }));
  };

  const validateForm = () => {
    let ok = true;
    setErrors({});

    // DL no
    if (!dlNo) {
      setFieldError("dlNo", "Driving licence number is required");
      ok = false;
    }

    // DOB and age
    if (!dob) {
      setFieldError("dob", "Date of birth is required");
      ok = false;
    } else {
      const d = new Date(dob);
      if (isNaN(d.getTime())) {
        setFieldError("dob", "Invalid date");
        ok = false;
      } else {
        const today = new Date();
        let age = today.getFullYear() - d.getFullYear();
        const m = today.getMonth() - d.getMonth();
        if (m < 0 || (m === 0 && today.getDate() < d.getDate())) age--;
        if (age < 18) {
          setFieldError("dob", "Driver must be at least 18 years old");
          ok = false;
        }
      }
    }

    // Names
    if (!driverName) {
      setFieldError("driverName", "Driver name is required");
      ok = false;
    }
    if (!fatherName) {
      setFieldError("fatherName", "Father's name is required");
      ok = false;
    }

    // Mobile
    if (!mobile) {
      setFieldError("mobile", "Mobile is required");
      ok = false;
    } else if (!/^[6-9]\d{9}$/.test(mobile)) {
      setFieldError("mobile", "Invalid mobile number");
      ok = false;
    }

    // Aadhar (optional but if provided should be 12 digits)
    if (aadhar && !/^\d{12}$/.test(aadhar)) {
      setFieldError("aadhar", "Aadhar must be 12 digits");
      ok = false;
    }

    // Card no (optional but reasonable length)
    if (cardNo && cardNo.length < 3) {
      setFieldError("cardNo", "Card number seems too short");
      ok = false;
    }

    // DL dates
    if (!dlIssue) {
      setFieldError("dlIssue", "DL issue date is required");
      ok = false;
    }
    if (!dlValid) {
      setFieldError("dlValid", "DL valid upto date is required");
      ok = false;
    }
    if (dlIssue && dlValid) {
      const i = new Date(dlIssue);
      const v = new Date(dlValid);
      if (isNaN(i.getTime()) || isNaN(v.getTime())) {
        setFieldError("dlIssue", "Invalid DL dates");
        ok = false;
      } else if (i > v) {
        setFieldError("dlValid", "DL valid date must be after issue date");
        ok = false;
      }
    }

    // Address
    if (!address) {
      setFieldError("address", "Address is required");
      ok = false;
    }

    return ok;
  };

  const validateForCheck = () => {
    setErrors({});
    let ok = true;
    if (!dlNo) {
      setFieldError("dlNo", "Driving licence number is required");
      ok = false;
    }
    if (!dob) {
      setFieldError("dob", "Date of birth is required");
      ok = false;
    } else {
      const d = new Date(dob);
      if (isNaN(d.getTime())) {
        setFieldError("dob", "Invalid date");
        ok = false;
      } else {
        const today = new Date();
        let age = today.getFullYear() - d.getFullYear();
        const m = today.getMonth() - d.getMonth();
        if (m < 0 || (m === 0 && today.getDate() < d.getDate())) age--;
        if (age < 18) {
          setFieldError("dob", "Driver must be at least 18 years old");
          ok = false;
        }
      }
    }
    return ok;
  };

  const handleGetByDL = async () => {
    const res = await driverAPI.getByDL(dlNo, dob);
    const data = res.data || {};
    console.log({ data });
    setDriverName(data.Driver_Name || data.name || "");
    setFatherName(data.Father_Name || data.father_or_husband_name || "");
    setMobile(data.Mobile_No || data.phone_number || "");
    setCardNo(data.Card_no || data.cardno || "");
    setAadhar(data.Aadhar_Card_No || data.aadhar || "");
    setDlIssue(data.DL_Issue_Date || data.doi || "");
    setDlValid(data.DL_Valid_Upto || data.doe || "");
    setIssueAuth(data.Issue_Authority || data.ola_name || "");
    setAddress(data.Address || data.permanent_address || "");
    setVehicleNo(data.Vehicle_no || data.vehicle_no || "");
    setForemanId(data.Foreman_id || data.foreman_id || "");
    setBlacklisted(
      data.Black_Listed_Status ||
        data.blacklisted_status ||
        data.black_listed ||
        "N"
    );
    setBlkRemarks(
      data.Black_Listed_Reason ||
        data.black_list_reason ||
        data.black_list_reason ||
        ""
    );
    setDriverStatus(data.Driver_Status || data.driver_status || "Y");
    setDlPhotoPreview(
      normalizePhotoUrl(
        data.Licence_Photo ||
          data.licence_photo ||
          data.DL_Photo ||
          data.photo ||
          ""
      )
    );
    setErrors({});
    const hasData = Object.keys(data).some((k) => {
      const v = (data as any)[k];
      return v !== null && v !== undefined && String(v).trim() !== "";
    });
    setShowDetails(hasData);
  };

  const handleFetchAndInsertAndCreateDl = async () => {
    const res2 = await driverAPI.fetchAndInsertDL({ DLNo: dlNo, Dob: dob });
    if (res2.status === 200) {
      const d = res2.data || {};
      setDriverName(d.name || "");
      setFatherName(d.father_or_husband_name || "");
      setMobile(d.phone_number || "");
      setAadhar("");
      setCardNo("");
      setDlIssue(d.transport_doi || d.initial_doi || "");
      setDlValid(d.doe || "");
      setIssueAuth(d.ola_name || "");
      setAddress(d.permanent_address || "");
      setDlPhotoPreview(d.profile_image || "");
      setErrors({});
      setShowDetails(true);
      setShowCreate(true);
    } else {
      setMessage({ type: "info", text: "No license data found from KYC" });
    }
  };

  const handleCheck = async () => {
    setMessage(null);
    setErrors({});
    if (!validateForCheck()) {
      setMessage({ type: "error", text: "Please fix the highlighted errors" });
      return;
    }
    setLoading(true);
    // reset visibility until API responds
    setShowCreate(false);
    setShowUpdate(false);
    try {
      await handleGetByDL();
    } catch (err: any) {
      if (err?.response?.status === 404) {
        try {
          await handleFetchAndInsertAndCreateDl();
        } catch (e: any) {
          setMessage({
            type: "error",
            text: e?.response?.data?.error || String(e),
          });
        }
      } else {
        setMessage({
          type: "error",
          text: err?.response?.data?.error || String(err),
        });
      }
    } finally {
      setLoading(false);
    }
  };

  const handleSubmit = async () => {
    setMessage(null);
    setErrors({});
    if (!validateForm()) {
      setMessage({ type: "error", text: "Please fix the highlighted errors" });
      return;
    }
    setLoading(true);
    try {
      const payload = {
        DL_No: dlNo,
        DL_Issue_Date: dlIssue,
        DL_Valid_Upto: dlValid,
        Driver_Name: driverName,
        Father_Name: fatherName,
        Mobile_No: mobile,
        Card_no: cardNo,
        Aadhar: aadhar,
        Vehicle_no: vehicleNo,
        Address: address,
        Issue_Authority: issueAuth,
        Foreman_id: foremanId,
        Black_Listed: blacklisted,
        Black_Listed_Reason: blkRemarks,
        Driver_Status: driverStatus,
      };
      const res = await driverAPI.create(payload);
      if (res.data && res.data.success) {
        setMessage({
          type: "success",
          text: "Created successfully. ID: " + res.data.driverId,
        });
        setShowCreate(false);
        setShowUpdate(true);
        setShowDetails(true);
        // lock DL input to mimic ASPX behavior
      } else {
        setMessage({ type: "success", text: "Create completed" });
      }
    } catch (err: any) {
      setMessage({
        type: "error",
        text: err?.response?.data?.error || String(err),
      });
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async () => {
    setMessage(null);
    setErrors({});
    if (!validateForm()) {
      setMessage({ type: "error", text: "Please fix the highlighted errors" });
      return;
    }
    setLoading(true);
    try {
      const payload = {
        DL_No: dlNo,
        DL_Issue_Date: dlIssue,
        DL_Valid_Upto: dlValid,
        Driver_Name: driverName,
        Father_Name: fatherName,
        Mobile_No: mobile,
        Card_no: cardNo,
        Aadhar: aadhar,
        Vehicle_no: vehicleNo,
        Address: address,
        Issue_Authority: issueAuth,
        Foreman_id: foremanId,
        Black_Listed: blacklisted,
        Black_Listed_Reason: blkRemarks,
        Driver_Status: driverStatus,
      };
      const res = await driverAPI.update(payload);
      if (res.data && res.data.success) {
        setMessage({ type: "success", text: "Updated successfully" });
        setShowUpdate(true);
        setShowCreate(false);
      } else setMessage({ type: "success", text: "Update completed" });
    } catch (err: any) {
      setMessage({
        type: "error",
        text: err?.response?.data?.error || String(err),
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="p-4">
        <PageHeader title="Driver Master" />
        <div className="card p-4">
          {message && <Message type={message.type}>{message.text}</Message>}
          <div className="grid grid-cols-12 gap-3 flex items-center border border-gray-300 p-4 rounded">
            <div className="col-span-3">
              <TextInput
                label="Driving Licence No."
                value={dlNo}
                onChange={(v) => {
                  setDlNo(v);
                  setShowDetails(false);
                  setShowCreate(false);
                  setShowUpdate(false);
                }}
                required
                error={errors["dlNo"] || null}
                disabled={showDetails || driversLoading || loading}
              />
            </div>
            <div className="col-span-3">
              <DateInput
                label="Driver DOB"
                value={dob}
                onChange={(v) => {
                  setDob(v);
                  setShowDetails(false);
                  setShowCreate(false);
                  setShowUpdate(false);
                }}
                required
                error={errors["dob"] || null}
                disabled={driversLoading || loading}
              />
            </div>
            <div className="col-span-6 flex">
              <div className="flex gap-2">
                <ActionButton
                  label="Check"
                  color={`${BUTTON_COLOR.SEARCH} ${BUTTON_HOVER_COLOR.SEARCH}`}
                  onClick={handleFetchAndInsertAndCreateDl}
                  loading={loading}
                  disabled={driversLoading}
                />
                {showCreate && (
                  <ActionButton
                    label="Create"
                    color={`${BUTTON_COLOR.SHOW} ${BUTTON_HOVER_COLOR.SHOW}`}
                    onClick={handleSubmit}
                    loading={loading}
                    disabled={driversLoading}
                  />
                )}
                {showUpdate && (
                  <ActionButton
                    label="Update"
                    color={`${BUTTON_COLOR.UPDATE} ${BUTTON_HOVER_COLOR.UPDATE}`}
                    onClick={handleUpdate}
                    loading={loading}
                    disabled={driversLoading}
                  />
                )}
                <ActionButton
                  label="Reload"
                  color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
                  onClick={() => window.location.reload()}
                  disabled={driversLoading || loading}
                />
              </div>
            </div>

            {showDetails && (
              <>
                <div className="col-span-4">
                  <TextInput
                    label="Driver Name"
                    value={driverName}
                    onChange={setDriverName}
                    required
                    error={errors["driverName"] || null}
                  />
                </div>
                <div className="col-span-4">
                  <TextInput
                    label="Father Name"
                    value={fatherName}
                    onChange={setFatherName}
                    required
                    error={errors["fatherName"] || null}
                  />
                </div>
                <div className="col-span-4">
                  <TextInput
                    label="Mobile No."
                    value={mobile}
                    onChange={setMobile}
                    required
                    error={errors["mobile"] || null}
                  />
                </div>

                <div className="col-span-3">
                  <TextInput
                    label="Card No"
                    value={cardNo}
                    onChange={setCardNo}
                    error={errors["cardNo"] || null}
                  />
                </div>
                <div className="col-span-3">
                  <TextInput
                    label="Aadhar"
                    value={aadhar}
                    onChange={setAadhar}
                    error={errors["aadhar"] || null}
                  />
                </div>
                <div className="col-span-3">
                  <SelectInput
                    label="Vehicle No"
                    value={vehicleNo}
                    options={vehicleOptions}
                    onChange={setVehicleNo}
                  />
                </div>
                <div className="col-span-3">
                  <SelectInput
                    label="Foreman"
                    value={foremanId}
                    options={foremenOptions}
                    onChange={setForemanId}
                  />
                </div>

                <div className="col-span-6">
                  <TextInput
                    label="Issue Authority"
                    value={issueAuth}
                    onChange={setIssueAuth}
                  />
                </div>
                <div className="col-span-3">
                  <DateInput
                    label="DL Issue Date"
                    value={
                      dlIssue
                        ? typeof dlIssue === "string"
                          ? dlIssue.split("T")[0]
                          : (dlIssue as Date).toISOString().slice(0, 10)
                        : ""
                    }
                    onChange={setDlIssue}
                    error={errors["dlIssue"] || null}
                  />
                </div>
                <div className="col-span-3">
                  <DateInput
                    label="DL Valid Upto"
                    value={
                      dlValid
                        ? typeof dlValid === "string"
                          ? dlValid.split("T")[0]
                          : (dlValid as Date).toISOString().slice(0, 10)
                        : ""
                    }
                    onChange={setDlValid}
                    error={errors["dlValid"] || null}
                  />
                </div>

                <div className="col-span-12">
                  <TextInput
                    label="Address"
                    value={address}
                    onChange={setAddress}
                    required
                    error={errors["address"] || null}
                  />
                </div>
                <div className="col-span-3">
                  <div className="flex flex-col">
                    <label className="block text-sm font-medium text-gray-700">
                      Licence Photo
                    </label>
                    <input
                      type="file"
                      accept="image/*"
                      onChange={(e) => {
                        const f = e.target.files && e.target.files[0];
                        if (f) {
                          if (dlPhotoPreview)
                            URL.revokeObjectURL(dlPhotoPreview);
                          setDlPhoto(f);
                          setDlPhotoPreview(URL.createObjectURL(f));
                        }
                      }}
                      className="mt-1"
                      disabled={loading || driversLoading}
                    />
                    {dlPhotoPreview && (
                      <img
                        src={dlPhotoPreview}
                        alt="DL"
                        className="mt-2 w-36 h-24 object-cover border"
                      />
                    )}
                  </div>
                </div>
                <div className="col-span-3">
                  <label className="block text-sm font-medium text-gray-700">
                    Blacklisted
                  </label>
                  <div className="flex gap-4 items-center mt-1">
                    <label className="flex items-center gap-2">
                      <input
                        type="radio"
                        name="blacklisted"
                        value="Y"
                        checked={blacklisted === "Y"}
                        onChange={() => setBlacklisted("Y")}
                        disabled={loading || driversLoading}
                      />
                      Yes
                    </label>
                    <label className="flex items-center gap-2">
                      <input
                        type="radio"
                        name="blacklisted"
                        value="N"
                        checked={blacklisted === "N"}
                        onChange={() => setBlacklisted("N")}
                        disabled={loading || driversLoading}
                      />
                      No
                    </label>
                  </div>
                  <textarea
                    placeholder="Blacklist reason"
                    value={blkRemarks}
                    onChange={(e) => setBlkRemarks(e.target.value)}
                    className="mt-2 p-2 border rounded w-full"
                    disabled={loading || driversLoading}
                  />
                </div>
                <div className="col-span-3">
                  <label className="block text-sm font-medium text-gray-700">
                    Driver IsActive
                  </label>
                  <div className="flex gap-4 items-center mt-1">
                    <label className="flex items-center gap-2">
                      <input
                        type="radio"
                        name="driverStatus"
                        value="Y"
                        checked={driverStatus === "Y"}
                        onChange={() => setDriverStatus("Y")}
                        disabled={loading || driversLoading}
                      />
                      Yes
                    </label>
                    <label className="flex items-center gap-2">
                      <input
                        type="radio"
                        name="driverStatus"
                        value="N"
                        checked={driverStatus === "N"}
                        onChange={() => setDriverStatus("N")}
                        disabled={loading || driversLoading}
                      />
                      No
                    </label>
                  </div>
                </div>
              </>
            )}
          </div>
        </div>
        <div className="mt-6 card p-4">
          <h3 className="text-lg font-semibold mb-3">Driver Details</h3>
          {driversLoading ? (
            <div className="flex items-center justify-center py-10">
              <Loader />
            </div>
          ) : drivers.length === 0 ? (
            <div className="text-center text-gray-500">No drivers found</div>
          ) : (
            <GenericTable
              columns={driverColumns}
              data={drivers}
              enablePagination
              enableGlobalSearch
              enableExport
              exportConfig={{ copy: true, csv: true, excel: true, pdf: true }}
              showSerialNumber
            />
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}
