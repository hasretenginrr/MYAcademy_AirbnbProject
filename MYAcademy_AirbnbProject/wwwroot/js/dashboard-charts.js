(function () {
    "use strict";

    if (typeof Chart === "undefined") return;

    var css = getComputedStyle(document.documentElement);
    var token = function (name, fallback) { return (css.getPropertyValue(name) || "").trim() || fallback; };

    var series = token("--accent-dark", "#A87322");
    var textPrimary = token("--text", "#1F2933");
    var textSecondary = token("--muted", "#6B7280");
    var grid = token("--line-soft", "#EEF0F3");
    var surface = token("--card", "#FFFFFF");
    var font = token("--font-body", "system-ui, sans-serif");

    var euro = new Intl.NumberFormat(window.STAYORA_LOCALE || "tr-TR", { style: "currency", currency: "EUR", maximumFractionDigits: 0 });
    var compact = new Intl.NumberFormat(window.STAYORA_LOCALE || "tr-TR", { notation: "compact", maximumFractionDigits: 1 });

    function read(id) {
        var el = document.getElementById(id);
        return el ? JSON.parse(el.textContent) : [];
    }

    function hexToRgba(hex, alpha) {
        var h = hex.replace("#", "");
        var n = parseInt(h.length === 3 ? h.replace(/(.)/g, "$1$1") : h, 16);
        return "rgba(" + ((n >> 16) & 255) + "," + ((n >> 8) & 255) + "," + (n & 255) + "," + alpha + ")";
    }

    Chart.defaults.font.family = font;
    Chart.defaults.font.size = 12;
    Chart.defaults.color = textSecondary;

    var tooltip = {
        backgroundColor: surface,
        borderColor: grid,
        borderWidth: 1,
        titleColor: textSecondary,
        bodyColor: textPrimary,
        bodyFont: { weight: "600" },
        padding: 10,
        displayColors: false
    };

    var axisX = { grid: { display: false }, border: { color: grid }, ticks: { color: textSecondary } };

    var currentValueLabel = {
        id: "currentValueLabel",
        afterDatasetsDraw: function (chart, args, opts) {
            var points = chart.$points || [];
            var index = points.findIndex(function (p) { return p.current; });
            if (index < 0) return;
            var bar = chart.getDatasetMeta(0).data[index];
            if (!bar) return;
            var ctx = chart.ctx;
            ctx.save();
            ctx.fillStyle = textPrimary;
            ctx.font = "600 12px " + font;
            ctx.textAlign = "center";
            ctx.textBaseline = "bottom";
            ctx.fillText(opts.format(points[index].value), bar.x, bar.y - 6);
            ctx.restore();
        }
    };

    var todayLine = {
        id: "todayLine",
        afterDatasetsDraw: function (chart) {
            var points = chart.$points || [];
            var index = points.findIndex(function (p) { return p.current; });
            if (index < 0) return;
            var x = chart.scales.x.getPixelForValue(index);
            var area = chart.chartArea;
            var ctx = chart.ctx;
            ctx.save();
            ctx.strokeStyle = textSecondary;
            ctx.lineWidth = 1.5;
            ctx.setLineDash([6, 4]);
            ctx.beginPath();
            ctx.moveTo(x, area.top + 14);
            ctx.lineTo(x, area.bottom);
            ctx.stroke();
            ctx.setLineDash([]);
            ctx.fillStyle = textSecondary;
            ctx.font = "12px " + font;
            ctx.textAlign = "center";
            ctx.textBaseline = "top";
            ctx.fillText(T("Bugün %{0}", points[index].value), x, area.top);
            ctx.restore();
        }
    };

    var revenue = read("revenueData");
    var revenueCanvas = document.getElementById("revenueChart");
    if (revenueCanvas && revenue.length) {
        var revenueChart = new Chart(revenueCanvas, {
            type: "bar",
            data: {
                labels: revenue.map(function (p) { return p.label; }),
                datasets: [{
                    label: T("Gelir"),
                    data: revenue.map(function (p) { return p.value; }),
                    backgroundColor: series,
                    hoverBackgroundColor: hexToRgba(series, 0.8),
                    maxBarThickness: 24,
                    borderRadius: { topLeft: 4, topRight: 4 },
                    borderSkipped: "bottom"
                }]
            },
            options: {
                maintainAspectRatio: false,
                layout: { padding: { top: 22 } },
                plugins: {
                    legend: { display: false },
                    tooltip: Object.assign({}, tooltip, {
                        callbacks: { label: function (c) { return euro.format(c.parsed.y); } }
                    }),
                    currentValueLabel: { format: function (v) { return euro.format(v); } }
                },
                scales: {
                    x: axisX,
                    y: {
                        beginAtZero: true,
                        grid: { color: grid, lineWidth: 1 },
                        border: { display: false },
                        ticks: { maxTicksLimit: 5, callback: function (v) { return v >= 10000 ? compact.format(v) : v.toLocaleString("tr-TR"); } }
                    }
                }
            },
            plugins: [currentValueLabel]
        });
        revenueChart.$points = revenue;
        revenueChart.update("none");
    }

    var occupancy = read("occupancyData");
    var occupancyCanvas = document.getElementById("occupancyChart");
    if (occupancyCanvas && occupancy.length) {
        var occupancyChart = new Chart(occupancyCanvas, {
            type: "line",
            data: {
                labels: occupancy.map(function (p) { return p.label; }),
                datasets: [{
                    label: T("Doluluk"),
                    data: occupancy.map(function (p) { return p.value; }),
                    borderColor: series,
                    borderWidth: 2,
                    borderJoinStyle: "round",
                    borderCapStyle: "round",
                    backgroundColor: hexToRgba(series, 0.1),
                    fill: "origin",
                    tension: 0.25,
                    pointRadius: 0,
                    pointHoverRadius: 5,
                    pointHoverBackgroundColor: series,
                    pointHoverBorderColor: surface,
                    pointHoverBorderWidth: 2,
                    pointHitRadius: 12
                }]
            },
            options: {
                maintainAspectRatio: false,
                interaction: { mode: "index", intersect: false },
                plugins: {
                    legend: { display: false },
                    tooltip: Object.assign({}, tooltip, {
                        callbacks: {
                            title: function (items) {
                                var p = occupancy[items[0].dataIndex];
                                return p.current ? p.label + " (" + T("bugün") + ")" : p.label;
                            },
                            label: function (c) { return T("%{0} dolu", c.parsed.y); }
                        }
                    })
                },
                scales: {
                    x: Object.assign({}, axisX, { ticks: { color: textSecondary, maxTicksLimit: 8, maxRotation: 0 } }),
                    y: {
                        min: 0,
                        max: 100,
                        grid: { color: grid, lineWidth: 1 },
                        border: { display: false },
                        ticks: { stepSize: 25, callback: function (v) { return "%" + v; } }
                    }
                }
            },
            plugins: [todayLine]
        });
        occupancyChart.$points = occupancy;
        occupancyChart.update("none");
    }
})();
