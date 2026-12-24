const form = document.querySelector('[data-catalog-search]');
const results = document.querySelector('[data-catalog-results]');
const count = document.querySelector('[data-catalog-count]');
const keyword = form.elements.tuKhoa;
const status = form.elements.trangThai;
let timer;
let currentRequest;

function scheduleSearch(delay) {
    clearTimeout(timer);
    currentRequest?.abort();
    timer = setTimeout(loadCatalog, delay);
}

async function loadCatalog() {
    const request = new AbortController();
    currentRequest = request;
    const url = new URL(form.action);
    if (keyword.value.trim()) {
        url.searchParams.set('tuKhoa', keyword.value.trim());
    }
    if (status.value) {
        url.searchParams.set('trangThai', status.value);
    }

    const requestUrl = new URL(url);
    requestUrl.searchParams.set('ketQua', 'true');
    try {
        const response = await fetch(requestUrl, { signal: request.signal });
        if (!response.ok || response.redirected) {
            throw new Error('Could not load results');
        }

        const html = await response.text();
        if (request.signal.aborted) {
            return;
        }

        results.innerHTML = html;
        count.textContent = `${results.querySelectorAll('[data-catalog-row]').length} ${form.dataset.catalogSearch}`;
        history.replaceState(history.state, '', url);
    } catch {
        if (!request.signal.aborted) {
            count.textContent = 'Chưa tải được kết quả. Bấm Tìm kiếm để thử lại.';
        }
    }
}

keyword.addEventListener('input', (event) => {
    if (!event.isComposing) {
        scheduleSearch(220);
    }
});
keyword.addEventListener('compositionend', () => scheduleSearch(220));
status.addEventListener('change', () => scheduleSearch(0));
form.addEventListener('submit', (event) => {
    event.preventDefault();
    scheduleSearch(0);
});
form.querySelector('[data-catalog-reset]').addEventListener('click', (event) => {
    if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) {
        return;
    }

    event.preventDefault();
    keyword.value = '';
    status.value = '';
    scheduleSearch(0);
});
