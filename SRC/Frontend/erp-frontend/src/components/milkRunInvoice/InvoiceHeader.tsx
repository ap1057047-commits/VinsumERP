import React from "react";

export default function InvoiceHeader({ header }: { header: any }) {
    const branchAddress = header?.branchAddress || "KEELA NO-21/2, KHAWAT NO.175/90, FARIDABAD, HARYANA, 121004";
    const branchGST = header?.branchGST || "06AASCA2569B1ZO";

    return (
        <tr>
            <td colSpan={5} className="bg-gray-600 text-white text-left py-3 pl-4 align-middle">
                <div className="text-xl font-bold">Vinsum Axpress India Pvt. Ltd.</div>
                <div className="text-sm">{branchAddress}</div>
                <div className="text-sm">GST: {branchGST}</div>
            </td>
            <td className="bg-gray-600 text-white text-center align-middle py-3 pr-4">
                <img src="/logo.png" className="h-20 mx-auto" alt="Vinsum Axpress logo" />
            </td>
        </tr>
    );
}
