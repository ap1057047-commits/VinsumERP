"use client";

import React, { useState, useRef, useCallback } from "react";
import { Formik, Form } from "formik";
import DashboardLayout from "@/components/DashboardLayout";
import Grid from "@mui/material/Grid";
import SearchIcon from "@mui/icons-material/Search";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import CustomInput from "@/components/Uiparts/CustomInput";

import PrintIcon from "@mui/icons-material/Print";
import Loader from "@/components/Uiparts/Loader";
import { API_BASE_URL } from "@/config/api";

const fetchDocketData = async (docketNo: string) => {
    // const res = await fetch(`${API_BASE_URL}Print/docket/${docketNo}`);
    // if (!res.ok) throw new Error(await res.text());
    // return res.json();

    return JSON.parse('{"docketDetails": {"dwbno": 1234567890,"dwbDate": "18 Oct 2025","productCode": "DOMEX","totalPcs": 10,"actualWeight": 150,"chargableWeight": 160,"paymentType": "To Pay","totalDeclaredValue": 50000,"purmitno": "P-1234","cod": 0,"packing": "Box","material": "Cardboard","origin": "Delhi Main Hub","destination": "Mumbai Vikhroli","cnor": "Shipper Systems Pvt Ltd","cnoradd": "Plot 10, Industrial Area,Delhi,Delhi-110001,India","cnorGstin": "07ABCDE1234FGZH","cnorMob": "9876500001","shipperCode": 100002,"cnee": "Consignee Logistics LLC","cneeadd": "Godown 5, Eastern Express Hwy,Mumbai,Maharashtra-400079,India","cneeGstin": "27XYZAB5678C1Z2","cneeMob": "9988700002","consigneeCode": 100003,"pService": "Standard","pServiceType": "STD","otherLrno": "VEH1234","otherTransport": "Self","specialInstruction": "Handle with care.","lbh": "100>80>50"},"invoiceItems": [{"invoiceNo": "INV-2025-001","date": "18-Oct-2025","partName": "ITEM-A","partNo": "PARTA-001","noOfPcs": 10,"ewaybillno": "123456789012","itemValue": 50000}],"charges": [{"chargeDesc": "Freight Charge","value": 12000},{"chargeDesc": "Fuel Surcharge","value": 2200}],"packagingDetails": [{"rpeType": "KIT","rpeIdKitId": "MASTER-KIT-A","quantity": 1,"partName": null,"remarks": "Kit for flow A-DEL-MUM"}],"amountInWords": "and Ten","paymentChecks": {"BOD": true,"FOC": true,"PAID": true,"TBB": true,"ToPay": true,"G2G": true},"productChecks": {"Air": true,"Train": true,"Express": true,"Road": true},"serviceChecks": {"Transportation": true,"Packaging": true},"serviceTypeChecks": {"Issue": true,"Transfer": true,"Collection": true,"Return": true,"G2G": true}}')
};

const PrintLayout: React.FC<{ data: any, amountInWords: any, itemsData: [], packagingDetails: [], charges: [], paymentChecks: any, productChecks: any, serviceChecks: any, serviceTypeChecks: any }> = ({ data, amountInWords, itemsData, packagingDetails, charges, paymentChecks, productChecks, serviceChecks, serviceTypeChecks }) => {
    return (
        <div id="print-panel" className="p-4 bg-white shadow-xl mx-auto my-6">
            <table className="w-full leading-tight">
                <tr>
                    <td colSpan={3} align="left">
                        <img src="Images/logo.jpg" alt="" />
                        <br />
                        PAN No. : AASCA2569B
                        <br />
                        STATE CODE :
                    </td>
                    <td colSpan={6} align="left">
                        <b>
                            <span style={{ fontSize: "20px" }}>
                                <span style={{ color: "red" }}>VIN</span>
                                SUM
                                <span style={{ fontStyle: "italic", fontFamily: "sans-serif", marginLeft: "5px" }}>AXPRESS</span>
                            </span>
                            <span style={{ fontSize: "14px", marginLeft: "5px" }}>INDIA PVT. LTD.</span>
                        </b>
                        <br />
                        Corp. Office : 404, First Floor, Udyog Vihar, Phase IV,<br />
                        Gurugram, Haryana, India 122015<br />
                        Tel. : +91 124 4070191 I email : info@vinsumaxpress.com<br />
                        www.vinsumaxpress.com
                    </td>
                    <td colSpan={2} style={{ verticalAlign: "top" }} align="right">
                        <b>
                            <span style={{ fontSize: "28px", color: "red" }}>POD COPY</span>
                        </b>
                        <br />
                        <br />
                        <br />
                        OWNER'S RISK
                    </td>
                </tr>
            </table>
            <table className="border fleet-table text-xs">
                <tr>
                    <td colSpan={7} className="border">
                        <b>NOTE: This Consignment is booked Owner's Risk * Subject to Gurugram Jurisdiction only.</b>
                    </td>
                    <td colSpan={4} align="center" className="border">Tick (&#10004;) which is applicable
                    </td>
                </tr>
                <tr>
                    <td colSpan={5} rowSpan={3} style={{ verticalAlign: "top", borderRight: "none" }} className="border">Consignor Name & Address
                        <br />
                        <br />
                        <span style={{}}>
                            {data.cnor}
                        </span>
                        <br />
                        <span style={{}}>
                            {data.cnoradd}
                        </span>
                    </td>
                    <td style={{ width: "9%" }} className="border">Cnor Code</td>
                    <td style={{ width: "9%", borderLeft: "none" }} className="border">
                        {data.shipperCode}
                    </td>
                    <td style={{ width: "7%", border: "none" }} align="center">
                        <b>
                            <label htmlFor="chkToPay" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkToPay"
                                    checked={!!(paymentChecks?.ToPay)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>To Pay</span>
                            </label>
                        </b>
                    </td>
                    <td style={{ width: "7%", border: "none" }} align="center">
                        <b>
                            <label htmlFor="chkTbb" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkToPaid"
                                    checked={!!(paymentChecks?.PAID)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Paid</span>
                            </label>
                        </b>
                    </td>
                    <td style={{ width: "7%", border: "none" }} align="center">
                        <b>
                            <label htmlFor="chkTbb" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkTbb"
                                    checked={!!(paymentChecks?.TBB)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>TBB</span>
                            </label>
                        </b>
                    </td>
                    <td style={{ width: "8%" }} align="center">
                        <b>
                            <label htmlFor="chkBod" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkBod"
                                    checked={!!(paymentChecks?.BOD)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>BOD</span>
                            </label>
                        </b>
                    </td>
                </tr>
                <tr>
                    <td rowSpan={2} colSpan={2} style={{ borderRight: "none" }} align="center" className="border"></td>
                    <td style={{ borderRight: "none" }} align="center" className="border" colSpan={3}>
                        <b>
                            <label htmlFor="chkG2G" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkG2G"
                                    checked={!!(paymentChecks?.G2G)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>G2G</span>
                            </label>
                        </b>
                    </td>
                    <td style={{ borderLeft: "none" }} align="center" className="border">
                        <b>
                            <label htmlFor="chkFoc" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkFoc"
                                    checked={!!(paymentChecks?.FOC)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>FOC</span>
                            </label>
                        </b>
                    </td>
                </tr>
                <tr>
                    <td style={{ borderRight: "none" }} align="center" className="border">
                        <b>
                            <label htmlFor="chkRoad" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkRoad"
                                    checked={!!(productChecks?.Road)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Road</span>
                            </label>
                        </b>
                    </td>

                    <td style={{ borderLeft: "none", borderRight: "none" }} align="center" className="border">
                        <b>
                            <label htmlFor="chkTrain" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkTrain"
                                    checked={!!(productChecks?.Train)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Train</span>
                            </label>
                        </b>
                    </td>

                    <td style={{ borderLeft: "none", borderRight: "none" }} align="center" className="border">
                        <b>
                            <label htmlFor="chkAir" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkAir"
                                    checked={!!(productChecks?.Air)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Air</span>
                            </label>
                        </b>
                    </td>

                    <td style={{ borderLeft: "none" }} align="center" className="border">
                        <b>
                            <label htmlFor="chkExpress" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkExpress"
                                    checked={!!(productChecks?.Express)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Express</span>
                            </label>
                        </b>
                    </td>
                </tr>
                <tr>
                    <td style={{ width: "9%" }} className="border">
                        <span style={{ color: "red" }}>Pin No.</span>
                    </td>
                    <td style={{ width: "11%" }} className="border"></td>
                    <td style={{ width: "9%" }} className="border">
                        <span style={{ color: "red" }}>Mob. No.</span>
                    </td>
                    <td colSpan={2} className="border">
                        {data.cnorMob}
                    </td>
                    <td style={{ width: "9%" }} className="border">
                        <span style={{ color: "red" }}>GST No.</span>
                    </td>
                    <td style={{ width: "11%" }} className="border">
                        {data.cnorGstin}
                    </td>
                    <td style={{ borderRight: "none" }} className="border">SERVICE</td>
                    <td style={{ borderLeft: "none", borderRight: "none" }} align="center" className="border">
                        <b>
                            <label htmlFor="chkTransportation" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkTransportation"
                                    checked={!!(serviceChecks?.Transportation)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Transportation</span>
                            </label>
                        </b>

                    </td>
                    <td style={{ borderLeft: "none", borderRight: "none" }} align="center" className="border">

                    </td>
                    <td style={{ borderLeft: "none" }} align="center" className="border">
                        <b>
                            <label htmlFor="chkPackaging" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkPackaging"
                                    checked={!!(serviceChecks?.Packaging)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Packaging</span>
                            </label>
                        </b>
                    </td>
                </tr>
                <tr>
                    <td colSpan={5} rowSpan={5} style={{ verticalAlign: "top", borderRight: "none" }}>
                        Consignee Name & Address
                        <br />
                        <br />
                        <span style={{}}>
                            {data.cnee}
                        </span>
                        <br />
                        <span style={{}}>
                            {data.cneeadd}
                        </span>
                    </td>
                    <td className="border">
                        Cnee Code
                    </td>
                    <td className="border">
                        {data.consigneeCode}
                    </td>
                    <td colSpan={4}>
                        Applicable only in Vinsum Packaging
                    </td>
                </tr>
                <tr>
                    <td rowSpan={2} colSpan={2} style={{ borderRight: "none" }} align="center" className="border"></td>
                    <td style={{ borderRight: "none" }} align="center" className="border" colSpan={3}>
                        <b>
                            <label htmlFor="chkIssue" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkIssue"
                                    checked={!!(serviceTypeChecks?.Issue)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Issue</span>
                            </label>
                        </b>
                    </td>
                    <td style={{ borderLeft: "none" }} align="center" className="border">
                        <b>
                            <label htmlFor="chkTransfer" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkTransfer"
                                    checked={!!(serviceTypeChecks?.Transfer)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Transfer</span>
                            </label>
                        </b>
                    </td>
                </tr>
                <tr>
                    <td colSpan={4} className="border">
                        In case of Collection & Return, Please mention Customer Name
                    </td>
                </tr>
                <tr>
                    <td rowSpan={2} colSpan={2} style={{ borderRight: "none" }} align="center" className="border"></td>
                    <td style={{ borderRight: "none" }} align="center" className="border" colSpan={3}>
                        <b>
                            <label htmlFor="chkCollection" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkCollection"
                                    checked={!!(serviceTypeChecks?.Collection)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Collection</span>
                            </label>
                        </b>
                    </td>
                    <td style={{ borderLeft: "none" }} align="center" className="border">
                        <b>
                            <label htmlFor="chkReturn" className="flex items-center space-x-2 text-sm text-gray-800">
                                <input
                                    type="checkbox"
                                    id="chkReturn"
                                    checked={!!(serviceTypeChecks?.Return)}
                                    className="h-4 w-4 accent-blue-600 cursor-pointer disabled:cursor-not-allowed"
                                />
                                <span>Return</span>
                            </label>
                        </b>
                    </td>
                </tr>
                <tr>
                    <td colSpan={4} className="border">
                        Customer Name :-
                    </td>
                </tr>
                <tr>
                    <td style={{ width: "9%" }} className="border">
                        <span style={{ color: "red" }}>Pin No.</span>
                    </td>
                    <td style={{ width: "11%" }} className="border"></td>
                    <td style={{ width: "9%" }} className="border">
                        <span style={{ color: "red" }}>Mob. No.</span>
                    </td>
                    <td colSpan={2} className="border">
                        {data.cneeMob}
                    </td>
                    <td style={{ width: "9%" }} className="border">
                        <span style={{ color: "red" }}>GST No.</span>
                    </td>
                    <td style={{ width: "11%" }} className="border">
                        {data.cneeGstin}
                    </td>
                    <td colSpan={4}>FORWARDERCONSIGNMENT NOTE NON NEGOTIABLE</td>
                </tr>
                <tr className="border">
                    <td className="border">Type of Packing
                    </td>
                    <td colSpan={3} className="border">Description (said to contain)
                    </td>
                    <td style={{ width: "11%" }} align="center" className="border">Actual Weight
                    </td>
                    <td align="center" className="border">Charged Weight
                    </td>
                    <td align="center" className="border">Rate
                    </td>
                    <td style={{ borderBottom: "none", verticalAlign: "bottom" }} className="border">Consignment
                    </td>
                    <td colSpan={3} rowSpan={2}>
                        <b>
                            <span style={{ fontSize: "larger", color: "red" }}>
                                &nbsp; VS: &nbsp; {data.dwbno}
                            </span>
                        </b>
                    </td>
                </tr>
                <tr className="border">
                    <td className="border">
                        {data.packing}
                    </td>
                    <td colSpan={3} className="border">
                        {data.material}
                    </td>
                    <td align="center" className="border">
                        {data.actualWeight}
                    </td>
                    <td align="center" className="border">
                        {data.chargableWeight}
                    </td>
                    <td></td>
                    <td style={{ borderTop: "none", verticalAlign: "top" }} className="border">
                        Note No
                    </td>
                </tr>
                <tr>
                    <td rowSpan={2} style={{ verticalAlign: "top" }} className="border">No. Of Pkgs:
                        <br />
                        <br />
                        {itemsData.length}
                    </td>
                    <td align="center" className="border">Length
                    </td>
                    <td align="center" className="border">width
                    </td>
                    <td style={{ width: "11%" }} align="center" className="border">Height
                    </td>
                    <td align="center" className="border">Private Marks
                    </td>
                    <td></td>
                    <td></td>
                    <td className="border">
                        Date
                    </td>
                    <td className="border">
                        <span style={{ fontSize: "smaller" }}>
                            <b>
                                {data.dwbDate}
                            </b>
                        </span>
                    </td>
                    <td className="border">Time</td>
                    <td className="border"></td>
                </tr>
                <tr>
                    <td align="center" className="border">
                        {data.lbh.split(">")[0]}
                    </td>
                    <td align="center" className="border">
                        {data.lbh.split(">")[1]}
                    </td>
                    <td align="center" className="border">
                        {data.lbh.split(">")[2]}
                    </td>
                    <td colSpan={3} rowSpan={2} className="border">
                        Declared value Rs. &nbsp;
                        {charges
                            ?.filter((c: { chargeDesc?: string; value?: number }) => /Freight/i.test(c.chargeDesc || ''))
                            .reduce((s: number, c: { value?: number }) => s + Number(c.value || 0), 0) || 0}
                    </td>
                    <td className="border">From
                    </td>
                    <td className="border">
                        {data.from}
                    </td>
                    <td className="border">
                        To
                    </td>
                    <td className="border">
                        {data.to}
                    </td>
                </tr>
                <tr>
                    <td colSpan={4} className="border">
                        (Dimension of Consignment in Inches only)
                    </td>
                    <td colSpan={3} className="border"></td>
                    <td className="border">Amount Rs.</td>
                </tr>
                <tr>
                    <td colSpan={8} style={{ verticalAlign: "top" }}>
                        <table className="w-full border border-gray-400 text-xs mt-2 border-collapse">
                            <thead>
                                <tr className="bg-gray-100 text-gray-900">
                                    <th className="border border-gray-400 px-2 py-1 text-left">Invoice No</th>
                                    <th className="border border-gray-400 px-2 py-1 text-left">Date</th>
                                    <th className="border border-gray-400 px-2 py-1 text-left">Part Name</th>
                                    <th className="border border-gray-400 px-2 py-1 text-left">Part No</th>
                                    <th className="border border-gray-400 px-2 py-1 text-right">No. of Pcs</th>
                                    <th className="border border-gray-400 px-2 py-1 text-left">E-Way Bill No</th>
                                    <th className="border border-gray-400 px-2 py-1 text-right">Item Value (Rs.)</th>
                                </tr>
                            </thead>
                            <tbody>
                                {itemsData.length > 0 ? (
                                    itemsData.map((item: any, index) => (
                                        <tr
                                            key={index}
                                            className={index % 2 === 0 ? "bg-white" : "bg-gray-50"}
                                        >
                                            <td className="border border-gray-400 px-2 py-1">{item.invoiceNo || "-"}</td>
                                            <td className="border border-gray-400 px-2 py-1">{item.date || "-"}</td>
                                            <td className="border border-gray-400 px-2 py-1">{item.partName || "-"}</td>
                                            <td className="border border-gray-400 px-2 py-1">{item.partNo || "-"}</td>
                                            <td className="border border-gray-400 px-2 py-1 text-right">{item.noOfPcs || 0}</td>
                                            <td className="border border-gray-400 px-2 py-1">{item.ewaybillno || "-"}</td>
                                            <td className="border border-gray-400 px-2 py-1 text-right">
                                                {item.itemValue ? item.itemValue.toFixed(2) : "0.00"}
                                            </td>
                                        </tr>
                                    ))
                                ) : (
                                    <tr>
                                        <td
                                            colSpan={7}
                                            className="border border-gray-400 px-2 py-2 text-center text-gray-500"
                                        >
                                            No invoice records found
                                        </td>
                                    </tr>
                                )}
                            </tbody>
                        </table>
                    </td>
                    <td colSpan={3} rowSpan={5} style={{ verticalAlign: "top" }}>
                        <table className="w-full border border-gray-400 text-xs mt-2 border-collapse">
                            <thead>
                                <tr className="bg-gray-100 text-gray-900">
                                    <th className="border border-gray-400 px-2 py-1 text-left w-3/4">Charge Type</th>
                                    <th className="border border-gray-400 px-2 py-1 text-right w-1/4">Amount (Rs.)</th>
                                </tr>
                            </thead>
                            <tbody>
                                {charges?.length > 0 ? (
                                    charges.map((item: any, index: number) => (
                                        <tr
                                            key={index}
                                            className={index % 2 === 0 ? "bg-white" : "bg-gray-50"}
                                        >
                                            <td className="border border-gray-400 px-2 py-1">
                                                <b>{item.chargeDesc}</b>
                                            </td>
                                            <td className="border border-gray-400 px-2 py-1 text-right">
                                                {Number(item.value).toFixed(2)}
                                            </td>
                                        </tr>
                                    ))
                                ) : (
                                    <tr>
                                        <td
                                            colSpan={2}
                                            className="border border-gray-400 px-2 py-2 text-center text-gray-500"
                                        >
                                            No charges available
                                        </td>
                                    </tr>
                                )}
                            </tbody>
                            <tfoot>
                                <tr className="font-bold bg-gray-100">
                                    <td className="border border-gray-400 px-2 py-1 text-left">Total</td>
                                    <td className="border border-gray-400 px-2 py-1 text-right">
                                        {
                                            (charges as { value?: number }[]).reduce((sum, c) => sum + (Number(c.value) || 0), 0) || 0
                                        }
                                    </td>
                                </tr>
                            </tfoot>
                        </table>
                        <br />
                        {amountInWords}
                    </td>
                </tr>
                <tr style={{ height: "30px" }}>
                    <td colSpan={8} align="center" style={{ verticalAlign: "top", borderBottom: "none" }}>
                        Returnable Packaging Equipment Details (RPE)
                    </td>
                </tr>
                <tr>
                    <td colSpan={8} style={{ verticalAlign: "top" }}>
                        <table className="w-full border border-gray-400 text-xs border-collapse">
                            <thead>
                                <tr className="bg-gray-100 text-gray-900">
                                    <th className="border border-gray-400 px-2 py-1 text-left">RPE Type</th>
                                    <th className="border border-gray-400 px-2 py-1 text-left">RPE / Kit ID</th>
                                    <th className="border border-gray-400 px-2 py-1 text-right">Quantity</th>
                                    <th className="border border-gray-400 px-2 py-1 text-left">Part Name</th>
                                    <th className="border border-gray-400 px-2 py-1 text-left">Remarks</th>
                                </tr>
                            </thead>
                            <tbody>
                                {packagingDetails.length > 0 ? (
                                    packagingDetails.map((item: any, index) => (
                                        <tr
                                            key={index}
                                            className={index % 2 === 0 ? "bg-white" : "bg-gray-50"}
                                        >
                                            <td className="border border-gray-400 px-2 py-1">{item.rpeType || "-"}</td>
                                            <td className="border border-gray-400 px-2 py-1">{item.rpeIdKitId || "-"}</td>
                                            <td className="border border-gray-400 px-2 py-1 text-right">{item.quantity ?? 0}</td>
                                            <td className="border border-gray-400 px-2 py-1">{item.partName || "-"}</td>
                                            <td className="border border-gray-400 px-2 py-1">{item.remarks || "-"}</td>
                                        </tr>
                                    ))
                                ) : (
                                    <tr>
                                        <td
                                            colSpan={5}
                                            className="border border-gray-400 px-2 py-2 text-center text-gray-500"
                                        >
                                            No packaging details found
                                        </td>
                                    </tr>
                                )}
                            </tbody>
                        </table>
                    </td>
                </tr>
                <tr style={{ height: "30px" }} className="border">
                    <td colSpan={2} className="border">applicable in case of packaging services</td>
                    <td style={{ verticalAlign: "top" }} className="border">
                        LR No.: {data.otherLrno}
                    </td>
                    <td colSpan={3} rowSpan={2} style={{ verticalAlign: "top" }} className="border">
                        Special Instructions
                        <br />
                        {data.specialInstruction}
                    </td>
                    <td rowSpan={2} style={{ verticalAlign: "top" }} className="border">
                        Shipper's Signature
                    </td>
                    <td rowSpan={2} style={{ verticalAlign: "top" }} className="border">
                        Receiver's Sign with Stamp
                    </td>
                </tr>
                <tr style={{ height: "90px" }}>
                    <td colSpan={2} style={{ verticalAlign: "top" }} className="border">Other Transporter Name & Contact No. <br />
                        {data.otherTransport}
                    </td>
                    <td style={{ verticalAlign: "top" }} className="border">
                        GRN No & Date
                    </td>
                </tr>
                <tr>
                    <td colSpan={8} rowSpan={2} className="border py-4 px-1">
                        <span style={{ color: "red", fontSize: "small", verticalAlign: "top" }}>
                            CAUTION: This consignment note is not to be negotiated through any Bank / Finance Institution / Agency for collection discounting of credit purpose consignment. This content will not be received or accepted for carriage which is inflammable, explosive, dangerous or damaging nature unless permitted by government and unless properly and securely packed in accordance with existing regulations. If any prior to booking of such goods the consignor shall give notice to such goods shall be liable to the carrier for all loss, damage destruction of expense directly or indirectly.
                        </span>
                    </td>
                    <td colSpan={3} className="border">For Vinusm Axpress India Pvt. Ltd.</td>
                </tr>
                <tr style={{ height: "60px" }}>
                    <td align="center" style={{ verticalAlign: "top" }} className="border">
                        <span style={{ fontSize: "xx-small" }}>Prepared By Sign & Emp Code</span>
                    </td>
                    <td align="center" style={{ verticalAlign: "top" }} className="border">
                        <span style={{ fontSize: "xx-small" }}>Marking By Sign & Emp Code</span>
                    </td>
                    <td align="center" style={{ verticalAlign: "top" }} className="border">
                        <span style={{ fontSize: "xx-small" }}>Checked By Sign & Emp Code</span>
                    </td>
                </tr>
            </table>
        </div >
    );
};

type FormValues = {
    docketNo: string;
};

const initialValues: FormValues = {
    docketNo: "",
};

export default function DocketPrintPage() {
    const [docketData, setDocketData] = useState<null>(null);
    const [itemsData, setItemsData] = useState<[]>([]);
    const [packagingDetails, setPackagingDetails] = useState<[]>([]);
    const [amountInWords, setAmountInWords] = useState<null>(null);
    const [charges, setCharges] = useState<[]>([]);
    const [paymentChecks, setPaymentChecks] = useState<{}>({});
    const [productChecks, setProductChecks] = useState<{}>({});
    const [serviceChecks, setServiceChecks] = useState<{}>({});
    const [serviceTypeChecks, setServiceTypeChecks] = useState<{}>({});

    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const printPanelRef = useRef<HTMLDivElement>(null);

    const handleSearch = useCallback(async (values: FormValues) => {
        setLoading(true);
        setError(null);
        setDocketData(null);

        // Basic validation
        if (!values.docketNo) {
            setError("Please enter a Docket Number.");
            setLoading(false);
            return;
        }

        try {
            const data = await fetchDocketData(values.docketNo);
            if (data) {
                setDocketData(data.docketDetails);
                setAmountInWords(data.amountInWords);
                setItemsData(data.invoiceItems);
                setPackagingDetails(data.packagingDetails);
                setCharges(data.charges);
                setPaymentChecks(data.paymentChecks);
                setProductChecks(data.productChecks);
                setServiceChecks(data.serviceChecks);
                setServiceTypeChecks(data.serviceTypeChecks);
            } else {
                setError(`Docket number ${values.docketNo} not found.`);
            }
        } catch (e) {
            console.error("Fetch Error:", e);
            setError("An error occurred while fetching docket details.");
        } finally {
            setLoading(false);
        }
    }, []);

    const handlePrint = useCallback(() => {
        if (printPanelRef.current) {
            const panel = printPanelRef.current;
            const printWindow = window.open('', '', 'height=600,width=800');

            if (printWindow) {
                printWindow.document.write('<html><head><title>Consignment Note</title>');
                printWindow.document.write(`
                <style>
                    @media print {
                        body, table { margin: 0; padding: 0; font-family: sans-serif; }
                        table { width: 100%; border-collapse: collapse; }
                        td, th {
                            border: 1px solid #000 !important;
                            padding: 4px;
                            vertical-align: top;
                        }
                        tr td, tr th { border-right: 1px solid #000 !important; border-bottom: 1px solid #000 !important; }
                        table table td, table table th { border: 1px solid #000 !important; }
                        .bg-gray-100 { background-color: #f3f4f6 !important; -webkit-print-color-adjust: exact; color-adjust: exact; }
                        .bg-gray-50 { background-color: #f9fafb !important; -webkit-print-color-adjust: exact; color-adjust: exact; }
                    }
                </style>
            `);
                printWindow.document.write('</head><body onload="window.print(); window.close();">');
                printWindow.document.write(panel.innerHTML);
                printWindow.document.write('</body></html>');
                printWindow.document.close();
            }
        }
    }, []);


    return (
        <DashboardLayout>
            <div className="p-4 bg-white rounded-lg shadow-md">
                <h1 className="text-xl font-bold text-gray-700 mb-4">DWB PRINT</h1>

                <Formik initialValues={initialValues} onSubmit={handleSearch}>
                    {({ values, handleChange, handleBlur }) => (
                        <Form>
                            <Grid container spacing={2} alignItems="center" className="l-0">
                                {/* Docket No Input (Equivalent to txtdocketprint) */}
                                <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                    {/* Using standard input features instead of Formik Field for simplicity here */}
                                    <CustomInput
                                        name="docketNo"
                                        placeholder="Enter Docket Number"
                                        value={values.docketNo}
                                        onChange={handleChange}
                                    />
                                </Grid>

                                {/* Search Button (Equivalent to btnshow) */}
                                <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                    <CustomButton type="submit" icon={<SearchIcon />} style={{ marginBottom: "1.5rem" }}>
                                        Show Details
                                    </CustomButton>
                                </Grid>

                                {/* Print Button */}
                                {docketData && (
                                    <Grid container rowSpacing={1} columnSpacing={{ xs: 1, sm: 2, md: 3 }}>
                                        <CustomButton onClick={handlePrint} icon={<PrintIcon />} color="primary" style={{ marginBottom: "1.5rem" }}>
                                            Print Docket
                                        </CustomButton>
                                    </Grid>
                                )}
                            </Grid>
                        </Form>
                    )}
                </Formik>

                {/* Display Area */}
                <div className="mt-6">
                    {loading && <Loader />}
                    {error && (
                        <div className="p-4 bg-red-100 text-red-700 border border-red-400 rounded-md">
                            Error: {error}
                        </div>
                    )}
                    {docketData && (
                        // Use the ref on a container element that holds the PrintLayout
                        <div ref={printPanelRef}>
                            <PrintLayout data={docketData} amountInWords={amountInWords} itemsData={itemsData} packagingDetails={packagingDetails} charges={charges} paymentChecks={paymentChecks} productChecks={productChecks} serviceChecks={serviceChecks} serviceTypeChecks={serviceTypeChecks} />
                        </div>
                    )}
                </div>
            </div>
        </DashboardLayout>
    );
}