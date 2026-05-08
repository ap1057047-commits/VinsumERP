"use server"

export async function fetchZones(): Promise<string[]> {
  const r = await fetch(`${process.env.NEXT_PUBLIC_BASE_URL}DeliveryReport/zones`);
  if (!r.ok) throw new Error("Failed to fetch zones");
  return r.json();
}
