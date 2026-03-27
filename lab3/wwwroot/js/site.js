function loadGallery(event) {
    const preview = document.getElementById('galleryPreview');
    preview.innerHTML = '';

    const files = event.target.files;
    if (!files || files.length === 0) return;

    Array.from(files).forEach(file => {
        const reader = new FileReader();
        reader.onload = function(e) {
            const wrapper = document.createElement('div');
            wrapper.style.cssText = 'position:relative;cursor:pointer;';

            const img = document.createElement('img');
            img.src = e.target.result;
            img.style.cssText = 'width:120px;height:120px;object-fit:cover;border-radius:10px;border:2px solid #e2e8f0;transition:transform .2s;';
            img.onmouseover = () => img.style.transform = 'scale(1.05)';
            img.onmouseout  = () => img.style.transform = 'scale(1)';

            img.onclick = () => {
                const overlay = document.createElement('div');
                overlay.style.cssText = 'position:fixed;inset:0;background:rgba(0,0,0,0.85);display:flex;align-items:center;justify-content:center;z-index:9999;cursor:zoom-out;';
                const big = document.createElement('img');
                big.src = e.target.result;
                big.style.cssText = 'max-width:90vw;max-height:90vh;border-radius:12px;box-shadow:0 0 40px rgba(0,0,0,0.5);';
                overlay.appendChild(big);
                overlay.onclick = () => document.body.removeChild(overlay);
                document.body.appendChild(overlay);
            };

            wrapper.appendChild(img);
            preview.appendChild(wrapper);
        };
        reader.readAsDataURL(file);
    });
}
function loadCarousel(event) {
    const files = event.target.files;
    if (!files || files.length === 0) return;

    const indicators = document.getElementById('carouselIndicators');
    const inner      = document.getElementById('carouselInner');
    const wrapper    = document.getElementById('carouselWrapper');

    indicators.innerHTML = '';
    inner.innerHTML = '';
    wrapper.style.display = 'block';

    Array.from(files).forEach((file, i) => {
        const reader = new FileReader();
        reader.onload = function(e) {
            // Indicator
            const btn = document.createElement('button');
            btn.type = 'button';
            btn.setAttribute('data-bs-target', '#myCarousel');
            btn.setAttribute('data-bs-slide-to', i);
            if (i === 0) btn.classList.add('active');
            indicators.appendChild(btn);

            // Slide
            const item = document.createElement('div');
            item.className = 'carousel-item' + (i === 0 ? ' active' : '');

            const img = document.createElement('img');
            img.src = e.target.result;
            img.style.cssText = 'width:100%;height:350px;object-fit:cover;';

            item.appendChild(img);
            inner.appendChild(item);
        };
        reader.readAsDataURL(file);
    });
}
