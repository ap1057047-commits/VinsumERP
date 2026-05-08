"use client";

import { useEffect, useState } from "react";
import styles from "./style.module.css";
import DashboardLayout from "@/components/DashboardLayout";
import api from "@/lib/api";

type Announcement = {
  srNo: number;
  policyName: string;
  policyLink: string;
};

export default function HRMSAnnouncementPage() {
  const [data, setData] = useState<Announcement[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    fetchAnnouncements();
  }, []);

  const fetchAnnouncements = async () => {
    try {
      setLoading(true);
      setError("");

      const res = await api.get("/hrms/announcements");
      const result = res.data;

      if (!result.success) {
        setError(result.message || "Failed to load announcements");
        return;
      }

      setData(result.data);
    } catch {
      setError("Unexpected error occurred");
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
        <div className="max-w-5xl mx-auto p-6">
        <h1 className="text-2xl font-semibold text-gray-800 mb-6">
            HRMS Announcements
        </h1>

        {error && (
            <div className="mb-4 text-red-600 font-medium">
            {error}
            </div>
        )}

        {loading ? (
            <p className="text-gray-600">Loading...</p>
        ) : data.length === 0 ? (
            <p className="text-gray-500 italic">
            No announcements available.
            </p>
        ) : (
            <div className="overflow-x-auto border border-gray-300 rounded-md">
            <table className="w-full border-collapse text-sm">
                <thead className="bg-gray-100">
                <tr>
                    <th className="border border-gray-300 px-4 py-2 text-left font-medium text-gray-700">
                    Sr No
                    </th>
                    <th className="border border-gray-300 px-4 py-2 text-left font-medium text-gray-700">
                    Policy Name
                    </th>
                    <th className="border border-gray-300 px-4 py-2 text-left font-medium text-gray-700">
                    Document
                    </th>
                </tr>
                </thead>

                <tbody>
                {data.map((item) => (
                    <tr
                    key={item.srNo}
                    className={styles.rowHover}
                    >
                    <td className="border border-gray-300 px-4 py-2">
                        {item.srNo}
                    </td>

                    <td className="border border-gray-300 px-4 py-2">
                        {item.policyName}
                    </td>

                    <td className="border border-gray-300 px-4 py-2">
                        <a
                        href={item.policyLink}
                        target="_blank"
                        className={`text-blue-600 hover:text-blue-800 ${styles.docLink}`}
                        >
                        View / Download
                        </a>
                    </td>
                    </tr>
                ))}
                </tbody>
            </table>
            </div>
        )}
        </div>
    </DashboardLayout>
  );
}
