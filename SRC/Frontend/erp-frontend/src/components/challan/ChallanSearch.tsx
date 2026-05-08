"use client";

import { useState } from "react";

export default function ChallanSearch({
  onSearch,
}: {
  onSearch: (challanNo: string) => void;
}) {
  const [value, setValue] = useState("");

  return (
    <div className="flex gap-2 items-center">
      <input
        className="border p-2 w-48"
        placeholder="Challan No"
        value={value}
        onChange={(e) => setValue(e.target.value)}
      />
      <button
        onClick={() => onSearch(value)}
        className="bg-blue-600 text-white px-4 py-2"
      >
        Search
      </button>
    </div>
  );
}
