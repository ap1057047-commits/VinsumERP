"use server";
import type { BranchItem } from "@/components/Types/types";

const userType = "CRPRT";

export async function fetchBranches(userBranch: string): Promise<BranchItem[]> {
  const r = await fetch(
    `${
      process.env.NEXT_PUBLIC_BASE_URL
    }BookingReport/branches?userType=${encodeURIComponent(
      userType
    )}&userBranch=${encodeURIComponent(userBranch || "")}`
  );

  if (!r.ok) throw new Error("Failed to fetch branches");
  const rawBranches: BranchItem[] = await r.json();
  return (Array.isArray(rawBranches) ? rawBranches : []).map((b) => ({
    Branch_Code: String(b?.BranchCode ?? "").trim(),
    Branch: String(b?.BranchName ?? "").trim(),
  }));
}
