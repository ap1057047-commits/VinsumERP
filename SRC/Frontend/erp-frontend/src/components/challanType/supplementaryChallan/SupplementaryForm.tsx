export default function SupplementaryForm() {
  const cell = "border border-red-600 px-2 py-2 text-sm";

  return (
    <table className="w-full border-collapse border border-red-600 mb-3">
      <tbody>
        <tr>
          <td className={cell}>Date:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>[Select]</option>
            </select>
          </td>

          <td className={cell}>To Branch:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>[Select]</option>
            </select>
          </td>

          <td className={cell}>Mode:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full">
              <option>ROAD</option>
              <option>TRAIN</option>
              <option>AIR</option>
            </select>
          </td>

          <td className={cell}>Vehicle / Train / Flt No:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>
        </tr>

        <tr>
          <td className={cell}>Seal No:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>Docket No:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell} colSpan={2}>
            <button className="bg-sky-400 hover:bg-sky-500 text-white px-4 py-2 rounded">
              Search Docket No
            </button>
          </td>

          <td className={cell}>Remark:</td>
          <td className={cell} colSpan={2}>
            <input className="border px-2 py-1 w-full" />
          </td>

          <td className={cell}>
            <div className="flex items-center gap-2">
              <div className="w-12 h-5 bg-orange-600" />
              <span className="text-xs">Eway Bill Expired</span>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  );
}
