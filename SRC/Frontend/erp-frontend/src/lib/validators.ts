export const sanitizeNumeric = (v: string) => v.replace(/[^0-9]/g, "");

export const sanitizeAlphaNumeric = (v: string) => v.replace(/[^a-zA-Z0-9]/g, "");

export const sanitizeVehicleNo = (v: string) => {
  // allow only letters and numbers, uppercase (no spaces or symbols)
  return v.toUpperCase().replace(/[^A-Z0-9]/g, "");
};

export const isDateTimeLike = (v: string) => {
  // rough check for format dd/MMM/yyyy HH:mm length 17
  return typeof v === "string" && v.length === 17;
};

export const maxLength = (v: string, n: number) => v.slice(0, n);
