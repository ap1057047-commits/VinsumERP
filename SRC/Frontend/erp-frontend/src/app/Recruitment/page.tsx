
"use client";
import React, { useState, useEffect } from 'react';
import axios from 'axios';
import Swal from 'sweetalert2';
import './style.css';
import {
  LayoutDashboard,
  FileText,
  Briefcase,
  Users,
  Search,
  Bell,
  ChevronDown,
  CheckCircle2,
  Clock,
  Plus,
  Filter,
  Eye,
  ArrowRight,
  Send,
  Calendar,
  Layers,
  FileBadge,
  UserPlus,
  MapPin,
  X,
  CalendarDays
} from 'lucide-react';
import DashboardLayout from '@/components/DashboardLayout';

interface HrmsDropdownDto {
  value: string;
  text: string;
}

export default function RecruitmentDashboard() {

const [showList, setShowList] = useState(false);
const [requisitionList, setRequisitionList] = useState([]); //

  const [activeMenu, setActiveMenu] = useState('Dashboard');
  const [departments, setDepartments] = useState<HrmsDropdownDto[]>([]);
  const [session, setSession] = useState({ name: 'Vinsum Admin', id: '1', role: 'HR Manager', profileImage: '' });
 const [postedJob, setPostedJob] = useState<{
  id: string;
  title: string;
  location: string;
  jobType: string;
}>({
  id: 'JD-2024-015',
  title: 'Frontend Developer',
  location: '',
  jobType: ''
});
  const [kpiStats, setKpiStats] = useState({
    openRequisitions: 0,
    totalCandidates: 124,
    interviewsScheduled: 12,
    offersReleased: 3
  });

  // const [jobPosting, setJobPosting] = useState({
  //   publishedOn: '',
  //   expiryDate: '',
  //   jobType: '',
  //     platforms: {
  //     website: true,
  //     naukri: false,
  //     linkedin: false,
  //     indeed: false
  //   },
  //   status: 'DRAFT'
  // });


  const [jobPosting, setJobPosting] = useState({
  publishedOn: '',
  expiryDate: '',
  location: '',
  jobType: '',
  platforms: {
    website: true,
    naukri: false,
    linkedin: false,
    indeed: false
  },
  status: 'DRAFT'
});



  //  const [formData, setFormData] = useState({
  //    department: '',
  //   jobTitle: 'Frontend Developer',
  //   vacancies: '1',
  //   experience: '1- 2 Years',
  //   salaryMin: '4.0',
  //    salaryMax: '7.0',
  //   location: '',
  //    jobType: 'Full-time',
  //    skills: '',
  //   description: 'We are looking for a skilled Frontend Developer to build modern and responsive web applications using React.'
  //  });

const [formData, setFormData] = useState({
  department: '',
  jobTitle: 'Frontend Developer',
  vacancies: '1',
  experienceRequired: '1- 2 Years', 
  salaryRangeMin: '4.0',           
  salaryRangeMax: '7.0',           
  location: '',                    
  jobType: 'Full-time',            
  requiredSkills: '',              
  jobDescription: 'We are looking for a skilled Frontend Developer...' 
});

  const handlePlatformChange = (platform: string) => {
    setJobPosting(prev => ({
      ...prev,
      platforms: {
        ...prev.platforms,
        [platform]: !prev.platforms[platform as keyof typeof prev.platforms]
      }
    }));
  };

  const handlePublish = () => {
    if (!jobPosting.publishedOn || !jobPosting.expiryDate) {
      Swal.fire({
        icon: 'warning',
        title: 'Dates Required',
        text: 'Please select both Published On and Expiry Date',
        toast: true,
        position: 'top-end',
        timer: 3000,
        showConfirmButton: false
      });
      return;
    }

const jobDetailsText = `
HIRING: ${postedJob.title || formData.jobTitle}
Job ID: ${postedJob.id}

Published On: ${jobPosting.publishedOn || 'N/A'}
Expiry Date: ${jobPosting.expiryDate || 'N/A'}

Location: ${postedJob.location || formData.location || 'N/A'}
Type: ${postedJob.jobType || formData.jobType || 'N/A'}

Experience Required: ${formData.experienceRequired || 'N/A'}
Salary Range: ${formData.salaryRangeMin || '0'} - ${formData.salaryRangeMax || '0'} LPA

Job Description: ${formData.jobDescription || 'N/A'}

Apply at: Vinsum Axpress Pvt Ltd
`.trim();


    // 1. Robust Copy to clipboard FIRST
    const copyToClipboard = async (text: string) => {
      try {
        await navigator.clipboard.writeText(text);
        return true;
      } catch (err) {
        const textArea = document.createElement("textarea");
        textArea.value = text;
        document.body.appendChild(textArea);
        textArea.select();
        try {
          const successful = document.execCommand('copy');
          document.body.removeChild(textArea);
          return successful;
        } catch (e) {
          document.body.removeChild(textArea);
          return false;
        }
      }
    };

    copyToClipboard(jobDetailsText).then((success) => {
      setJobPosting(prev => ({ ...prev, status: 'PUBLISHED' }));

      if (success) {
        Swal.fire({
          icon: 'success',
          title: 'Copied Successfully!',
          text: 'Details are in your clipboard. Opening platforms now...',
          toast: true,
          position: 'top-end',
          timer: 3000,
          showConfirmButton: false
        });

        // 2. Open platforms AFTER a small delay to ensure copy completes
        setTimeout(() => {
          if (jobPosting.platforms.linkedin) window.open("https://www.linkedin.com/talent/post-a-job", "_blank");
          if (jobPosting.platforms.naukri) window.open("https://recruit.naukri.com/", "_blank");
          if (jobPosting.platforms.indeed) window.open("https://employers.indeed.com/", "_blank");
        }, 600);

      } else {
        Swal.fire({
          title: "Copy Failed",
          text: "Automatic copy failed. Please copy the text from the summary below.",
          icon: "error",
          confirmButtonText: "Close"
        });
      }
    });
  };

  const handleUnpublish = () => {
    setJobPosting(prev => ({ ...prev, status: 'UNPUBLISHED' }));
    Swal.fire({
      icon: 'info',
      title: 'Job Unpublished',
      text: 'The job posting has been taken down.',
      timer: 2000,
      showConfirmButton: false
    });
  };

const headerStyle = {
  padding: '14px 24px',
  fontSize: '0.75rem',
  textTransform: 'uppercase',
  letterSpacing: '0.05em',
  color: '#64748b',
  fontWeight: '700',
  borderBottom: '2px solid #e2e8f0',
  textAlign: 'left', 
  color: 'white', // <--- Yahan comma hona chahiye tha
  backgroundColor: 'black'
};


const cellStyle = {
  padding: '16px 24px',
  fontSize: '0.875rem',
  color: '#475569',
  verticalAlign: 'middle'
};


  const fetchLocation = () => {
    setFormData(prev => ({ ...prev, location: 'Locating...' }));
    if ("geolocation" in navigator) {
      navigator.geolocation.getCurrentPosition(async (position) => {
        try {
          const { latitude, longitude } = position.coords;
          const response = await axios.get(`https://nominatim.openstreetmap.org/reverse?format=json&lat=${latitude}&lon=${longitude}`);
          const addr = response.data.address;
          const city = addr.city || addr.town || addr.village || addr.suburb || '';
          const state = addr.state || '';
          const shortAddress = city && state ? `${city}, ${state}` : response.data.display_name.split(',').slice(0, 2).join(',');

          setFormData(prev => ({ ...prev, location: shortAddress }));
          Swal.fire({
            icon: 'success',
            title: 'Location Found',
            text: shortAddress,
            toast: true,
            position: 'top-end',
            timer: 2000,
            showConfirmButton: false
          });
        } catch (error) {
          setFormData(prev => ({ ...prev, location: 'Location Error' }));
        }
      }, () => {
        setFormData(prev => ({ ...prev, location: '' }));
        Swal.fire("Error", "GPS Permission Denied", "error");
      });
    }
  };

 

const fetchKpiData = async () => {
  try {
    // Using the list endpoint to get both the count and the data
    const response = await axios.get("http://localhost:5258/api/HRMS/requisition/list");
    const list = response.data || [];
    
    // Update the KPI count
    setKpiStats(prev => ({
      ...prev,
      openRequisitions: list.length
    }));

    // Update the list used in the modal
    setRequisitionList(list); 
  } catch (error) {
    console.error("Error fetching KPI data:", error);
  }
};



  

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
  };

  const handleSalaryBlur = () => {
    const minSal = parseFloat(formData.salaryMin);
    const maxSal = parseFloat(formData.salaryMax);
    if (!isNaN(minSal) && !isNaN(maxSal) && minSal > maxSal) {
      Swal.fire({
        icon: 'warning',
        title: 'Invalid Salary Range',
        text: 'Minimum salary cannot be greater than Maximum salary',
        toast: true,
        position: 'top-end',
        showConfirmButton: false,
        timer: 3000,
        timerProgressBar: true
      });
    }
  };

  const handleSubmit = async () => {
    if (!formData.department || !formData.jobTitle || !formData.description || !formData.vacancies) {
      Swal.fire("Warning", "Please fill all required fields (*)", "warning");
      return;
    }

    try {

      // const payload = {
      //   requisitionID: 0,
      //   department: formData.department,
      //   jobTitle: formData.jobTitle,
      //   vacancies: parseInt(formData.vacancies),
      //   experienceRequired: formData.experience,
      //   salaryRangeMin: parseFloat(formData.salaryMin),
      //   salaryRangeMax: parseFloat(formData.salaryMax),
      //   requiredSkills: formData.skills,
      //   jobDescription: formData.description,
      //   status: 'DRAFT',
      //   createdBy: parseInt(session.id)
      // };

  const payload = {
  requisitionID: 0,
  department: formData.department,
  jobTitle: formData.jobTitle,
  vacancies: parseInt(formData.vacancies),
  experienceRequired: formData.experienceRequired, 
  salaryRangeMin: parseFloat(formData.salaryRangeMin),
  salaryRangeMax: parseFloat(formData.salaryRangeMax),
  

  requiredSkills: formData.requiredSkills, 
  location: formData.location,             
  jobType: formData.jobType,              
 
  
  jobDescription: formData.jobDescription,
  status: 'DRAFT',
  createdBy: parseInt(session.id)
};

      const response = await axios.post("http://localhost:5258/api/HRMS/requisition/save", payload);
if (response.data.success) {
  const savedJob = response.data.data;

  setPostedJob({
    id: savedJob.requisitionID?.toString() || '',
    title: savedJob.jobTitle || '',
    location: savedJob.location || '',
    jobType: savedJob.jobType || ''
  });

  Swal.fire("Success", response.data.message, "success");

  setFormData({
    department: '',
    jobTitle: '',
    vacancies: '',
    experienceRequired: '',
    salaryRangeMin: '',
    salaryRangeMax: '',
    location: '',
    jobType: 'Full-time',
    requiredSkills: '',
    jobDescription: ''
  });

  fetchKpiData();
}else {
  Swal.fire("Error", "Failed to save requisition", "error");
}
    } catch (error: any) {
      Swal.fire("Error", error.response?.data?.message || "Something went wrong", "error");
    }
  };

  useEffect(() => {
    const fetchDepartments = async () => {
      try {
        const response = await axios.get("http://localhost:5258/api/HRMS/departments?divCode=1");
        setDepartments(response.data || []);
      } catch (error) {
        console.error("Error fetching departments:", error);
      }
    };
    fetchDepartments();
    fetchKpiData();

    if (typeof window !== 'undefined') {
      const name = localStorage.getItem("userName") || "Vinsum Admin";
      const id = localStorage.getItem("userCode") || "1";
      const dept = localStorage.getItem("userDepartment") || "";
      let role = localStorage.getItem("userRole") || "HR Manager";

      const profileImage = localStorage.getItem("userImage") || "";
      setSession({ name, id, role, profileImage });
      if (role !== 'HR Manager') {
        setActiveMenu('Requisition');
      }
    }
  }, []);

  return (
    <DashboardLayout>
      <div className="recruitment-dashboard">
        <main className="main-content">
          <header className="header">
            <h1 className="page-title">Recruitment Process</h1>
            <div className="header-actions">
              <div className="header-search">
                <Search size={16} color="#94a3b8" />
                <input type="text" placeholder="Search candidates, jobs..." />
              </div>
              <div className="header-right">
                <div className="notification-wrapper">
                  <Bell size={20} color="#64748b" />
                  <span className="notif-count">5</span>
                </div>
                <div className="user-profile">
                  {/* <img src={session.profileImage || "https://i.pravatar.cc/150?u=rahul"} alt="User" className="user-avatar" /> */}
                  <div className="user-text">
                    <p className="user-name">{session.name}</p>
                    <p className="user-role">{session.role}</p>
                  </div>
                  <ChevronDown size={14} color="#64748b" />
                </div>
                {activeMenu !== 'Requisition' && (
                  <button className="btn-create" onClick={() => setActiveMenu('Requisition')}>
                    <Plus size={16} /> Create New Requisition
                  </button>
                )}
              </div>
            </div>
          </header>

          <div className="dashboard-body">
            <section className="process-flow">
              <div className={`step ${activeMenu === 'Requisition' ? 'step-active' : ''}`} onClick={() => setActiveMenu('Requisition')}>
                <div className="step-icon bg-blue"><FileText size={18} /></div>
                <span className="step-label">Requisition</span>
              </div>
              <div className="step-arrow"><ArrowRight size={16} /></div>
              <div className={`step ${activeMenu === 'Job Posting' ? 'step-active' : ''}`} onClick={() => setActiveMenu('Job Posting')}>
                <div className="step-icon bg-purple"><Briefcase size={18} /></div>
                <span className="step-label">Job Posting</span>
              </div>
              <div className="step-arrow"><ArrowRight size={16} /></div>
              <div className={`step ${activeMenu === 'Candidates' ? 'step-active' : ''}`} onClick={() => setActiveMenu('Candidates')}>
                <div className="step-icon bg-teal"><Users size={18} /></div>
                <span className="step-label">Sourcing</span>
              </div>
              <div className="step-arrow"><ArrowRight size={16} /></div>
              <div className={`step ${activeMenu === 'Screening' ? 'step-active' : ''}`} onClick={() => setActiveMenu('Screening')}>
                <div className="step-icon bg-purple-dark"><Search size={18} /></div>
                <span className="step-label">Screening</span>
              </div>
              <div className="step-arrow"><ArrowRight size={16} /></div>
              <div className={`step ${activeMenu === 'Interviews' ? 'step-active' : ''}`} onClick={() => setActiveMenu('Interviews')}>
                <div className="step-icon bg-green">5</div>
                <span className="step-label">Interview</span>
              </div>
              <div className="step-arrow"><ArrowRight size={16} /></div>
              <div className={`step ${activeMenu === 'Offers' ? 'step-active' : ''}`} onClick={() => setActiveMenu('Offers')}>
                <div className="step-icon bg-red">6</div>
                <span className="step-label">Offer</span>
              </div>
              <div className="step-arrow"><ArrowRight size={16} /></div>
              <div className={`step ${activeMenu === 'Onboarding' ? 'step-active' : ''}`} onClick={() => setActiveMenu('Onboarding')}>
                <div className="step-icon bg-purple">7</div>
                <span className="step-label">Onboarding</span>
              </div>
            </section>

            <section className="kpi-grid">
              {/* <div className="kpi-card bg-blue">
                <div className="kpi-icon-box"><Briefcase size={22} /></div>
                <div className="kpi-info">
                  <p className="kpi-label">Open Requisitions</p>
                  <p className="kpi-value">{kpiStats.openRequisitions}</p>
                  <p className="kpi-trend">Live data</p>
                </div>
              </div> */}
               <div 
                className="kpi-card bg-blue"
                onClick={() => setShowList(true)}
                style={{ cursor: "pointer" }}
              >
                <div className="kpi-icon-box"><Briefcase size={22} /></div>
                <div className="kpi-info">
                  <p className="kpi-label">Open Requisitions</p>
                  <p className="kpi-value">{kpiStats.openRequisitions}</p>
                  <p className="kpi-trend">Live data</p>
                </div>
              </div>

              <div className="kpi-card bg-green">
                <div className="kpi-icon-box"><Users size={22} /></div>
                <div className="kpi-info">
                  <p className="kpi-label">Total Candidates</p>
                  <p className="kpi-value"></p>
                  <p className="kpi-trend"> added today</p>
                </div>
              </div>
              <div className="kpi-card bg-purple">
                <div className="kpi-icon-box"><Calendar size={22} /></div>
                <div className="kpi-info">
                  <p className="kpi-label">Interviews Scheduled</p>
                  <p className="kpi-value"></p>
                  <p className="kpi-trend"> today</p>
                </div>
              </div>
              <div className="kpi-card bg-orange">
                <div className="kpi-icon-box"><CheckCircle2 size={22} /></div>
                <div className="kpi-info">
                  <p className="kpi-label">Offers Released</p>
                  <p className="kpi-value"></p>
                  <p className="kpi-trend"> pending acceptance</p>
                </div>
              </div>
            </section>

{/* --- Copy Start From Here --- */}
{showList && (
  <div style={{
    position: 'fixed',
    top: 0,
    left: 0,
    width: '100vw',
    height: '100vh',
    backgroundColor: 'rgba(15, 23, 42, 0.6)', // Darker overlay
    backdropFilter: 'blur(4px)', // Modern blur effect
    display: 'flex',
    justifyContent: 'center',
    alignItems: 'center',
    zIndex: 9999 
  }}>
    <div style={{
      background: '#ffffff',
      borderRadius: '16px',
      width: '90%',
      maxWidth: '800px',
      maxHeight: '85vh',
      display: 'flex',
      flexDirection: 'column',
      boxShadow: '0 25px 50px -12px rgba(0, 0, 0, 0.25)',
      overflow: 'hidden'
    }}>
      
      {/* Modal Header */}
      <div style={{
        padding: '20px 24px',
        borderBottom: '1px solid #e2e8f0',
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center',
        background: '#f8fafc'
      }}>
        <div>
          <h2 style={{ margin: 0, fontSize: '1.25rem', fontWeight: '700', color: '#d11515' }}>
            Open Requisitions
          </h2>
          <p style={{ margin: 0, fontSize: '0.875rem', color: '#64748b' }}>
            Showing {requisitionList?.length || 0} active requests
          </p>
        </div>
        <button 
          onClick={() => setShowList(false)}
          style={{
            cursor: 'pointer',
            border: 'none',
            background: '#f1f5f9',
            borderRadius: '50%',
            width: '36px',
            height: '36px',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            transition: 'all 0.2s'
          }}
        >
          <X size={20} color="#475569" />
        </button>
      </div>

      {/* Modal Body - Table Section */}
      <div style={{ padding: '0', overflowY: 'auto', flex: 1 }}>
        <table style={{ width: '100%', borderCollapse: 'collapse', textAlign: 'left' }}>
          <thead style={{ position: 'sticky', top: 0, background: '#f8fafc', zIndex: 10 }}>
            <tr>
              <th style={headerStyle}>REQUISITION_ID</th>
              <th style={headerStyle}>JOB_TITLE</th>
              <th style={headerStyle}>DEPARTMENT</th>
              <th style={headerStyle}>STATUS</th>
            </tr>
          </thead>
          <tbody>
            {requisitionList && requisitionList.length > 0 ? (
              requisitionList.map((item, index) => (
                <tr key={index} style={{ borderBottom: '1px solid #f1f5f9' }}>
                  <td style={cellStyle}>
                    <span style={{ fontWeight: '600', color: '#6366f1' }}>
                      #{item.requisitionID || index + 1}
                    </span>
                  </td>
                  <td style={cellStyle}>
                    <div style={{ fontWeight: '500', color: '#1e293b' }}>{item.jobTitle}</div>
                  </td>
                  <td style={cellStyle}>
                    <span style={{ 
                      padding: '4px 10px', 
                      background: '#e0e7ff', 
                      color: '#4338ca',
                      borderRadius: '12px',
                      fontSize: '0.75rem',
                      fontWeight: '600'
                    }}>
                      {item.department}
                    </span>
                  </td>
                  <td style={cellStyle}>{item.status || '1'}</td>
                </tr>
              ))
            ) : (
              <tr>
                <td colSpan={4} style={{ textAlign: 'center', padding: '60px 20px', color: '#94a3b8' }}>
                  <div style={{ marginBottom: '10px' }}><Briefcase size={40} strokeWidth={1} /></div>
                  <p>No open requisitions found.</p>
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      {/* Modal Footer */}
      <div style={{
        padding: '16px 24px',
        borderTop: '1px solid #e2e8f0',
        textAlign: 'right',
        background: '#ffffff'
      }}>
        <button 
          onClick={() => setShowList(false)}
          style={{
            padding: '10px 20px',
            backgroundColor: 'blue',
            color: 'white',
            border: 'none',
            borderRadius: '8px',
            fontWeight: '600',
            cursor: 'pointer'
          }}
        >
          Close
        </button>
      </div>
    </div>
  </div>
)}
{/* --- Copy End --- */}

            <div className={`modules-container ${activeMenu === 'Dashboard' ? 'grid-view' : 'focused-view'}`}>
              {(activeMenu === 'Dashboard' || activeMenu === 'Requisition' || activeMenu === 'Job Posting') && (
                <section className="middle-grid">
                  {(session.role === 'USER' || activeMenu === 'Dashboard' || activeMenu === 'Requisition') && (
                    <div className="dashboard-card">
                      <div className="card-header-row">
                        <div className="card-title-group">
                          <div className="card-icon-small bg-purple"><FileText size={16} /></div>
                          <div>
                            <h3>1. Requisition Management</h3>
                            <p>Create hiring request for approval</p>
                          </div>
                        </div>
                        <span className="badge-draft">Draft</span>
                      </div>
                      <div className="requisition-form">
                        <div className="form-row">
                          <div className="form-col">
                            <label>Department <span className="required">*</span></label>
                            <select className="input-field" name="department" value={formData.department} onChange={handleChange}>
                              <option value="">Select Department</option>
                              {departments.map((dept) => <option key={dept.value} value={dept.value}>{dept.text}</option>)}
                            </select>
                          </div>
                          <div className="form-col">
                            <label>Job Title <span className="required">*</span></label>
                            <input type="text" className="input-field" name="jobTitle" value={formData.jobTitle} onChange={handleChange} />
                          </div>
                        </div>
                        <div className="form-row">
                          <div className="form-col">
                            <label>No. of Vacancies <span className="required">*</span></label>
                            <input type="number" className="input-field" name="vacancies" value={formData.vacancies} onChange={handleChange} min="1" />
                          </div>

                          
                          <div className="form-col">
                            <label>Experience Required <span className="required">*</span></label>
                             <input
    type="text"
    className="input-field"
    name="experience"
    value={formData.experience}
    onChange={handleChange}
  />
                          </div>
                        </div>

                        <div className="form-row">
                          <div className="form-col">
                            <label>Salary Range (LPA)</label>
                            <div className="salary-group">
                              <input style={{ width: '60px' }} type="text" className="input-field" name="salaryMin" value={formData.salaryMin} onChange={handleChange} onBlur={handleSalaryBlur} />
                              <span>To</span>
                              <input style={{ width: '60px' }} type="text" className="input-field" name="salaryMax" value={formData.salaryMax} onChange={handleChange} onBlur={handleSalaryBlur} />
                            </div>
                          </div>
                                       <div>
                            <div className="form-col">
                            <label> Required Skill<span className="required">*</span></label>
                           <input
                            type="text"
                            className="input-field"
                            name="requiredSkills"
                            value={formData.requiredSkills}
                            onChange={handleChange}
                          />
                          </div>
                        </div>
                        </div>

              




                        <div className="form-row">
                          <div className="form-col">
                            <label>Location <span className="required">*</span></label>
                            <div className="input-with-icon">
                              <input type="text" className="input-field" name="location" value={formData.location} onChange={handleChange} placeholder="e.g. Gurgaon, India" />
                              <button type="button" className="icon-btn-inner" onClick={fetchLocation} title="Get Live Location">
                                <MapPin size={18} color="#5849be" />
                              </button>
                            </div>
                          </div>
                          <div className="form-col">
                            <label>Job Type <span className="required">*</span></label>
                            <select className="input-field" name="jobType" value={formData.jobType} onChange={handleChange}>
                              <option value="Full-time">Full-time</option>
                              <option value="Part-time">Part-time</option>
                              <option value="Contract">Contract</option>
                              <option value="Freelance">Freelance</option>
                            </select>
                          </div>
                        </div>
                        <div className="form-row single">
                          <div className="form-col">
                            <label>Job Description <span className="required">*</span></label>
                            <textarea className="input-field textarea" name="description" value={formData.description} onChange={handleChange}></textarea>
                          </div>
                        </div>
                        <div className="form-footer">
                          <button className="btn-submit" onClick={handleSubmit}>Submit for Approval</button>
                        </div>
                      </div>
                    </div>
                  )}

                  {(activeMenu === 'Dashboard' || activeMenu === 'Job Posting') && (
                    <div className="dashboard-card">
                      <div className="card-header-row">
                        <div className="card-title-group">
                          <div className="card-icon-small bg-teal"><Briefcase size={16} /></div>
                          <div>
                            <h3>2. Job Posting</h3>
                            <p>Publish job on different platforms</p>
                          </div>
                        </div>
                        <span className={`badge-${jobPosting.status.toLowerCase()}`}>{jobPosting.status}</span>
                      </div>
                      {jobPosting.status === 'PUBLISHED' && (
                        <div className="success-banner">
                          <CheckCircle2 size={16} /> Job {postedJob.id} has been published successfully!
                        </div>
                      )}
                      <div className="job-details-grid">
                        <div><label>Job ID</label><p>{postedJob.id}</p></div>
                        <div><label>Job Title</label><p>{postedJob.title}</p></div>
                        <div>
                          <label>Published On</label>
                          <input type="date" className="input-field" value={jobPosting.publishedOn} onChange={(e) => setJobPosting(prev => ({ ...prev, publishedOn: e.target.value }))} />
                        </div>
                        <div>
                          <label>Expiry Date</label>
                          <input type="date" className="input-field" value={jobPosting.expiryDate} onChange={(e) => setJobPosting(prev => ({ ...prev, expiryDate: e.target.value }))} />
                        </div>
                      </div>
                      
                          <div className="form-row">
                          <div className="form-col">
                            <label>Location <span className="required">*</span></label>
                            <div className="input-with-icon">
                              <input type="text" className="input-field" name="location" value={formData.location} onChange={handleChange} placeholder="e.g. Gurgaon, India" />
                              <button type="button" className="icon-btn-inner" onClick={fetchLocation} title="Get Live Location">
                                <MapPin size={18} color="#5849be" />
                              </button>
                            </div>
                          </div>
                          <div className="form-col">
                            <label>Job Type <span className="required">*</span></label>
                            <select className="input-field" name="jobType" value={formData.jobType} onChange={handleChange}>
                              <option value="Full-time">Full-time</option>
                              <option value="Part-time">Part-time</option>
                              <option value="Contract">Contract</option>
                              <option value="Freelance">Freelance</option>
                            </select>
                          </div>
                        </div> 


                      <div className="platforms-section">
                        <label className="platforms-label"><Layers size={14} /> Platforms</label>
                        <div className="checkbox-grid">
                          <label className="check-item"><input type="checkbox" checked={jobPosting.platforms.website} onChange={() => handlePlatformChange('website')} /> Website</label>
                          <label className="check-item"><input type="checkbox" checked={jobPosting.platforms.naukri} onChange={() => handlePlatformChange('naukri')} /> Naukri.com</label>
                          <label className="check-item"><input type="checkbox" checked={jobPosting.platforms.linkedin} onChange={() => handlePlatformChange('linkedin')} /> LinkedIn</label>
                          <label className="check-item"><input type="checkbox" checked={jobPosting.platforms.indeed} onChange={() => handlePlatformChange('indeed')} /> Indeed</label>
                        </div>
                      </div>
                      <div className="card-footer-buttons">
                        <button className="btn-view-details" onClick={() => {
Swal.fire({
  title: `Job Summary: ${postedJob.id}`,
  html: `<div style="text-align: left;">
    <p><strong>Job Title:</strong> ${postedJob.title || formData.jobTitle || 'N/A'}</p>
    <p><strong>Published On:</strong> ${jobPosting.publishedOn || 'N/A'}</p>
    <p><strong>Expiry Date:</strong> ${jobPosting.expiryDate || 'N/A'}</p>
    <p><strong>Status:</strong> ${jobPosting.status}</p>
    <p><strong>Location:</strong> ${formData.location || 'N/A'}</p>
    <p><strong>Job Type:</strong> ${formData.jobType || 'N/A'}</p>
  </div>`,
  confirmButtonColor: '#5849be'
});
                        }}>View Job Details</button>
                        {jobPosting.status !== 'PUBLISHED' ? (
                          <button className="btn-submit" onClick={handlePublish}>Publish Job</button>
                        ) : (
                          <button className="btn-unpublish" onClick={handleUnpublish}>Unpublish</button>
                        )}
                      </div>
                    </div>
                  )}
                </section>
              )}

              {(activeMenu === 'Dashboard' || activeMenu === 'Candidates') && (
                <section className="pool-section">
                  <div className="pool-card">
                    <div className="pool-header">
                      <div className="card-title-group">
                        <div className="card-icon-small bg-blue"><Users size={16} /></div>
                        <div>
                          <h3>3. Candidate Pool (Applications)</h3>
                          <p>Candidates collected from all sources</p>
                        </div>
                      </div>
                    </div>
                    <div className="table-wrapper">
                      <table className="candidate-table">
                        <thead>
                          <tr>
                            <th>Candidate</th>
                            <th>Source</th>
                            <th>Applied On</th>
                            <th>Experience</th>
                            <th>Status</th>
                          </tr>
                        </thead>
                        <tbody>
                          <tr>
                           
                          </tr>
                        </tbody>
                      </table>
                    </div>
                  </div>
                </section>
              )}

              {/* 4. Profile Screening (PPT Design) */}
              {(activeMenu === 'Dashboard' || activeMenu === 'Screening') && (
                <section className="ppt-design-section">
                  <div className="ppt-card card-blue">
                    <div className="ppt-card-header">
                      <h3>4. Screening & Shortlisting</h3>
                      <p>Resume evaluation & shortlisting</p>
                    </div>
                    <div className="ppt-card-body">
                      <div className="ppt-stats-grid">
                        <div className="ppt-stat">
                          <p className="ppt-stat-label">TOTAL APPLIED</p>
                          <p className="ppt-stat-value text-blue"></p>
                        </div>
                        <div className="ppt-stat">
                          <p className="ppt-stat-label">SHORTLISTED</p>
                          <p className="ppt-stat-value text-green"></p>
                        </div>
                        <div className="ppt-stat">
                          <p className="ppt-stat-label">REJECTED</p>
                          <p className="ppt-stat-value text-red"></p>
                        </div>
                      </div>
                      <div className="ppt-footer-action">
                        <button className="ppt-btn-outline">View Screening List</button>
                      </div>
                    </div>
                  </div>
                </section>
              )}

              {/* 5. Selection Process (PPT Design) */}
              {(activeMenu === 'Dashboard' || activeMenu === 'Interviews') && (
                <section className="ppt-design-section mt-32">
                  <div className="ppt-card card-green">
                    <div className="ppt-card-header">
                      <h3>5. Interview Stages</h3>
                    </div>
                    <div className="ppt-card-body">
                      <div className="ppt-timeline">
                        <div className="ppt-timeline-item">
                          <div className="ppt-timeline-icon"><CalendarDays size={16} color="#2ecc71" /></div>
                          <div className="ppt-timeline-content">
                            <h4>HR Interview</h4>
                            <p>Scheduled: 26 Apr 2024, 11:30 AM</p>
                            <span className="ppt-badge bg-green-light">COMPLETED</span>
                          </div>
                        </div>
                        <div className="ppt-timeline-item">
                          <div className="ppt-timeline-icon"><CalendarDays size={16} color="#3498db" /></div>
                          <div className="ppt-timeline-content">
                            <h4>Technical Interview</h4>
                            <p>Scheduled: 26 Apr 2024, 02:00 PM</p>
                            <span className="ppt-badge bg-orange-light">PENDING</span>
                          </div>
                        </div>
                        <div className="ppt-timeline-item">
                          <div className="ppt-timeline-icon"><Users size={16} color="#94a3b8" /></div>
                          <div className="ppt-timeline-content">
                            <h4>Managerial Interview</h4>
                            <p>Final Round</p>
                            <span className="ppt-badge bg-blue-light">PENDING</span>
                          </div>
                        </div>
                      </div>
                      <button className="ppt-btn-full bg-green">+ Schedule Interview</button>
                    </div>
                  </div>
                </section>
              )}

              {/* 6. Candidate Offer Details (PPT Design) */}
              {(activeMenu === 'Dashboard' || activeMenu === 'Offers' || activeMenu === 'Onboarding') && (
                <section className="ppt-design-section mt-32">
                  <div className="ppt-card card-red">
                    <div className="ppt-card-header">
                      <h3>6. Offer & Acceptance</h3>
                    </div>
                    <div className="ppt-card-body">
                      <div className="ppt-form-group">
                        <label>Selected Candidate</label>
                        <select className="ppt-input">
                          <option>Amit Sharma (amit.sharma@email.com)</option>
                        </select>
                      </div>
                      <div className="ppt-form-row">
                        <div className="ppt-form-group">
                          <label>Offered Salary (LPA)</label>
                          <input type="text" className="ppt-input" defaultValue="8.0" />
                        </div>
                        <div className="ppt-form-group">
                          <label>Joining Date</label>
                          <input type="date" className="ppt-input" defaultValue="2024-06-01" />
                        </div>
                      </div>
                      <div className="ppt-btn-group">
                        <button className="ppt-btn bg-red-dark"><FileText size={14} /> Generate Offer Letter</button>
                        <button className="ppt-btn bg-green"><Send size={14} /> Send Offer</button>
                      </div>
                    </div>
                  </div>
                </section>
              )}
            </div>
          </div>
        </main>
      </div>
    </DashboardLayout>
  );
}










