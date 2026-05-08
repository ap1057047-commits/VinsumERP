"use client";
import React from "react";
import { Formik, Form, FieldArray } from "formik";
import * as Yup from "yup";
import {
  Table,
  TableHead,
  TableRow,
  TableCell,
  TableBody,
  IconButton,
  Grid,
  TableContainer,
  Paper,
} from "@mui/material";
import AddIcon from '@mui/icons-material/Add';
import RemoveIcon from '@mui/icons-material/Remove';
import styles from "./style.module.css";
import CustomInput from "@/components/Uiparts/CustomInput";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import Loader from "@/components/Uiparts/Loader";
import DisabledByDefaultIcon from '@mui/icons-material/DisabledByDefault';
const contactSchema = Yup.object().shape({
  contactPerson: Yup.string().required("Contact Person is required"),
  department: Yup.string().required("Department is required"),
  designation: Yup.string().required("Designation is required"),
  mobile: Yup.string()
    .matches(/^[6-9]\d{9}$/, "Must be a valid 10-digit mobile")
    .required("Mobile is required"),
  email: Yup.string().email("Invalid Email").required("Email is required"),
});

const schema = Yup.object({
  contacts: Yup.array().of(contactSchema).min(1, "At least one contact required"),
});

export default function CommunicationForm() {
  const initialValues = {
    contacts: [
      { contactPerson: "", department: "", designation: "", mobile: "", email: "" },
    ],
  };

  const handleSubmit = (values: any, { setSubmitting, resetForm }: any) => {
    console.log("Communication Form:", values);
    setTimeout(() => {
      setSubmitting(false);
      alert("Communication Details Saved ✅");
    }, 1000);
  };

  return (
    <Formik initialValues={initialValues} validationSchema={schema} onSubmit={handleSubmit}>
      {({ values, isSubmitting, resetForm }) => (
        <Form className={styles.form}>
<TableContainer style={{ overflowX: "auto" }}>
          
          <Table className={styles.table} size="medium">
            <TableHead>
              <TableRow>
                <TableCell style={{minWidth:"300px"}}>Contact Person</TableCell>
                <TableCell  style={{minWidth:"300px"}}>Department</TableCell>
                <TableCell  style={{minWidth:"300px"}}>Designation</TableCell>
                <TableCell  style={{minWidth:"300px"}}>Mobile</TableCell>
                <TableCell  style={{minWidth:"300px"}}>Email</TableCell>
                <TableCell  style={{minWidth:"300px"}} align="center">Action</TableCell>
              </TableRow>
            </TableHead>
            <FieldArray name="contacts">
              {({ push, remove }) => (
                <TableBody>
                  {values.contacts.map((_, index) => (
                    <TableRow key={index}>
                      <TableCell>
                        <CustomInput name={`contacts.${index}.contactPerson`} sizes="medium" />
                      </TableCell>
                      <TableCell>
                        <CustomInput name={`contacts.${index}.department`} sizes="medium" />
                      </TableCell>
                      <TableCell>
                        <CustomInput name={`contacts.${index}.designation`} sizes="medium" />
                      </TableCell>
                      <TableCell>
                        <CustomInput name={`contacts.${index}.mobile`} sizes="medium" />
                      </TableCell>
                      <TableCell>
                        <CustomInput name={`contacts.${index}.email`} sizes="medium" />
                      </TableCell>
                      <TableCell align="center">
                        {index === values.contacts.length - 1 && (
                            
                          <IconButton
                            color="primary"
                            onClick={() =>
                              push({
                                contactPerson: "",
                                department: "",
                                designation: "",
                                mobile: "",
                                email: "",
                              })
                            }
                          >
                            <div className={styles.buttondivadd}>

                            <AddIcon />
                            </div>

                          </IconButton>
                        )}
                       
                          <IconButton  disabled={values.contacts.length === 1}  onClick={() => remove(index)}>
                            <div className={styles.buttondiv}>
                              <RemoveIcon/>
                            </div>
                          </IconButton>
                   
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              )}
            </FieldArray>
          </Table>
</TableContainer>
          {/* Buttons row */}
          <Grid container spacing={1} columns={12} style={{ marginTop: "32px" }}>
            <Grid size={{ xs: 12, sm: 6, md: 10 }} />

            <Grid size={{ xs: 12, sm: 6, md: 1 }}>
              <div className={styles.Btndiv}>
                <CustomButton type="submit" sizes="medium" disabled={isSubmitting}>
                  {isSubmitting ? <Loader /> : "Save"}
                </CustomButton>
              </div>
            </Grid>

            <Grid size={{ xs: 12, sm: 6, md: 1 }}>
              <div className={styles.Reset_btn}>
                <CustomButton
                  type="button"
                  variant="contained"
                  sizes="medium"
                  onClick={() => resetForm()}
                >
                  Cancel
                </CustomButton>
              </div>
            </Grid>
          </Grid>
        </Form>
      )}
    </Formik>
  );
}
