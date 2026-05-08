export default function FilterBar({
  onShow,
  onExcel,
}: {
  onShow: () => void;
  onExcel: () => void;
}) {
  return (
    <div className="grid grid-cols-12 gap-2 border border-gray-400 p-2 mb-2 text-sm">

      <div className="col-span-2">
        <label className="font-semibold block">Report Type</label>
        <div className="flex gap-2 mt-1">
          <label><input type="radio" defaultChecked /> Balance Sheet</label>
          <label><input type="radio" /> Profit Loss</label>
        </div>
      </div>

      <div className="col-span-2">
        <label className="font-semibold block">State</label>
        <select className="border border-blue-500 px-2 py-1 w-full text-xs">
          <option>ALL</option>
        </select>
      </div>

      <div className="col-span-2">
        <label className="font-semibold block">Report</label>
        <div className="flex gap-2 mt-1">
          <label><input type="radio" defaultChecked /> Upto Month</label>
          <label><input type="radio" /> B/w Month</label>
        </div>
      </div>

      <div className="col-span-2">
        <label className="font-semibold block">From</label>
        <input
          className="border border-blue-500 px-2 py-1 w-full text-xs"
          placeholder="MMM-YYYY"
        />
      </div>

      <div className="col-span-2">
        <label className="font-semibold block">To</label>
        <input
          className="border border-blue-500 px-2 py-1 w-full text-xs"
          placeholder="MMM-YYYY"
        />
      </div>

      <div className="col-span-1 flex items-end">
        <button
          onClick={onShow}
          className="bg-cyan-400 hover:bg-cyan-500 text-white px-4 py-2 text-sm rounded w-full"
        >
          Show
        </button>
      </div>

      <div className="col-span-1 flex items-end">
        <button
          onClick={onExcel}
          className="bg-green-500 hover:bg-green-600 text-white px-4 py-2 text-sm rounded w-full"
        >
          Export
        </button>
      </div>

    </div>
  );
}
