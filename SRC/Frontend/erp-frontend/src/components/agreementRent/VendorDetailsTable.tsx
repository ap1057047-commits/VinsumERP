export default function VendorDetailsTable() {
  return (
    <div className="mt-2 border border-gray-400 overflow-x-auto text-[11px]">
      <div className="bg-gray-600 text-white text-center font-bold py-1">
        Vendor Detail
      </div>
      <table className="w-full border-collapse">
        <tbody>
          <tr className="bg-gray-200">
            <td className="border px-2">ABCDE1234F</td>
            <td className="border px-2">GSTIN123</td>
            <td className="border px-2">HDFC</td>
          </tr>
        </tbody>
      </table>
    </div>
  );
}
