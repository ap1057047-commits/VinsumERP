export default function RentDetailsTable() {
  return (
    <div className="mt-2 border border-gray-400 overflow-x-auto text-[11px]">
      <div className="bg-gray-600 text-white text-center font-bold py-1">
        Rent Detail
      </div>
      <table className="w-full border-collapse">
        <tbody>
          <tr className="bg-gray-200">
            <td className="border px-2">2526001</td>
            <td className="border px-2">ADB</td>
            <td className="border px-2">25000</td>
            <td className="border px-2">Office</td>
            <td className="border px-2">1200</td>
          </tr>
        </tbody>
      </table>
    </div>
  );
}
