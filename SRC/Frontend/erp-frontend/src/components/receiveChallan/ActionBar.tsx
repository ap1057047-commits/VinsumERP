export default function ActionBar({
  onSubmit,
  onReload,
}: {
  onSubmit: () => void;
  onReload: () => void;
}) {
  return (
    <div className="flex justify-end gap-2 border border-red-700 p-2 mb-2">
      <button
        onClick={onSubmit}
        className="bg-green-500 hover:bg-green-600 text-white px-6 py-2 rounded"
      >
        Submit
      </button>
      <button
        onClick={onReload}
        className="bg-gray-600 hover:bg-gray-700 text-white px-6 py-2 rounded"
      >
        Reload
      </button>
    </div>
  );
}
