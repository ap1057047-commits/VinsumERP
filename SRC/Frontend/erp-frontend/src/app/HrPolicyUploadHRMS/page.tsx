"use client";
import React, { useState, useRef } from "react";
import { CloudUpload, Info, Download, CheckCircle2 } from "lucide-react";
import { Paper } from "@mui/material";
import "./style.css";
import Swal from "sweetalert2";
import axios from "axios";
import DashboardLayout from "@/components/DashboardLayout";

const API_URL = "http://localhost:5258/api/HRMS/HrPolicy/upload";

export default function HrPolicyUploadPage() {
    const [file, setFile] = useState<File | null>(null);
    const [isDragging, setIsDragging] = useState(false);
    const [uploading, setUploading] = useState(false);
    const fileInputRef = useRef<HTMLInputElement>(null);

    const handleDragOver = (e: React.DragEvent) => {
        e.preventDefault();
        setIsDragging(true);
    };

    const handleDragLeave = () => {
        setIsDragging(false);
    };

    const handleDrop = (e: React.DragEvent) => {
        e.preventDefault();
        setIsDragging(false);
        if (e.dataTransfer.files && e.dataTransfer.files.length > 0) {
            const droppedFile = e.dataTransfer.files[0];
            if (droppedFile.type === "application/pdf") {
                setFile(droppedFile);
            } else {
                Swal.fire("Format Error", "Only PDF files are allowed!", "error");
            }
            e.dataTransfer.clearData();
        }
    };

    const handleFileClick = () => {
        fileInputRef.current?.click();
    };

    const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.files && e.target.files.length > 0) {
            const selectedFile = e.target.files[0];
            if (selectedFile.type === "application/pdf") {
                setFile(selectedFile);
            } else {
                Swal.fire("Format Error", "Only PDF files are allowed!", "error");
                e.target.value = "";
            }
        }
    };

    const handleSubmit = async () => {
        if (!file) {
            Swal.fire("Warning", "Please select a file first!", "warning");
            return;
        }

        setUploading(true);
        const formData = new FormData();
        formData.append("File", file);

        try {
            const response = await axios.post(API_URL, formData, {
                headers: {
                    "Content-Type": "multipart/form-data",
                },
            });

            if (response.data && response.data.success) {
                Swal.fire({
                    title: "Success",
                    text: response.data.message || "File uploaded successfully!",
                    icon: "success",
                    confirmButtonColor: "#dc3545"
                });
                setFile(null);
                if (fileInputRef.current) {
                    fileInputRef.current.value = "";
                }
            } else {
                Swal.fire("Error", response.data.message || "Upload failed", "error");
            }
        } catch (error: any) {
            console.error("Upload Error:", error);
            const serverMsg = error.response?.data?.message || error.message;
            Swal.fire("Error", `Failed to upload: ${serverMsg}`, "error");
        } finally {
            setUploading(false);
        }
    };

    return (
        <DashboardLayout>
            <div className="erp-container">
                <header className="top-header">
                    <div className="header-left">
                        <div className="header-title">HR Policy Upload HRMS</div>
                        <div style={{ fontSize: '11px', opacity: 0.8 }}>Official Documentation Portal</div>
                    </div>
                    <button className="manual-btn"><Download size={13} /> User Manual</button>
                </header>

                <Paper className="form-card">
                    <div className="primary-header">
                        HR Policy Document Upload
                        <Info size={16} />
                    </div>

                    <div className="flex flex-col items-center justify-center p-6 min-h-[400px]">
                        <h1 className="text-xl font-serif text-gray-800 mb-6 text-center" style={{ maxWidth: '850px', lineHeight: 1.4 }}>
                            Human Resources Policy: Empowering People, Shaping Success – <span style={{ color: '#dc3545', fontWeight: 700 }}>Upload Official PDF Here</span>
                        </h1>

                        <div
                            className={`upload-drop-area ${isDragging ? 'dragging' : ''}`}
                            onDragOver={handleDragOver}
                            onDragLeave={handleDragLeave}
                            onDrop={handleDrop}
                            onClick={handleFileClick}
                        >
                            <input
                                type="file"
                                ref={fileInputRef}
                                className="hidden"
                                onChange={handleFileChange}
                                accept=".pdf"
                            />

                            {file ? (
                                <div className="text-center">
                                    <div className="flex justify-center mb-4">
                                        <CheckCircle2 size={64} className="text-green-500" />
                                    </div>
                                    <p className="text-lg text-gray-800 font-bold mb-2">{file.name}</p>
                                    <p className="text-sm text-gray-500">{(file.size / 1024).toFixed(2)} KB</p>
                                    <p className="text-xs text-blue-500 mt-4 font-semibold italic">Click to change file</p>
                                </div>
                            ) : (
                                <div className="text-center">
                                    <CloudUpload size={64} className="upload-icon mx-auto mb-4" />
                                    <p className="text-2xl text-gray-400 font-light mb-2">
                                        Drag and drop PDF here
                                    </p>
                                    <p className="text-sm text-gray-400">or click to browse from your computer</p>
                                </div>
                            )}
                        </div>

                        <div className="mt-8">
                            <button
                                onClick={handleSubmit}
                                disabled={uploading || !file}
                                className="submit-btn"
                            >
                                {uploading ? "Uploading..." : "Submit Policy Document"}
                            </button>
                        </div>

                        <div className="mt-6 flex items-center gap-2 text-gray-400">
                            <Info size={14} />
                            <span style={{ fontSize: '11px' }}>Accepted Format: PDF only. Maximum file size: 10MB.</span>
                        </div>
                    </div>
                </Paper>
            </div>
        </DashboardLayout>
    );
}
