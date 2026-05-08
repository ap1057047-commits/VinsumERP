"use client";

export default function PrintWrapper({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <div
      id="print-area"
      className="max-w-[1400px] mx-auto border text-[13px] text-blue-900 font-verdana"
    >
      {children}
    </div>
  );
}
