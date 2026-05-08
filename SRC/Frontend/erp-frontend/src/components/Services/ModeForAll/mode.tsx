// services/modes.ts
export type ModeItem = { Code: string; Product_Name: string }

import { API_BASE_URL } from '@/config/api';
const BASE_URL = API_BASE_URL

async function safeJson<T>(res: Response): Promise<T> {
  const text = await res.text()
  try { return JSON.parse(text) as T } catch { return [] as unknown as T }
}

export async function fetchModes(): Promise<ModeItem[]> {
  const res = await fetch(`${BASE_URL}StockReport/modes`, { cache: 'no-store' })
  if (!res.ok) throw new Error('Failed to fetch modes')
  const raw = await safeJson<unknown[]>(res)
  return (Array.isArray(raw) ? raw : []).map(m => ({
    Code: String(m?.Code ?? '').trim(),
    Product_Name: String(m?.Product_Name ?? '').trim(),
  }))
}
