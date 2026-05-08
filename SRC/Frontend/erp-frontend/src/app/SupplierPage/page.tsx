"use client";

import * as React from "react";
import Box from "@mui/material/Box";
import Tabs from "@mui/material/Tabs";
import Tab from "@mui/material/Tab";
import Typography from "@mui/material/Typography";
import { MainLayout } from "@/components/Layout/MainLayout";
import GeneralForm from "@/components/SupplirMasterEntery/GeneralInfo";
import ServicesForm from "@/components/SupplirMasterEntery/Services";
import CommunicationForm from "@/components/SupplirMasterEntery/Communications";
import BankForm from "@/components/SupplirMasterEntery/BankDetails";
import DocumentsForm from "@/components/SupplirMasterEntery/documents";
import RateForm from "@/components/SupplirMasterEntery/Rate";

interface TabPanelProps {
  children?: React.ReactNode;
  index: number;
  value: number;
}

function CustomTabPanel(props: TabPanelProps) {
  const { children, value, index, ...other } = props;

  return (
    <div
      role="tabpanel"
      hidden={value !== index}
      id={`simple-tabpanel-${index}`}
      aria-labelledby={`simple-tab-${index}`}
      {...other}
    >
      {value === index && (
        <Box sx={{ p: 2 }}>
          <Typography component="div">{children}</Typography>
        </Box>
      )}
    </div>
  );
}

function a11yProps(index: number) {
  return {
    id: `simple-tab-${index}`,
    "aria-controls": `simple-tabpanel-${index}`,
  };
}

export default function SupplierTabs() {
  const [value, setValue] = React.useState(0);

  const handleChange = (event: React.SyntheticEvent, newValue: number) => {
    setValue(newValue);
  };

  return (
    <MainLayout heading="Supplier Master Entry">
      <Box sx={{ borderBottom: 1, borderColor: "divider",marginBottom:"32px" }}>
        <Tabs  value={value} onChange={handleChange} aria-label="supplier tabs">
          <Tab label="General Info" {...a11yProps(0)} />
          <Tab label="Services" {...a11yProps(1)} />
          <Tab label="Communication" {...a11yProps(2)} />
          <Tab label="Bank Details" {...a11yProps(3)} />
          <Tab label="Documents" {...a11yProps(4)} />
          <Tab label="Rate" {...a11yProps(5)} />
        </Tabs>
      </Box>

      <CustomTabPanel value={value} index={0}>
        <GeneralForm />
      </CustomTabPanel>

      <CustomTabPanel value={value} index={1}>
      <ServicesForm/>
      </CustomTabPanel>

      <CustomTabPanel value={value} index={2}>
    <CommunicationForm/>
      </CustomTabPanel>

      <CustomTabPanel value={value} index={3}>
   <BankForm/>
      </CustomTabPanel>

      <CustomTabPanel value={value} index={4}>
        <DocumentsForm/>
      </CustomTabPanel>

      <CustomTabPanel value={value} index={5}>
      <RateForm/>
      </CustomTabPanel>
    </MainLayout>
  );
}
