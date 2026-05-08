"use client";
import { Button, ButtonProps } from "@mui/material";
import React from "react";
import styles from "./style.module.css";


type CustomButtonProps = Omit<ButtonProps, "variant" | "size" | "startIcon"> & {
  variant?: "primary" | "secondary";
  isLoading?: boolean;
  loadingText?: string;
  size?: "small" | "medium" | "large";
  icon?: React.ReactNode;
};

export default function CustomButton({
  variant = "primary",
  isLoading,
  loadingText = "Loading…",
  className = "",
  children,
  icon,
  size = "medium",
  ...rest
}: CustomButtonProps) {
  return (
    <Button
      className={`${styles.container_btn_file} ${className}`}
      disabled={isLoading || rest.disabled}
      {...rest}
      variant={variant === "primary" ? "contained" : "outlined"}
      size={size}
      startIcon={icon}
    >
      {isLoading ? loadingText : children}
    </Button>
  );
}
