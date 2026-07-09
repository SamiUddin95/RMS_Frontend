window.activeOrderWidget = {
    makeDraggable: function (elementId) {
        const el = document.getElementById(elementId);
        if (!el) return;
        if (el.dataset.draggableInit === 'true') return;
        el.dataset.draggableInit = 'true';

        let isDragging = false;
        let wasDragged = false;
        let startX, startY, origX, origY;

        const getPoint = (e) => (e.touches && e.touches.length) ? e.touches[0] : e;

        const isDragHandle = (target) => target.classList.contains('drag-handle') || target.closest('.drag-handle');

        const onDown = (e) => {
            if (!isDragHandle(e.target)) return;
            isDragging = true;
            wasDragged = false;
            const p = getPoint(e);
            startX = p.clientX;
            startY = p.clientY;
            const rect = el.getBoundingClientRect();
            origX = rect.left;
            origY = rect.top;
            el.style.transition = 'none';
            if (e.cancelable) e.preventDefault();
        };

        const onMove = (e) => {
            if (!isDragging) return;
            const p = getPoint(e);
            const dx = p.clientX - startX;
            const dy = p.clientY - startY;
            if (Math.abs(dx) > 4 || Math.abs(dy) > 4) wasDragged = true;

            let newX = origX + dx;
            let newY = origY + dy;
            const maxX = window.innerWidth - el.offsetWidth;
            const maxY = window.innerHeight - el.offsetHeight;
            newX = Math.max(0, Math.min(newX, maxX));
            newY = Math.max(0, Math.min(newY, maxY));

            el.style.left = newX + 'px';
            el.style.top = newY + 'px';
            el.style.right = 'auto';
            el.style.bottom = 'auto';
            if (e.cancelable) e.preventDefault();
        };

        const onUp = () => {
            if (!isDragging) return;
            isDragging = false;
            el.style.transition = '';
            if (el.style.left && el.style.top) {
                localStorage.setItem('activeOrderWidgetPos', JSON.stringify({ left: el.style.left, top: el.style.top }));
            }
            if (wasDragged) {
                el.dataset.dragged = 'true';
                setTimeout(() => { el.dataset.dragged = 'false'; }, 80);
            }
        };

        el.addEventListener('mousedown', onDown);
        el.addEventListener('touchstart', onDown, { passive: false });
        window.addEventListener('mousemove', onMove);
        window.addEventListener('touchmove', onMove, { passive: false });
        window.addEventListener('mouseup', onUp);
        window.addEventListener('touchend', onUp);

        const saved = localStorage.getItem('activeOrderWidgetPos');
        if (saved) {
            try {
                const pos = JSON.parse(saved);
                if (pos.left && pos.top) {
                    el.style.left = pos.left;
                    el.style.top = pos.top;
                    el.style.right = 'auto';
                    el.style.bottom = 'auto';
                }
            } catch (e) { }
        }
    },
    wasDragged: function (elementId) {
        const el = document.getElementById(elementId);
        return !!(el && el.dataset.dragged === 'true');
    }
};

window.localStorageHelper = {
    getItem: (key) => localStorage.getItem(key),
    setItem: (key, value) => localStorage.setItem(key, value),
    removeItem: (key) => localStorage.removeItem(key)
};

// Download file function for PDF exports
window.downloadFile = function(fileName, bytes) {
    const blob = new Blob([bytes], { type: 'application/pdf' });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(link.href);
};
