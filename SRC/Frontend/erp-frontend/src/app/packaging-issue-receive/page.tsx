"use client";
import React, { useState, useEffect } from "react";
import { SelectInput } from "@/components/common/SelectInput";
import { ActionButton } from "@/components/common/ActionButton";
import GenericTable from "@/components/common/GenericTable";
import { packagingIssueReceiveAPI } from "@/lib/api";
import {
  PackagingIssueReceiveRow,
  packagingIssueReceiveColumns,
  ProductDetailRow,
  productDetailColumns,
} from "@/columns/packagingIssueReceiveColumns";
import {
  BUTTON_COLOR,
  BUTTON_HOVER_COLOR,
  CARD_STYLE,
} from "@/constants/style.constant";
import { useSelector } from "react-redux";
import PageHeader from "@/components/common/PageHeader";
import DashboardLayout from "@/components/DashboardLayout";
import Loader from "@/components/common/Loader";
import { NoData } from "@/components/common/NoData";
import { enqueueSnackbar } from "notistack";

export default function PackagingIssueReceivePage() {
  const username = useSelector((state: any) => state.auth.user.id);

  const [customers, setCustomers] = useState<
    Array<{ val: string; text: string }>
  >([]);
  const [selectedCustomer, setSelectedCustomer] = useState("");
  const [invoices, setInvoices] = useState<PackagingIssueReceiveRow[]>([]);

  // Modal state
  const [showModal, setShowModal] = useState(false);
  const [selectedInvoice, setSelectedInvoice] =
    useState<PackagingIssueReceiveRow | null>(null);
  const [productDetails, setProductDetails] = useState<ProductDetailRow[]>([]);
  const [loadingModal, setLoadingModal] = useState(false);
  const [loading, setLoading] = useState(false);
  const [showTable, setShowTable] = useState(false);

  useEffect(() => {
    fetchCustomers();
  }, []);

  const fetchCustomers = async () => {
    try {
      const response = await packagingIssueReceiveAPI.getCustomers();
      setCustomers(response.data);
    } catch (error: any) {
      enqueueSnackbar(
        error.response?.data?.error || "Failed to load customers",
        { variant: "error" },
      );
    }
  };

  const fetchInvoices = async (customerId: string) => {
    try {
      setShowTable(true);
      setLoading(true);
      const response = await packagingIssueReceiveAPI.getInvoices(customerId);
      setInvoices(response.data);
    } catch (error: any) {
      setInvoices([]);
    } finally {
      setLoading(false);
    }
  };

  const handleCustomerChange = (value: string) => {
    setSelectedCustomer(value);
    if (value) {
      fetchInvoices(value);
    } else {
      setInvoices([]);
    }
  };

  const handleReceiveClick = async (row: PackagingIssueReceiveRow) => {
    setSelectedInvoice(row);
    setShowModal(true);
    setLoadingModal(true);
    try {
      const response = await packagingIssueReceiveAPI.getProductDetails(
        row.DWBNO,
      );
      setProductDetails(response.data);
    } catch (error: any) {
      enqueueSnackbar(
        error.response?.data?.error ||
          error.message ||
          "Failed to load product details",
        { variant: "error" },
      );
    } finally {
      setLoadingModal(false);
    }
  };

  const handleSubmit = async () => {
    if (!selectedInvoice) return;

    try {
      const response = await packagingIssueReceiveAPI.submit({
        dwbno: selectedInvoice.DWBNO,
        receivedBy: username || "SYSTEM",
      });
      enqueueSnackbar(response.data.message || "Received Successfully !!", {
        variant: "success",
      });
      setShowModal(false);
      // Refresh invoices
      if (selectedCustomer) {
        fetchInvoices(selectedCustomer);
      }
    } catch (error: any) {
      enqueueSnackbar(error.response?.data?.error || "Failed to submit", {
        variant: "error",
      });
    }
  };

  const columnsWithActions: typeof packagingIssueReceiveColumns = [
    ...packagingIssueReceiveColumns,
    {
      key: "actions" as any,
      header: "Receive",
      align: "center",
      render: (_value, _row) => (
        <ActionButton
          label="Receive"
          color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
          onClick={() => handleReceiveClick(_row)}
        />
      ),
    },
  ];

  return (
    <DashboardLayout>
      <div className="p-2">
        <PageHeader title="Stock Receive Against Issue" />

        <div className={`${CARD_STYLE} grid-cols-12`}>
          <div className="col-span-6">
            <SelectInput
              label="Customer"
              value={selectedCustomer}
              onChange={handleCustomerChange}
              options={[
                { value: "", label: "--Select--" },
                ...customers.map((c) => ({ value: c.val, label: c.text })),
              ]}
              required
              disabled={loading}
            />
          </div>
          <div className="col-span-6 flex items-end">
            <ActionButton
              label="Reload"
              color={`${BUTTON_COLOR.RELOAD} ${BUTTON_HOVER_COLOR.RELOAD}`}
              onClick={() => window.location.reload()}
              disabled={loading}
            />
          </div>
        </div>

        {showTable && (
          <>
            {loading ? (
              <Loader />
            ) : invoices.length === 0 ? (
              <NoData message="No invoices found" />
            ) : (
              <GenericTable
                columns={columnsWithActions}
                data={invoices}
                enablePagination
                defaultPageSize={20}
                showSerialNumber={true}
              />
            )}
          </>
        )}

        {/* Modal */}
        {showModal && (
          <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
            <div className="bg-white rounded-lg shadow-xl w-full max-w-4xl max-h-[90vh] overflow-hidden">
              <div className="bg-[#dc3545] text-white px-6 py-4">
                <h3 className="text-xl font-semibold">Receive Detail</h3>
              </div>

              <div className="p-6 overflow-y-auto max-h-[calc(90vh-180px)]">
                {selectedInvoice && (
                  <>
                    <div className="grid grid-cols-3 gap-4 mb-6 text-sm">
                      <div>
                        <span className="font-semibold">Invoice No: </span>
                        {selectedInvoice.DWBNO}
                      </div>
                      <div className="text-center">
                        <span className="font-semibold">Invoice date: </span>
                        {selectedInvoice.DWB_DATE}
                      </div>
                      <div className="text-right">
                        <span className="font-semibold">Quantity: </span>
                        {selectedInvoice.QTY}
                      </div>
                    </div>

                    <div className="grid grid-cols-2 gap-4 mb-6 text-sm">
                      <div>
                        <span className="font-semibold">Location: </span>
                        {selectedInvoice.BRANCH_NAME}
                      </div>
                      <div>
                        <span className="font-semibold">Customer: </span>
                        {selectedInvoice.CNEE_DETAIL}
                      </div>
                    </div>

                    {loadingModal ? (
                      <Loader />
                    ) : (
                      <GenericTable
                        columns={productDetailColumns}
                        data={productDetails}
                        showSerialNumber={false}
                      />
                    )}
                  </>
                )}
              </div>

              <div className="border-t px-6 py-4 flex justify-end gap-2">
                <ActionButton
                  label="Submit"
                  color={`${BUTTON_COLOR.SAVE} ${BUTTON_HOVER_COLOR.SAVE}`}
                  onClick={handleSubmit}
                />
                <ActionButton
                  label="Close"
                  color="bg-gray-500 hover:bg-gray-600"
                  onClick={() => setShowModal(false)}
                />
              </div>
            </div>
          </div>
        )}
      </div>
    </DashboardLayout>
  );
}
