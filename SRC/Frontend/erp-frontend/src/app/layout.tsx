import type { Metadata } from "next";
import { Inter } from "next/font/google";
import "./globals.css";
import { Toaster } from 'react-hot-toast'

import { QueryProvider } from "@/components/QueryProvider";
import { SnackbarProvider } from "@/components/SnackbarProvider";

const inter = Inter({ subsets: ["latin"] });

export const metadata: Metadata = {
  title: "ERP Application",
  description: "Enterprise Resource Planning System",
};

export default function RootLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <html lang="en">
      <body className={inter.className}>
        <QueryProvider>
          <SnackbarProvider>{children}</SnackbarProvider>
          <Toaster position="top-right" />
        </QueryProvider>
      </body>
    </html>
  );
}
