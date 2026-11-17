// Draws the three dashboard charts with Chart.js. The data comes from data-labels and data-values on each canvas.
(function () {
    if (typeof Chart === "undefined") {
        return;
    }

    const css = getComputedStyle(document.documentElement);
    const color = (name) => css.getPropertyValue(name).trim();

    Chart.defaults.font.family = "Inter, Arial, sans-serif";
    Chart.defaults.color = color("--campus-muted");

    function read(id) {
        const canvas = document.getElementById(id);
        if (!canvas) {
            return null;
        }
        return {
            canvas: canvas,
            labels: JSON.parse(canvas.dataset.labels || "[]"),
            values: JSON.parse(canvas.dataset.values || "[]")
        };
    }

    const status = read("chart-status");
    if (status) {
        new Chart(status.canvas, {
            type: "doughnut",
            data: {
                labels: status.labels,
                datasets: [{
                    data: status.values,
                    backgroundColor: [color("--status-open-text"), color("--status-progress-text"), color("--status-resolved-text")],
                    borderWidth: 0
                }]
            },
            options: {
                maintainAspectRatio: false,
                cutout: "62%",
                plugins: { legend: { position: "bottom" } }
            }
        });
    }

    function bar(id) {
        const chart = read(id);
        if (!chart) {
            return;
        }
        new Chart(chart.canvas, {
            type: "bar",
            data: {
                labels: chart.labels,
                datasets: [{
                    data: chart.values,
                    backgroundColor: color("--campus-primary"),
                    borderRadius: 6,
                    maxBarThickness: 22
                }]
            },
            options: {
                indexAxis: "y",
                maintainAspectRatio: false,
                plugins: { legend: { display: false } },
                scales: {
                    x: { beginAtZero: true, ticks: { precision: 0 }, grid: { color: color("--campus-border") } },
                    y: { grid: { display: false } }
                }
            }
        });
    }

    bar("chart-campus");
    bar("chart-category");
})();
