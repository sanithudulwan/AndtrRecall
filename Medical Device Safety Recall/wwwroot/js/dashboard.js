// Helper for the dashboard charts. It uses the Chart.js library (loaded before this file).
// createChart(...) draws one chart. The colours come from CSS variables (--chart-1 ... --chart-5),
// so the charts also change colour when the user switches between light and dark mode.

var allCharts = [];   // every chart on the page (so we can recolour them later)

// Read a CSS variable, for example cssVar('--line')
function cssVar(name) {
    return getComputedStyle(document.documentElement).getPropertyValue(name).trim();
}

// The five chart colours of the current theme
function chartColours() {
    return [cssVar('--chart-1'), cssVar('--chart-2'), cssVar('--chart-3'), cssVar('--chart-4'), cssVar('--chart-5')];
}

// Turn #rrggbb into rgba(...) so we can make a soft fill colour
function toRgba(hex, alpha) {
    var r = parseInt(hex.substr(1, 2), 16);
    var g = parseInt(hex.substr(3, 2), 16);
    var b = parseInt(hex.substr(5, 2), 16);
    return 'rgba(' + r + ',' + g + ',' + b + ',' + alpha + ')';
}

// Put the current theme colours into one chart
function styleChart(chart) {
    var colours = chartColours();
    var type = chart.config.type;
    var dataset = chart.data.datasets[0];

    if (type === 'doughnut') {
        dataset.backgroundColor = colours;
        dataset.borderColor = cssVar('--surface');
        chart.options.plugins.legend.labels.color = cssVar('--text');
    } else if (type === 'bar') {
        dataset.backgroundColor = colours[0];
    } else if (type === 'line') {
        dataset.borderColor = colours[0];
        dataset.backgroundColor = toRgba(colours[0], 0.15);
        dataset.pointBackgroundColor = colours[0];
    }

    if (chart.options.scales && chart.options.scales.x) {
        chart.options.scales.x.ticks.color = cssVar('--muted');
        chart.options.scales.y.ticks.color = cssVar('--muted');
        chart.options.scales.y.grid.color = cssVar('--line');
    }
    chart.update();
}

// Draw a chart. type = 'doughnut', 'bar' or 'line'
function createChart(canvasId, type, labels, values, title) {
    var canvas = document.getElementById(canvasId);
    if (!canvas) { return; }

    // If there is no data, show a message instead of an empty chart
    var total = values.reduce(function (a, b) { return a + b; }, 0);
    if (values.length === 0 || total === 0) {
        canvas.parentElement.innerHTML = '<div class="chart-empty">No data yet</div>';
        return;
    }

    Chart.defaults.font.family = '"IBM Plex Sans", Arial, sans-serif';

    var options = {
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { display: type === 'doughnut', position: 'bottom', labels: { boxWidth: 12 } } }
    };

    if (type !== 'doughnut') {
        options.scales = {
            x: { ticks: {}, grid: { display: false } },
            y: { beginAtZero: true, ticks: { precision: 0 }, grid: {} }
        };
    }
    if (type === 'doughnut') { options.cutout = '62%'; }

    var dataset = { label: title, data: values, borderWidth: type === 'doughnut' ? 2 : 0 };
    if (type === 'bar') { dataset.borderRadius = 4; }
    if (type === 'line') { dataset.fill = true; dataset.tension = 0.35; dataset.borderWidth = 2; }

    var chart = new Chart(canvas, { type: type, data: { labels: labels, datasets: [dataset] }, options: options });
    styleChart(chart);
    allCharts.push(chart);
}

// When the user switches light / dark mode, give every chart the new colours
document.addEventListener('themechange', function () {
    allCharts.forEach(function (chart) { styleChart(chart); });
});
