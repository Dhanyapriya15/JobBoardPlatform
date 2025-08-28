const API_BASE = "https://localhost:7150/api";

function saveToken(token) {
    localStorage.setItem("token", token);
}
function getToken() {
    return localStorage.getItem("token");
}
function logout() {
    localStorage.removeItem("token");
    window.location.href = "index.html";
}

// LOGIN
async function login(email, password) {
    const res = await fetch(`${API_BASE}/Auth/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email, password })
    });
    if (res.ok) {
        const data = await res.json();
        saveToken(data.token);
        // Redirect based on role
        if (data.role === "JobSeeker") window.location.href = "jobseeker.html";
        else if (data.role === "Employer") window.location.href = "employer.html";
        else if (data.role === "Admin") window.location.href = "admin.html";
    } else {
        alert("Login failed");
    }
}

// FETCH JOBS (Seeker)
async function fetchJobs() {
    const res = await fetch(`${API_BASE}/Jobs/search`, {
        headers: { Authorization: `Bearer ${getToken()}` }
    });
    if (res.ok) {
        const jobs = await res.json();
        const tbody = document.querySelector("#jobs-table-body");
        tbody.innerHTML = "";
        jobs.forEach(job => {
            const tr = document.createElement("tr");
            tr.innerHTML = `
        <td>${job.title}</td>
        <td>${job.companyName}</td>
        <td>${job.location}</td>
        <td>${job.jobType}</td>
        <td><button onclick="applyJob(${job.id})" class="btn">Apply</button></td>
      `;
            tbody.appendChild(tr);
        });
    }
}

// APPLY JOB
async function applyJob(jobId) {
    const res = await fetch(`${API_BASE}/Applications/apply/${jobId}`, {
        method: "POST",
        headers: { Authorization: `Bearer ${getToken()}` }
    });
    if (res.ok) {
        alert("Application submitted!");
    } else {
        alert("Failed to apply");
    }
}
