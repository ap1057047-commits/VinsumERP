"use client";

import React, { useState, useEffect } from "react";
import {
  ArrowRight, Cake, LayoutDashboard, Search, Mail,
  Download, Database, Info, FileSpreadsheet, RotateCcw
} from "lucide-react";
import { useRouter } from "next/navigation";
import "./style.css";
import DashboardLayout from "@/components/DashboardLayout";
import { API_BASE_URL } from "@/config/api";

interface Employee {
  id: string;
  img: string;
  name: string;
  branch: string;
  dept: string;
  dob: string;
  email: string;
  isToday?: boolean;
}

export default function BirthdayDashboard() {
  const router = useRouter();
  const [searchTerm, setSearchTerm] = useState("");
  const [employees, setEmployees] = useState<Employee[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    fetchBirthdays();

    // Set up real-time updates every 5 minutes
    const interval = setInterval(fetchBirthdays, 5 * 60 * 1000);

    return () => clearInterval(interval);
  }, []);

  const fetchBirthdays = async () => {
    try {
      setLoading(true);
      const apiUrl = `${API_BASE_URL}/api/HRMS/birthdays/month`;
      console.log("Fetching birthdays from:", apiUrl);

      const response = await fetch(apiUrl, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json',
        },
      });

      if (!response.ok) {
        const errorText = await response.text();
        console.error("API Error Response:", errorText);
        throw new Error(`Failed to fetch birthdays: ${response.status} ${response.statusText}`);
      }

      const data = await response.json();
      console.log("Received birthday data:", data);

      // Transform API data to match component structure
      const transformedData = data.map((emp: any) => {
        const firstName = emp.firstName || "";
        const middleName = emp.middleName || "";
        const lastName = emp.lastName || "";
        const dateOfBirth = emp.dateOfBirth;
        const officeEmail = emp.officeEmail || "";
        const personalEmail = emp.personalEmail || "";
        const imgPath = emp.imgPath;
        const emplid = emp.emplId || "";
        const gender = emp.gender || "M";
        const branchName = emp.branchName || "N/A";
        const deptName = emp.deptName || "N/A";

        // Format date of birth
        let dobFormatted = "N/A";
        if (dateOfBirth) {
          try {
            const dob = new Date(dateOfBirth);
            dobFormatted = dob.toLocaleDateString('en-US', { month: 'short', day: 'numeric' }).toUpperCase();
          } catch (e) {
            console.error("Error parsing date:", dateOfBirth);
          }
        }

        // Build full name
        const fullName = `${firstName} ${middleName} ${lastName}`.trim() || "N/A";

        // Handle image path
        let imgUrl = `https://randomuser.me/api/portraits/${gender === 'F' ? 'women' : 'men'}/${Math.floor(Math.random() * 50)}.jpg`;
        if (imgPath) {
          imgUrl = imgPath.startsWith('http')
            ? imgPath
            : `${API_BASE_URL.replace('/api', '')}/${imgPath.replace(/\\/g, '/')}`;
        }

        const today = new Date();
        const bday = new Date(dateOfBirth);
        const isToday = bday.getDate() === today.getDate() && bday.getMonth() === today.getMonth();

        return {
          id: emplid || Math.random().toString(),
          img: imgUrl,
          name: fullName,
          branch: branchName,
          dept: deptName,
          dob: dobFormatted,
          email: officeEmail.trim() || personalEmail.trim() || "",
          isToday,
        };
      });

      setEmployees(transformedData);
      setError(null);
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : "An error occurred";
      setError(errorMessage);
      console.error("Error fetching birthdays:", err);
    } finally {
      setLoading(false);
    }
  };

  const filteredEmployees = employees.filter((emp) =>
    emp.name.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const handleEmailWish = (emp: Employee) => {
    const email = emp.email;
    if (!email) {
      alert("Email not available for this employee");
      return;
    }

    const subject = `🎉 Happy Birthday ${emp.name}! 🎂`;
    const body = `Dear ${emp.name},

Warmest birthday greetings from the entire VINSUM HRMS team! 🎊

Have a fantastic birthday 🎁🎉

Best Regards,
HR Department`;

    const gmailUrl = `https://mail.google.com/mail/?view=cm&fs=1&to=${email}&su=${encodeURIComponent(subject)}&body=${encodeURIComponent(body)}`;
    window.open(gmailUrl, "_blank");
  };

  return (
    <DashboardLayout>
      <div className="erp-container">
        <header className="top-header">
          <div className="header-left">
            <div className="header-title">Birthday Dashboard</div>
            <div style={{ fontSize: '11px', opacity: 0.8 }}>Management Portal / HRMS / Birthdays</div>
          </div>
          <button className="manual-btn">
            <Download size={14} /> User Manual
          </button>
        </header>

        <section className="record-section">
          <div className="record-header">
            <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
              <Database size={18} style={{ color: '#dc3545' }} />
              <h2>Employee Birthdays</h2>
            </div>
            <div style={{ display: 'flex', gap: '10px' }}>
              <button className="visibility-btn" onClick={() => window.print()}>
                <FileSpreadsheet size={12} style={{ marginRight: '5px' }} /> Export
              </button>
              <div style={{
                display: 'flex',
                alignItems: 'center',
                backgroundColor: 'white',
                border: '1px solid #e2e8f0',
                borderRadius: '6px',
                padding: '4px 10px',
                width: '240px'
              }}>
                <Search size={14} style={{ color: '#94a3b8', marginRight: '8px' }} />
                <input
                  type="text"
                  placeholder="Search name..."
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  style={{ border: 'none', outline: 'none', fontSize: '12px', width: '100%' }}
                />
              </div>
            </div>
          </div>

          <div className="table-container">
            {loading ? (
              <div style={{ padding: "40px", textAlign: "center", color: "#64748b" }}>
                <RotateCcw className="animate-spin" size={24} style={{ margin: "0 auto 10px", animation: "spin 2s linear infinite" }} />
                Loading employee records...
                <style jsx>{`
                  @keyframes spin {
                    from { transform: rotate(0deg); }
                    to { transform: rotate(360deg); }
                  }
                `}</style>
              </div>
            ) : error ? (
              <div style={{ padding: "40px", color: "#dc3545", textAlign: "center" }}>
                <Info size={24} style={{ margin: "0 auto 10px" }} />
                Error: {error}
              </div>
            ) : (
              <table className="custom-table">
                <thead>
                  <tr>
                    <th>Profile</th>
                    <th>Employee Name</th>
                    <th>Branch</th>
                    <th>Department</th>
                    <th>DOB</th>
                    <th style={{ textAlign: "center" }}>Action</th>
                  </tr>
                </thead>
                <tbody>
                  {filteredEmployees.length === 0 ? (
                    <tr>
                      <td colSpan={6} style={{ textAlign: "center", padding: "40px", color: "#64748b" }}>
                        No records found for the current month.
                      </td>
                    </tr>
                  ) : (
                    filteredEmployees.map((emp) => (
                      <tr key={emp.id} className={emp.isToday ? "highlight-birthday" : ""}>
                        <td>
                          <div className="profile-container">
                            <img src={emp.img} className="profile-img" alt={emp.name} />
                          </div>
                        </td>
                        <td className="emp-name">
                          {emp.name}
                          {emp.isToday && <span className="today-label">BIRTHDAY TODAY</span>}
                        </td>
                        <td>
                          <span className="badge">{emp.branch}</span>
                        </td>
                        <td>{emp.dept}</td>
                        <td className={emp.isToday ? "dob-highlight" : ""}>{emp.dob}</td>
                        <td style={{ textAlign: "center" }}>
                          <button
                            className="wish-btn"
                            onClick={() => handleEmailWish(emp)}
                            disabled={!emp.email}
                          >
                            <Mail size={14} /> Send Wish
                          </button>
                        </td>
                      </tr>
                    ))
                  )}
                </tbody>
              </table>
            )}
          </div>
        </section>

        <div style={{ display: 'flex', justifyContent: 'center' }}>
          <button className="dashboard-btn" onClick={() => router.push("/dashboard")}>
            <LayoutDashboard size={18} />
            Back to Dashboard
            <ArrowRight size={18} />
          </button>
        </div>
      </div>
    </DashboardLayout>
  );
}