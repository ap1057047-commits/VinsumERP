"use client";
import type { MsgType } from "../Types/types";

export default function Banner({ message, type }: { message: string; type?: MsgType }) {
  const cls =
    type === "error"
      ? "bg-red-100 border border-red-300 text-red-800"
      : type === "success"
      ? "bg-green-100 border border-green-300 text-green-800"
      : "bg-blue-100 border border-blue-300 text-blue-800";

  return (
    <div >
      <div className={`${cls} px-4 py-3 rounded text-center`} role="alert" aria-live="polite">
        {message}
      </div>
    </div>
  );
}
