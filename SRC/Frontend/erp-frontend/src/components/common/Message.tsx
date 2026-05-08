import React from "react";

type MessageProps = {
  type?: "error" | "success" | "info";
  children: React.ReactNode;
  className?: string;
};

const bgMap: Record<string, string> = {
  error: "bg-red-50 border-red-200 text-red-800",
  success: "bg-green-50 border-green-200 text-green-800",
  info: "bg-blue-50 border-blue-200 text-blue-800",
};

export default function Message({ type = "info", children, className = "" }: MessageProps) {
  return (
    <div className={`p-3 rounded border ${bgMap[type]} text-sm ${className}`}>{children}</div>
  );
}
