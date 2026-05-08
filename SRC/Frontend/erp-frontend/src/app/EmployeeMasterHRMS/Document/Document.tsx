import React, { useState, useEffect } from 'react';
import {
    Box,
    Typography,
    Table,
    TableBody,
    TableCell,
    TableContainer,
    TableHead,
    TableRow,
    Paper,
    Button,
    CircularProgress,
    TextField,
    Alert
} from '@mui/material';
import { CloudUpload as CloudUploadIcon } from '@mui/icons-material';
import { RotateCcw } from 'lucide-react';
import axios from 'axios';
import Swal from 'sweetalert2';

interface DocumentProps {
    emplId: string;
    divCode: string;
}

interface DocumentRow {
    DOC_ID: string;
    DOC_NAME: string;
    MANDATORY: string;
    DOC_FILE_PATH: string | null;
    DOC_FILE: string | null;
    localFile?: File; // For newly selected files
}

const API_URL = "http://localhost:5258/api/HRMS";

const Document: React.FC<DocumentProps> = ({ emplId, divCode }) => {
    const [documents, setDocuments] = useState<DocumentRow[]>([]);
    const [loading, setLoading] = useState(false);
    const [submitLoading, setSubmitLoading] = useState(false);

    useEffect(() => {
        if (emplId && divCode) {
            fetchDocuments();
        }
    }, [emplId, divCode]);

    const fetchDocuments = async () => {
        setLoading(true);
        try {
            // 1. Define the 4 specific documents requested by the user
            const requiredDocs = [
                { DOC_ID: "1001", DOC_NAME: "PAN CARD", MANDATORY: "Y" },
                { DOC_ID: "1002", DOC_NAME: "AADHAR CARD", MANDATORY: "Y" },
                { DOC_ID: "1003", DOC_NAME: "CANCEL CHEQUE", MANDATORY: "Y" },
                { DOC_ID: "1004", DOC_NAME: "RELIEVING LETTER", MANDATORY: "Y" },
            ];

            // 2. Fetch Employee's Uploaded List to see if any of these already exist
            const uploadedRes = await axios.get(`${API_URL}/employee-documents?emplId=${emplId}&divCode=${divCode}`);
            const uploadedDocs = Array.isArray(uploadedRes.data) ? uploadedRes.data : [];
            console.log("Uploaded Docs from Backend:", uploadedDocs);

            const merged = requiredDocs.map(m => {
                const getVal = (obj: any, target: string) => {
                    const key = Object.keys(obj).find(k => k.toLowerCase().replace(/_/g, '') === target.toLowerCase().replace(/_/g, ''));
                    return key ? obj[key] : null;
                };

                const uploaded = uploadedDocs.find((u: any) => {
                    const uId = getVal(u, 'docid');
                    return String(uId || '').trim() === String(m.DOC_ID).trim();
                });

                return {
                    DOC_ID: m.DOC_ID,
                    DOC_NAME: m.DOC_NAME,
                    MANDATORY: m.MANDATORY,
                    DOC_FILE_PATH: uploaded ? getVal(uploaded, 'docfilepath') : null,
                    DOC_FILE: uploaded ? getVal(uploaded, 'docfile') : null
                };
            });

            setDocuments(merged);
            console.log("Merged Documents for UI:", merged);
        } catch (error) {
            console.error("Error fetching documents:", error);
            Swal.fire('Error', 'Failed to load documents', 'error');
        } finally {
            setLoading(false);
        }
    };

    const handleFileSelect = (docId: string, file: File) => {
        setDocuments(prev => prev.map(doc =>
            doc.DOC_ID === docId ? { ...doc, localFile: file } : doc
        ));
    };

    const handleBulkSubmit = async () => {
        const toUpload = documents.filter(doc => doc.localFile);

        if (toUpload.length === 0) {
            Swal.fire('Warning', 'No new files selected for upload.', 'warning');
            return;
        }

        setSubmitLoading(true);
        let successCount = 0;
        let failCount = 0;

        for (const doc of toUpload) {
            const formData = new FormData();
            formData.append('EmplId', emplId);
            formData.append('DivCode', divCode);
            formData.append('DocId', doc.DOC_ID);
            formData.append('File', doc.localFile!);

            try {
                await axios.post(`${API_URL}/upload-document`, formData, {
                    headers: { 'Content-Type': 'multipart/form-data' }
                });
                successCount++;
            } catch (err) {
                console.error(`Failed to upload ${doc.DOC_NAME}`, err);
                failCount++;
            }
        }

        setSubmitLoading(false);
        if (failCount === 0) {
            Swal.fire({
                icon: 'success',
                title: 'Saved!',
                text: `${successCount} documents uploaded successfully.`,
                timer: 2000,
                showConfirmButton: false
            });
        } else {
            Swal.fire('Warning', `${successCount} uploaded, ${failCount} failed.`, 'warning');
        }

        fetchDocuments();
    };

    const handleClear = () => {
        setDocuments(prev => prev.map(doc => ({ ...doc, localFile: undefined })));
    };

    const getPreviewUrl = (path: string) => {
        return `${API_URL}/document/download?path=${encodeURIComponent(path)}`;
    };

    if (loading) {
        return (
            <Box sx={{ display: 'flex', justifyContent: 'center', p: 5 }}>
                <CircularProgress />
            </Box>
        );
    }

    return (
        <Box sx={{ p: 0 }}>
            {/* Header matching screenshot */}
            <Box sx={{ bgcolor: '#778899', color: 'white', p: 1, px: 2, mb: 0 }}>
                <Typography variant="subtitle1">Employee's Document</Typography>
            </Box>

            <TableContainer component={Paper} elevation={0} sx={{ borderRadius: 0 }}>
                <Table size="small">
                    <TableHead>
                        <TableRow sx={{ bgcolor: '#455a64' }}>
                            <TableCell sx={{ color: 'white', fontWeight: 'bold', width: 60 }}>Sr No</TableCell>
                            <TableCell sx={{ color: 'white', fontWeight: 'bold', width: 80 }}>Doc Id</TableCell>
                            <TableCell sx={{ color: 'white', fontWeight: 'bold' }}>Doc Description</TableCell>
                            <TableCell sx={{ color: 'white', fontWeight: 'bold' }}>Document Path</TableCell>
                            <TableCell sx={{ color: 'white', fontWeight: 'bold', textAlign: 'center' }}>Document</TableCell>
                        </TableRow>
                    </TableHead>
                    <TableBody>
                        {documents.map((doc, index) => (
                            <TableRow key={doc.DOC_ID} hover>
                                <TableCell>{index + 1}</TableCell>
                                <TableCell>{doc.DOC_ID}</TableCell>
                                <TableCell>
                                    {doc.DOC_NAME}
                                    {doc.MANDATORY === 'Y' && <span style={{ color: 'red' }}> *</span>}
                                </TableCell>
                                <TableCell>
                                    <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                                        <Button
                                            variant="contained"
                                            component="label"
                                            size="small"
                                            sx={{
                                                bgcolor: '#6c757d',
                                                fontSize: '11px',
                                                '&:hover': { bgcolor: '#5a6268' }
                                            }}
                                        >
                                            Browse
                                            <input
                                                type="file"
                                                hidden
                                                onChange={(e) => {
                                                    if (e.target.files?.[0]) {
                                                        handleFileSelect(doc.DOC_ID, e.target.files[0]);
                                                    }
                                                }}
                                            />
                                        </Button>
                                        <TextField
                                            variant="outlined"
                                            size="small"
                                            value={doc.localFile?.name || doc.DOC_FILE || ''}
                                            disabled
                                            sx={{
                                                width: '250px',
                                                '& .MuiInputBase-input': {
                                                    height: '14px',
                                                    fontSize: '12px',
                                                    padding: '8px',
                                                    bgcolor: '#f1f3f5'
                                                }
                                            }}
                                        />
                                    </Box>
                                </TableCell>
                                <TableCell align="center">
                                    {doc.DOC_FILE_PATH ? (
                                        <Box sx={{
                                            width: '100%',
                                            height: 120,
                                            display: 'flex',
                                            alignItems: 'center',
                                            justifyContent: 'center',
                                            overflow: 'hidden',
                                            cursor: 'pointer'
                                        }}
                                            onClick={() => window.open(getPreviewUrl(doc.DOC_FILE_PATH!), '_blank')}
                                        >
                                            <img
                                                src={getPreviewUrl(doc.DOC_FILE_PATH)}
                                                alt={doc.DOC_NAME}
                                                style={{ maxWidth: '100%', maxHeight: '100%', objectFit: 'contain' }}
                                                onError={(e) => {
                                                    // Handle non-image previews (e.g. PDF icon)
                                                    (e.target as any).src = 'https://cdn-icons-png.flaticon.com/512/337/337946.png';
                                                }}
                                            />
                                        </Box>
                                    ) : (
                                        <Box sx={{
                                            height: 120,
                                            display: 'flex',
                                            alignItems: 'center',
                                            justifyContent: 'center'
                                        }}>
                                            <Typography variant="h4" sx={{
                                                fontWeight: 900,
                                                color: '#343a40',
                                                letterSpacing: 2
                                            }}>
                                                NO DOCUMENTS FOUND
                                            </Typography>
                                        </Box>
                                    )}
                                </TableCell>
                            </TableRow>
                        ))}
                    </TableBody>
                </Table>
            </TableContainer>

            {/* Bottom buttons matching screenshot */}
            <Box sx={{
                mt: 0,
                p: 2,
                display: 'flex',
                flexDirection: 'column',
                alignItems: 'center',
                gap: 2,
                bgcolor: '#f8f9fa',
                borderTop: '1px solid #dee2e6'
            }}>
                {/* <Button
                    variant="contained"
                    size="small"
                    sx={{
                        bgcolor: '#ffc107',
                        color: 'black',
                        fontWeight: 'bold',
                        '&:hover': { bgcolor: '#e0a800' }
                    }}
                    onClick={fetchDocuments}
                >
                    Update Document Info
                </Button> */}

                <div className="action-bar" style={{ gap: '10px' }}>
                    <button
                        className="update-btn"
                        onClick={handleBulkSubmit}
                        disabled={submitLoading}
                    >
                        {submitLoading ? <CircularProgress size={16} color="inherit" /> : <CloudUploadIcon style={{ fontSize: '16px' }} />} Save Documents
                    </button>
                    <button
                        className="clear-btn"
                        onClick={handleClear}
                    >
                        <RotateCcw size={16} /> Clear
                    </button>
                </div>
            </Box>
        </Box>
    );
};

export default Document;
