"use server";
import type { BranchItem } from "@/components/Types/types";
export type BranchItem = { Branch_Code: string; Branch: string };

import { API_BASE_URL } from '@/config/api';
const BASE_URL = API_BASE_URL;

export async function fetchBranchesforstock(): Promise<BranchItem[]> {
  const r = await fetch(`${BASE_URL}StockReport/branches`, {
    cache: "no-store",
  });
  if (!r.ok) throw new Error("Failed to fetch branches");

  const raw: unknown[] = await r.json();

  return (Array.isArray(raw) ? raw : []).map((b) => ({
    Branch_Code: String(b?.Value ?? "").trim(),
    Branch: String(b?.Label ?? "").trim(),
  }));
}
