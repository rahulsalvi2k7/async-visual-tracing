fetch("trace.json")
    .then(r => r.json())
    .then(renderTimeline);

function renderTimeline(nodes) {
    const svg = document.getElementById("canvas");

    const minStart = Math.min(...nodes.map(n => Date.parse(n.start)));
    const maxEnd = Math.max(...nodes.map(n => Date.parse(n.end)));

    const scale = 400 / (maxEnd - minStart);
    let y = 50;

    nodes.forEach(n => {
        const x = 50 + (Date.parse(n.start) - minStart) * scale;
        const width = (Date.parse(n.end) - Date.parse(n.start)) * scale;

        const rect = document.createElementNS(svg.namespaceURI, "rect");
        rect.setAttribute("x", x);
        rect.setAttribute("y", y);
        rect.setAttribute("width", width);
        rect.setAttribute("height", 20);
        rect.setAttribute("fill", n.status === "Failed"?  "#ff0000" : "#00ff00");
        
        const text = document.createElementNS(svg.namespaceURI, "text");
        text.setAttribute("x", x );
        text.setAttribute("y", y + 15);
        text.textContent = `${n.name} (${Math.round(n.durationMs)}ms)`;

        rect.animate(
            [
                { width: "0px" },
                { width: `${width}px` }
            ],
            {
                duration: 800,
                fill: "forwards"
            }
        );

        svg.appendChild(rect);
        svg.appendChild(text);
        y += 25;
    });
}
