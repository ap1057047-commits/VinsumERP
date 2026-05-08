"use client";

import { useLayoutEffect } from "react";
import { useRouter } from "next/navigation";
import { useAppSelector } from "@/store/hooks";

export default function HomePage() {
  const router = useRouter();
  const { isAuthenticated } = useAppSelector((state) => state.auth);

  useLayoutEffect(() => {
    if (isAuthenticated !== undefined) {
      if (isAuthenticated) {
        router.push("/dashboard");
      } else {
        router.push("/signin");
      }
    }
  }, [isAuthenticated, router]);

  // Return nothing while redirecting to prevent page flicker
  return <div style={{ display: "none" }} />;
}
