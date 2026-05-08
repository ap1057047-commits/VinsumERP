export default function ActionButtons() {
    return (
        <div className="flex gap-2 mb-2">
            <button className="bg-red-500 text-white px-5 py-1 rounded">
                PDF
            </button>
            <button className="bg-blue-600 text-white px-5 py-1 rounded">
                Excel
            </button>

            <div className="ml-auto flex items-center gap-2">
                <span className="text-sm">Search:</span>
                <input className="border px-2 py-1 text-sm w-40" />
            </div>
        </div>
    );
}
