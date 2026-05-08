"use client";
import { Formik } from "formik";
import styles from "./style.module.css";
import { useLogin } from "@/hooks/useAuth";
import CustomInput from "@/components/Uiparts/CustomInput";
import { MainLayout } from "@/components/Layout/MainLayout";
import CustomButton from "@/components/Uiparts/CustomButton/Button";
import { Grid, Alert } from "@mui/material";
const LoginForm = () => {
  const { mutate: login, isPending, isError, error } = useLogin();
  return (
    <div className={styles.banner}>
      <Formik
        initialValues={{ username: "", password: "" }}
        onSubmit={(values) => login(values)}
      >
        {({ submitForm }) => (
          <MainLayout className={styles.LoginLayout}>

            <div className={styles.cardStyle}>
              <div role="form" aria-label="LoginForm">
                <Grid container columnSpacing={{ xs: 1, sm: 2, md: 0 }}>
                  <Grid size={{ xs: 12, sm: 12, md: 12 }}>
                    <div className={styles.center}>
                      {isError && <Alert severity="error">Login failed</Alert>}
                      <CustomInput name="username" placeholder="User ID" />
                      <CustomInput name="password" placeholder="Password" type="password" />
                      <div className={styles.btn}>
                        <CustomButton
                          className={styles.container_btn_file}
                          type="button"
                          variant="primary"
                          size="large"
                          disabled={isPending}
                          onClick={submitForm}
                        >
                          Log in
                        </CustomButton>
                      </div>
                    </div>
                  </Grid>

                  <Grid size={{ xs: 0, sm: 0, md: 12 }}>
                    <div className={styles.footer_content}>
                      <div className={styles.footer_content2}>


                        <ul>
                          <div>
                            <li> ERP Support : it.support@vinsumaxpress.com</li>
                            <li> Mobile No : 08588890462</li>
                          </div>
                          <div>

                            <li> ERP Support : it.support@vinsumaxpress.com</li>
                            <li> Mobile No : 08588890462</li>
                          </div>

                        </ul>

                      </div>
                      <div className={styles.companyName}>
                        <span>Vinsum Axpress India Pvt. Ltd. ©2020</span>
                      </div>
                    </div>
                  </Grid>
                </Grid>
              </div>
            </div>
          </MainLayout>

        )}
      </Formik>
    </div>
  );
};

export default LoginForm;
