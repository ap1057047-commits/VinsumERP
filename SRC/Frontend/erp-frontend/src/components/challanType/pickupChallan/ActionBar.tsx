export default function ActionBar() {
  return (
    <div className="flex justify-end gap-3 border border-red-700 p-2 mb-2">
      <button className="bg-green-400 hover:bg-green-500 text-white px-6 py-2 rounded">
        Submit
      </button>
      <button className="bg-gray-600 hover:bg-gray-700 text-white px-6 py-2 rounded">
        Reload
      </button>
    </div>
  );
}
