import React, { PropsWithChildren } from "react";
import styles from "./style.module.css";

type MainLayoutProps = PropsWithChildren<{
  heading?: string;
  className?: string; 
}>;

export function MainLayout({ heading, children, className }: MainLayoutProps) {
  return (
    <div className={styles.Main_div} >
      <div className={styles.form_div}>
  <div className={`${styles.cardStyle} ${className || ""}`}>
          <div className={styles.Heading}>
            {heading && <h1>{heading}</h1>}
            <img src="/logo.png" alt="logo" />
          </div>
          {children}
        </div>
      </div>
    </div>
  );
}
