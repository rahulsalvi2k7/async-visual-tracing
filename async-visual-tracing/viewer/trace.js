let allNodes = [];

fetch("trace.json")
    .then(r => r.json())
    .then(nodes => {
        allNodes = nodes;
        render(nodes);
    });

document.getElementById("statusFilter").onchange = applyFilters;
document.getElementById("durationFilter").oninput = applyFilters;

function applyFilters() {
    const status = document.getElementById("statusFilter").value;
    const minDuration = parseFloat(
        document.getElementById("durationFilter").value || 0
    );

    const filtered = allNodes.filter(n =>
        (status === "all" || n.status === status) &&
        n.durationMs >= minDuration
    );

    render(filtered);
}

function render(nodes) {
    const svg = document.getElementById("canvas");
    svg.innerHTML = "";

    const byParent = {};
    nodes.forEach(n => {
        const key = n.parentId || "root";
        (byParent[key] ??= []).push(n);
    });

    let y = 0;

    function draw(parentId, x) {
        (byParent[parentId] || []).forEach(n => {
            const g = document.createElementNS("http://www.w3.org/2000/svg", "g");

            const rect = document.createElementNS(svg.namespaceURI, "rect");
            rect.setAttribute("x", x);
            rect.setAttribute("y", y);
            rect.setAttribute("width", 160);
            rect.setAttribute("height", 30);
            rect.setAttribute(
                "class",
                `node ${n.status === "Failed" ? "failed" : ""}`
            );

            const text = document.createElementNS(svg.namespaceURI, "text");
            text.setAttribute("x", x + 10);
            text.setAttribute("y", y + 20);
            text.textContent = `${n.name} (${Math.round(n.durationMs)}ms)`;

            g.appendChild(rect);
            g.appendChild(text);
            svg.appendChild(g);

            const currentY = y;
            y += 50;
            draw(n.id, x + 100);
        });
    }

    draw("root", 20);
}
