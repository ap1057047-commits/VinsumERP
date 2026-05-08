"use server";
import type { BranchItem } from "@/components/Types/types";

const userType = "CRPRT";

export async function fetchBranches(userBranch: string): Promise<BranchItem[]> {
  const r = await fetch(
    `${
      process.env.NEXT_PUBLIC_BASE_URL
    }DeliveryReport/branches?userType=${encodeURIComponent(
      userType
    )}&userBranch=${encodeURIComponent(userBranch || "")}`
  );
  

  if (!r.ok) throw new Error("Failed to fetch branches");
  const rawBranches: BranchItem[] = await r.json();
  return (Array.isArray(rawBranches) ? rawBranches : []).map((b) => ({
    Branch_Code: String(b?.Branch_Code ?? "").trim(),
    Branch: String(b?.Branch ?? "").trim(),
  }));
}
