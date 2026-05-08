import DashboardLayout from "@/components/DashboardLayout";
import "./style.css";

export default function DelayInEarlyOut() {
    return (
        <DashboardLayout>
        <div className="attendance-page">

            {/* HEADER */}
            <header className="attendance-header">
                <div>
                    <h1>Delay In / Early Out</h1>
                    <span className="sub-title">Module Code: 2.2.1</span>
                </div>

                <div className="header-actions">
                    <button className="btn-outline">User Manual</button>
                    <button className="btn-excel">Export Excel</button>
                    <button className="btn-pdf">Export PDF</button>
                </div>
            </header>

            {/* FILTER SECTION */}
            <section className="filter-card">
                <h3>Filter Criteria</h3>

                <div className="filter-grid">
                    <div className="field">
                        <label>Zonal Office</label>
                        <select>
                            <option>Nothing selected</option>
                        </select>
                    </div>

                    <div className="field">
                        <label>Branch Code</label>
                        <select>
                            <option>Nothing selected</option>
                        </select>
                    </div>

                    <div className="field">
                        <label>Employee Code</label>
                        <select>
                            <option>Nothing selected</option>
                        </select>
                    </div>

                    <div className="field">
                        <label>From Date</label>
                        <input type="date" />
                    </div>

                    <div className="field">
                        <label>To Date</label>
                        <input type="date" />
                    </div>

                    <div className="field">
                        <label>Delay In Time</label>
                        <select>
                            <option>Nothing selected</option>
                            <option>5 Minutes</option>
                            <option>10 Minutes</option>
                            <option>15 Minutes</option>
                            <option>30 Minutes</option>
                        </select>
                    </div>

                    <div className="field">
                        <label>Early Out Time</label>
                        <select>
                            <option>Nothing selected</option>
                            <option>5 Minutes</option>
                            <option>10 Minutes</option>
                            <option>15 Minutes</option>
                            <option>30 Minutes</option>
                        </select>
                    </div>
                </div>

                <div className="filter-actions">
                    <button className="btn-primary">Submit</button>
                    <button className="btn-secondary">Clear</button>
                </div>
            </section>

            {/* TABLE */}
            <section className="table-section">
                <div className="table-title">Delay / Early Out Details</div>

                <div className="table-container">
                    <table>
                        <thead>
                            <tr>
                                <th>Emp Code</th>
                                <th>Employee Name</th>
                                <th>Department</th>
                                <th>Attendance Date</th>
                                <th>In Time</th>
                                <th>Out Time</th>
                                <th>Delay In</th>
                                <th>Early Out</th>
                                <th>Working Hours</th>
                                <th>Attendance Source</th>
                                <th>Location</th>
                            </tr>
                        </thead>

                        <tbody>
                            <tr>
                                <td colSpan="11" className="no-data">
                                    No delay / early out records found
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </section>

        </div>
        </DashboardLayout>
    );
}
