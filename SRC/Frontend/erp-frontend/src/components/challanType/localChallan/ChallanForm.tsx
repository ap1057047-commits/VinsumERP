export default function ChallanForm() {
  const cell = "border border-red-600 px-2 py-2 text-sm";

  return (
    <table className="w-full border-collapse border border-red-600 mb-2">
      <tbody>
        <tr>
          <td className={cell}>Date:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full text-sm">
              <option>[Select]</option>
              <option>16/Dec/2025</option>
            </select>
          </td>

          <td className={cell}>To Branch:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full text-sm">
              <option>[Select]</option>
              <option>GGN</option>
              <option>DEL</option>
            </select>
          </td>

          <td className={cell}>Data Transfer:</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full text-sm">
              <option>[Select]</option>
              <option>Yes</option>
              <option>No</option>
            </select>
          </td>

          <td className={cell}>Vehicle No:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full text-sm" />
          </td>

          <td className={cell}>TCS No / Fleet No</td>
          <td className={cell}>
            <select className="border px-2 py-1 w-full text-sm">
              <option>[Select]</option>
            </select>
          </td>
        </tr>

        <tr>
          <td className={cell}>Docket No:</td>
          <td className={cell}>
            <input className="border px-2 py-1 w-full text-sm" />
          </td>

          <td className={cell}>
            <button className="bg-cyan-400 hover:bg-cyan-500 text-white px-6 py-2 rounded">
              Search
            </button>
          </td>

          <td className={cell}>Opening Km:</td>
          <td className={cell} colSpan={2}>
            <input className="border px-2 py-1 w-full text-sm" />
          </td>

          <td className={cell}>Remark:</td>
          <td className={cell} colSpan={3}>
            <input className="border px-2 py-1 w-full text-sm" />
          </td>

          <td className={cell}>
            <div className="flex items-center gap-2">
              <div className="w-10 h-4 bg-orange-500" />
              <span className="text-xs">* Eway Bill Expired</span>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  );
}
