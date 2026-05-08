"use client";

import React, { useEffect, useState } from "react";
import CustomSelect from "@/components/Uiparts/CustomSelect";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";
import FieldLabel from "@/components/Uiparts/FieldLabel";

type ChargeRow = {
  chargeID: string;
  chargeDesc: string;
  rangeFrom: number;
  rangeTo: number;
  amount: number;
};

type TaxTriple = {
  cgstRate: number;
  sgstRate: number;
  igstRate: number;
};

export default function Add1019Page() {
  const [divMsg, setDivMsg] = useState("");
  const [chgWt, setChgWt] = useState<number>(0);
  const [ratePerKg, setRatePerKg] = useState<number>(0);
  const [charges, setCharges] = useState<ChargeRow[]>([]);
  const [grandTotal, setGrandTotal] = useState(0);
  const [selectedTax, setSelectedTax] = useState("");
  const [taxTriple, setTaxTriple] = useState<TaxTriple | null>(null);

  useEffect(() => {
    fetch("/api/add-1019/charges")
      .then((res) => res.json())
      .then((data) => setCharges(data));
  }, []);

  useEffect(() => {
    calculateTotals();
  }, [chgWt, ratePerKg, selectedTax, charges]);

  const parseTaxValue = (raw: string): TaxTriple | null => {
    try {
      const parts = raw.split(",");
      const [cgst, sgst, igst] = parts.map((p) => p.split("|"));
      return {
        cgstRate: Number(cgst[1]) || 0,
        sgstRate: Number(sgst[1]) || 0,
        igstRate: Number(igst[1]) || 0,
      };
    } catch {
      return null;
    }
  };

  const calculateTotals = () => {
    if (!selectedTax) {
      setDivMsg("Please Select Taxes Applicable!");
      return;
    }
    const taxes = parseTaxValue(selectedTax);
    setTaxTriple(taxes);

    let totalcol = 0;
    let newCharges = [...charges];

    newCharges = newCharges.map((ch) => {
      if (ch.chargeDesc.toUpperCase() === "FREIGHT" && ratePerKg > 0) {
        const result = Math.round(chgWt * ratePerKg);
        totalcol += result;
        return { ...ch, amount: result };
      }
      if (
        ch.chargeDesc.toUpperCase() !== "CGST" &&
        ch.chargeDesc.toUpperCase() !== "SGST" &&
        ch.chargeDesc.toUpperCase() !== "IGST"
      ) {
        totalcol += Math.round(ch.amount);
      }
      return ch;
    });

    let grand = totalcol;

    newCharges = newCharges.map((ch) => {
      if (ch.chargeDesc.toUpperCase() === "CGST") {
        const val = Math.round((totalcol * (taxes?.cgstRate || 0)) / 100);
        grand += val;
        return { ...ch, amount: val };
      }
      if (ch.chargeDesc.toUpperCase() === "SGST") {
        const val = Math.round((totalcol * (taxes?.sgstRate || 0)) / 100);
        grand += val;
        return { ...ch, amount: val };
      }
      if (ch.chargeDesc.toUpperCase() === "IGST") {
        const val = Math.round((totalcol * (taxes?.igstRate || 0)) / 100);
        grand += val;
        return { ...ch, amount: val };
      }
      return ch;
    });

    setCharges(newCharges);
    setGrandTotal(grand);
    setDivMsg("");
  };

  const handleSave = async () => {
    const res = await fetch("/api/add-1019/save", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ charges, total: grandTotal }),
    });
    const data = await res.json();
    if (data.success) {
      alert("Docket Updated Successfully!");
    } else {
      alert("Error: " + data.message);
    }
  };

  return (
    <div className="p-6">
      <h2 className="text-xl font-bold mb-4">DWB UPDATION (MANUAL RATES)</h2>

      <div className="bg-yellow-200 p-2 mb-4">{divMsg}</div>

      <div className="mb-4">
        <FieldLabel>CHGWeight</FieldLabel>
        <CustomInput
          name="chgWeight"
          type="number"
          value={chgWt.toString()}
          onChange={(e) => setChgWt(Number(e.target.value))}
        />
      </div>

      <div className="mb-4">
        <FieldLabel>Rate</FieldLabel>
        <CustomInput
          name="ratePerKg"
          type="number"
          value={ratePerKg.toString()}
          onChange={(e) => setRatePerKg(Number(e.target.value))}
        />
      </div>

      <div className="mb-4">
        <FieldLabel>Taxes Applicable</FieldLabel>
        <CustomSelect
        sizes="medium"
          name="taxSelect"
          value={selectedTax}
          onChange={(e) => setSelectedTax(e.target.value as string)}
          options={[
            {
              label: "CGST 9% + SGST 9% + IGST 18%",
              value: "CGST|9||,SGST|9||,IGST|18||",
            },
          ]}
        />
      </div>

      <table className="border w-full mb-4">
        <thead>
          <tr>
            <th>ChargeDesc</th>
            <th>Value</th>
          </tr>
        </thead>
        <tbody>
          {charges.map((ch, idx) => (
            <tr key={idx}>
              <td>{ch.chargeDesc}</td>
              <td>
                <CustomInput
                  name={`charge-${idx}`}
                  type="number"
                  value={ch.amount.toString()}
                  onChange={(e) => {
                    const val = Number(e.target.value);
                    const updated = [...charges];
                    updated[idx].amount = val;
                    setCharges(updated);
                  }}
                />
              </td>
            </tr>
          ))}
        </tbody>
      </table>

      <div className="mb-4">
        <b>TOTAL: {grandTotal}</b>
      </div>

      <CustomButton type="button" sizes="large" onClick={handleSave}>
        Freight Update
      </CustomButton>
    </div>
  );
}