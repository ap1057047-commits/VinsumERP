"use client";

import RentForm from "@/components/agreementRent/RentForm";
import RentDetailsTable from "@/components/agreementRent/RentDetailsTable";
import VendorDetailsTable from "@/components/agreementRent/VendorDetailsTable";
import PageHeader from "@/components/common/PageHeader";
import DashboardLayout from "@/components/DashboardLayout";
import { SelectInput } from "@/components/common/SelectInput";
import { useEffect, useState } from "react";
import { agreementRentAPI } from "@/lib/api";
import { ActionButton } from "@/components/common/ActionButton";
import { BUTTON_COLOR, BUTTON_HOVER_COLOR } from "@/constants/style.constant";

export default function RentAgreementPage() {
  const [branchCode, setBranchCode] = useState("");
  const [branch, setBranch] = useState<string[]>([]);
  const [rentId, setRentId] = useState("");
  const [rentIds, setRentIds] = useState<string[]>([]);
  const [financialYears, setFinancialYears] = useState<string[]>([]);
  const [financialYear, setFinancialYear] = useState("");
  const [owner, setOwner] = useState("");
  const [branchAddress, setBranchAddress] = useState("");
  const [branchAddresses, setBranchAddresses] = useState<string[]>([]);
  const [agmtFromDate, setAgmtFromDate] = useState("");
  const [agmtToDate, setAgmtToDate] = useState("");
  const [agmtType, setAgmtType] = useState("");
  const [agmtStatus, setAgmtStatus] = useState("");
  const [advanceDetails, setAdvanceDetails] = useState("");
  const [agmtRentAmount, setAgmtRentAmount] = useState("");
  const [securityDeposit, setSecurityDeposit] = useState("");
  const [area, setArea] = useState("");

  useEffect(() => {
    // Fetch branch codes from API
    const fetchBranches = async () => {
      try {
        const response = await agreementRentAPI.getBranches();
        setBranch(response.data);
      } catch (error) {
        console.error("Failed to fetch branches:", error);
      }
    };

    fetchBranches();
  }, []);

  const fetchRentIds = async (branch: string) => {
    try {
      const response = await agreementRentAPI.getRentIds(branch);
      const fyRespnse = await agreementRentAPI.getFinancialYears();
      const branchAddrResponse = await agreementRentAPI.getBranchAddress(
        branch
      );
      setBranchAddresses(branchAddrResponse.data);
      setFinancialYears(fyRespnse.data);
      setRentIds(response.data);
    } catch (error) {
      console.error("Failed to fetch rent IDs:", error);
      setRentIds([]);
      setFinancialYears([]);
      setBranchAddresses([]);
    }
  };

  useEffect(() => {
    const fetchDetail = async (id: string) => {
      if (!id || id === "New") return;
      try {
        const res = await agreementRentAPI.getRentDetail(id);
        const data = Array.isArray(res?.data) ? res.data[0] : res?.data;
        if (!data) return;

        const get = (keys: string[]) => {
          for (const k of keys) {
            if (data[k] !== undefined && data[k] !== null) return data[k];
            const low = k.toLowerCase();
            if (data[low] !== undefined && data[low] !== null) return data[low];
          }
          return "";
        };

        setFinancialYear(
          get([
            "FINANCIAL_YEAR",
            "FinancialYear",
            "financialYear",
            "financial_year",
          ])
        );
        const ownerCode = get(["OwnerCode", "Ownercode", "owner_code"]);
        const ownerName = get(["OwnerName", "Ownername", "owner_name"]);
        if (ownerCode && ownerName) setOwner(`${ownerCode}>${ownerName}`);
        else setOwner(get(["Owner", "owner", "OwnerName"]));

        setBranchAddress(
          get(["BranchAddress", "branch_address", "branchAddress"])
        );
        setAgmtFromDate(get(["FromDate", "fromdate", "from_date"]));
        setAgmtToDate(get(["ToDate", "todate", "to_date"]));
        setAgmtRentAmount(
          get([
            "AgreementRentAmount",
            "agreementrentamount",
            "Agreement_Rent_Amount",
          ])
        );
        setAdvanceDetails(get(["AdvanceAmount", "amount", "adv_amt"]));
        setSecurityDeposit(get(["SecurityDepositAmount", "secdep_amt"]));
        setAgmtStatus(get(["Status", "status"]));
        setAgmtType(get(["RENT_TYPE", "RentType", "rent_type"]));
        setArea(get(["AREA", "Area"]));
      } catch (error) {
        console.error("Failed to fetch rent detail:", error);
      }
    };

    fetchDetail(rentId);
  }, [rentId]);

  const handleSubmit = () => {
    // client-side validation
    if (!branchCode) return alert("Please select Branch Code");
    if (!financialYear) return alert("Please select Financial Year");
    // Owner may be entered as code>name or plain text
    if (!owner) return alert("Please enter Owner");
    if (!branchAddress) return alert("Please select Branch Address");
    if (!agmtFromDate) return alert("Please select From Date");
    if (!agmtToDate) return alert("Please select To Date");

    const payload = {
      RentAgreementId: rentId || "New",
      FinancialYear: financialYear,
      BranchCode: branchCode,
      BranchAddress: branchAddress,
      Owner: owner,
      FromDate: agmtFromDate,
      ToDate: agmtToDate,
      AgreementRentAmount: agmtRentAmount || "0",
      AdvanceAmount: advanceDetails || "0",
      SecurityDepositAmount: securityDeposit || "0",
      Status: agmtStatus || "",
      CreatedBy: localStorage.getItem("UserCode") || "",
      RentType: agmtType || "",
      Area: area || "",
    };

    (async () => {
      try {
        const res = await agreementRentAPI.save(payload);
        if (res.data && res.data.success) {
          alert(res.data.message || "Saved");
          if (res.data.rentId) setRentId(res.data.rentId);
        } else if (res.data && res.data.error) {
          alert("Error: " + res.data.error);
        } else {
          alert("Unexpected response from server");
        }
      } catch (err: any) {
        console.error(err);
        alert(err?.response?.data?.error || err.message || "Save failed");
      }
    })();
  };

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Rent Agreement Details" />

        <div className="mt-2 grid grid-cols-12 gap-2 border border-gray-300 p-2 mb-2 text-sm items-center rounded">
          <div className="col-span-3">
            <SelectInput
              label="Branch Code"
              value={branchCode}
              onChange={(v) => {
                setBranchCode(v);
                fetchRentIds(v);
              }}
              options={branch.map((b) => ({ label: b, value: b }))}
            />
          </div>

          <div className="col-span-4">
            <SelectInput
              label="Rent ID"
              value={rentId}
              options={rentIds.map((o: any) => ({
                label: o.label,
                value: o.value,
              }))}
              onChange={setRentId}
            />
          </div>

          <div className="col-span-4 items-center flex gap-2">
            <ActionButton
              label="Excel"
              color={`${BUTTON_COLOR.EXCEL} ${BUTTON_HOVER_COLOR.EXCEL}`}
              onClick={handleSubmit}
            />
            <ActionButton
              label="SUBMIT"
              color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
              onClick={handleSubmit}
            />

            <ActionButton
              label="RELOAD"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={() => window.location.reload()}
            />
          </div>
        </div>

        <RentForm
          financialYear={financialYear}
          financialYears={financialYears}
          setFinancialYear={setFinancialYear}
          owner={owner}
          setOwner={setOwner}
          branchCode={branchCode}
          branchAddress={branchAddress}
          setBranchAddress={setBranchAddress}
          branchAddresses={branchAddresses}
          agmtFromDate={agmtFromDate}
          setAgmtFromDate={setAgmtFromDate}
          agmtToDate={agmtToDate}
          setAgmtToDate={setAgmtToDate}
          agmtType={agmtType}
          setAgmtType={setAgmtType}
          agmtStatus={agmtStatus}
          setAgmtStatus={setAgmtStatus}
          advanceDetails={advanceDetails}
          setAdvanceDetails={setAdvanceDetails}
          agmtRentAmount={agmtRentAmount}
          setAgmtRentAmount={setAgmtRentAmount}
          securityDeposit={securityDeposit}
          setSecurityDeposit={setSecurityDeposit}
          area={area}
          setArea={setArea}
        />

        <RentDetailsTable />
        <VendorDetailsTable />
      </div>
    </DashboardLayout>
  );
}
