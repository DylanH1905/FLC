let userGrowthChart;
let jobGrowthChart;

document.addEventListener("DOMContentLoaded", async function () {
    await loadDashboard();

    document.getElementById("dashboardRange")
        .addEventListener("change", async function () {
            showSkeletons(["users", "jobs", "applications", "revenue", "userGrowth", "jobGrowth", "recentUsers", "recentJobs"]);
            await loadDashboard();
        });
});

const hideSkeleton = (name) => {
    $(`#${name}Loading`).addClass("d-none");
    $(`#${name}Content`).removeClass("d-none");
};

const showSkeletons = (names = []) => {
    for (let name of names) {
        showSkeleton(name);
    }
};

const showSkeleton = (name) => {
    $(`#${name}Loading`).removeClass("d-none");
    $(`#${name}Content`).addClass("d-none");
};

async function loadDashboard() {
    const range = $("#dashboardRange").val();

    await Promise.all([
        loadOverview(range),
        loadUserGrowthChart(range),
        loadJobGrowthChart(range),
        loadRecentUsers(),
        loadRecentJobs()
    ]);
}

async function loadOverview(range) {
    try {
        const response = await fetch(`/admin/dashboard/overview?range=${range}`);
        const data = await response.json();

        hideSkeleton("users");
        $("#totalUsers").text(data.userStats.totalUsers);
        $("#newUsers").text(`+${data.userStats.totalNewUsers} người dùng mới`);

        hideSkeleton("jobs");
        $("#totalJobs").text(data.jobStats.totalJobs);
        $("#activeJobs").text(`${data.jobStats.activeJobs} việc đang mở`);

        hideSkeleton("applications");
        $("#totalApplications").text(data.applicationStats.totalApplications);
        $("#matchRate").text(`${data.applicationStats.matchRate}% tỷ lệ ứng tuyển`);

        hideSkeleton("revenue");
        const totalRevFormatted = data.revenueStats.totalRevenue.toLocaleString('vi-VN') + " đ";
        const rangeRevFormatted = data.revenueStats.revenueInRange.toLocaleString('vi-VN') + " đ";
        $("#totalRevenue").text(totalRevFormatted);
        $("#monthlyRevenue").text(`${rangeRevFormatted} trong kỳ`);
    } catch (e) {
        console.error("Lỗi tải overview:", e);
    }
}

async function loadUserGrowthChart(range) {
    try {
        const response = await fetch(`/admin/dashboard/user-growth?range=${range}`);
        const data = await response.json();

        const labels = data.map(x => x.label);
        const freelancers = data.map(x => x.freelancers);
        const employers = data.map(x => x.employers);

        if (userGrowthChart) {
            userGrowthChart.destroy();
        }

        const ctx = document.getElementById("userGrowthContent");

        userGrowthChart = new Chart(ctx, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: 'Freelancer',
                        data: freelancers,
                        borderColor: '#3b82f6',
                        backgroundColor: 'rgba(59, 130, 246, 0.1)',
                        borderWidth: 2.5,
                        tension: 0.4,
                        fill: true
                    },
                    {
                        label: 'Nhà tuyển dụng',
                        data: employers,
                        borderColor: '#ec4899',
                        backgroundColor: 'rgba(236, 72, 153, 0.1)',
                        borderWidth: 2.5,
                        tension: 0.4,
                        fill: true
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'top',
                        labels: { usePointStyle: true, font: { family: 'Inter', size: 12 } }
                    }
                },
                scales: {
                    x: { grid: { display: false } },
                    y: { grid: { color: 'rgba(0,0,0,0.05)' }, beginAtZero: true }
                }
            }
        });

        hideSkeleton("userGrowth");
    } catch (e) {
        console.error("Lỗi tải user growth chart:", e);
    }
}

async function loadJobGrowthChart(range) {
    try {
        const response = await fetch(`/admin/dashboard/job-growth?range=${range}`);
        const data = await response.json();

        const labels = data.map(x => x.label);
        const jobs = data.map(x => x.totalJobs);
        const applications = data.map(x => x.applications);

        if (jobGrowthChart) {
            jobGrowthChart.destroy();
        }

        const ctx = document.getElementById("jobGrowthContent");

        jobGrowthChart = new Chart(ctx, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: 'Việc làm',
                        data: jobs,
                        backgroundColor: '#3b82f6',
                        borderRadius: 6
                    },
                    {
                        label: 'Đơn ứng tuyển',
                        data: applications,
                        backgroundColor: '#10b981',
                        borderRadius: 6
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'top',
                        labels: { usePointStyle: true, font: { family: 'Inter', size: 12 } }
                    }
                },
                scales: {
                    x: { grid: { display: false } },
                    y: { grid: { color: 'rgba(0,0,0,0.05)' }, beginAtZero: true }
                }
            }
        });

        hideSkeleton("jobGrowth");
    } catch (e) {
        console.error("Lỗi tải job growth chart:", e);
    }
}

async function loadRecentUsers() {
    try {
        const response = await fetch(`/admin/dashboard/recent-users`);
        const data = await response.json();

        let html = '';

        if (!data || data.length === 0) {
            html = `<tr><td colspan="3" class="text-center text-muted py-4">Chưa có người dùng mới.</td></tr>`;
        } else {
            data.forEach(user => {
                let roleName = user.role;
                if (roleName === 'FREELANCER') roleName = 'Freelancer';
                else if (roleName === 'EMPLOYER') roleName = 'Nhà tuyển dụng';
                else if (roleName === 'ADMIN') roleName = 'Quản trị viên';
                else if (roleName === 'FINANCE_MANAGER') roleName = 'Quản lý tài chính';

                html += `
                    <tr>
                        <td class="ps-4 fw-bold text-dark">
                            <a href="/users/detail/${user.userId}" class="text-decoration-none text-dark hover-primary">${user.fullName}</a>
                        </td>
                        <td><span class="badge bg-light text-secondary border rounded-pill px-2.5 py-1 small fw-normal">${roleName}</span></td>
                        <td class="pe-4 text-end text-muted small">${formatDate(user.createdAt)}</td>
                    </tr>
                `;
            });
        }

        $("#recentUsersContent").html(html);
        hideSkeleton("recentUsers");
    } catch (e) {
        console.error("Lỗi tải recent users:", e);
    }
}

async function loadRecentJobs() {
    try {
        const response = await fetch(`/admin/dashboard/recent-jobs`);
        const data = await response.json();

        let html = '';

        if (!data || data.length === 0) {
            html = `<tr><td colspan="3" class="text-center text-muted py-4">Chưa có công việc mới.</td></tr>`;
        } else {
            data.forEach(job => {
                html += `
                    <tr>
                        <td class="ps-4 fw-bold text-dark">
                            <a href="/jobs/detail/${job.jobId}" class="text-decoration-none text-dark hover-primary">${job.title}</a>
                        </td>
                        <td class="text-secondary small"><i class="bi bi-building me-1"></i>${job.employerName}</td>
                        <td class="pe-4 text-end text-muted small">${formatDate(job.createdAt)}</td>
                    </tr>
                `;
            });
        }

        $("#recentJobsContent").html(html);
        hideSkeleton("recentJobs");
    } catch (e) {
        console.error("Lỗi tải recent jobs:", e);
    }
}

function formatDate(dateString) {
    if (!dateString) return "---";
    const date = new Date(dateString);
    return date.toLocaleDateString('vi-VN');
}