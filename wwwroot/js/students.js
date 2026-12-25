(function () {
    'use strict';

    const root = document.getElementById('students-page');
    const apiUrl = root.dataset.apiUrl;
    const pageSize = parseInt(root.dataset.pageSize, 10) || 6;

    const body = document.getElementById('students-body');
    const searchInput = document.getElementById('search-input');
    const sortSelect = document.getElementById('sort-select');
    const sortButtons = document.querySelectorAll('.sort-btn');
    const pagination = document.getElementById('pagination');
    const showingInfo = document.getElementById('showing-info');
    const emptyState = document.getElementById('empty-state');
    const checkAll = document.getElementById('check-all');

    // მდგომარეობა — ფილტრი, დახარისხება და გვერდი
    const state = { filter: '', orderBy: 'birthDate', direction: 'desc', pageNumber: 1 };
    let controller = null;
    let debounceTimer = null;

    const icons = {
        phone: '<svg viewBox="0 0 24 24"><path d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72 12.84 12.84 0 0 0 .7 2.81 2 2 0 0 1-.45 2.11L8.09 9.91a16 16 0 0 0 6 6l1.27-1.27a2 2 0 0 1 2.11-.45 12.84 12.84 0 0 0 2.81.7A2 2 0 0 1 22 16.92z"/></svg>',
        mail: '<svg viewBox="0 0 24 24"><path d="M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z"/><polyline points="22,6 12,13 2,6"/></svg>'
    };

    const dateFormat = new Intl.DateTimeFormat('en-US', { month: 'long', day: 'numeric', year: 'numeric' });

    function esc(value) {
        const d = document.createElement('div');
        d.textContent = value == null ? '' : String(value);
        return d.innerHTML;
    }

    function gradeClass(grade) {
        switch ((grade || '').trim().toUpperCase()) {
            case 'VII A': return 'grade-a';
            case 'VII B': return 'grade-b';
            case 'VII C': return 'grade-c';
            default: return 'grade-b';
        }
    }

    function formatId(id) {
        return '#' + String(id).padStart(9, '0');
    }

    function rowHtml(s) {
        return `
        <tr>
            <td class="col-check"><input type="checkbox" class="row-check" aria-label="Select ${esc(s.fullName)}" /></td>
            <td><div class="name-cell"><span class="avatar"></span><strong>${esc(s.fullName)}</strong></div></td>
            <td class="id-cell">${formatId(s.id)}</td>
            <td class="muted">${esc(dateFormat.format(new Date(s.birthDate)))}</td>
            <td>${esc(s.parentName)}</td>
            <td>${esc(s.city)}</td>
            <td>
                <div class="contact">
                    <a class="contact-btn" href="tel:${esc(s.phoneNumber)}" title="${esc(s.phoneNumber)}">${icons.phone}</a>
                    <a class="contact-btn" href="mailto:${esc(s.email)}" title="${esc(s.email)}">${icons.mail}</a>
                </div>
            </td>
            <td><span class="grade ${gradeClass(s.grade)}">${esc(s.grade)}</span></td>
            <td class="col-action"><button class="dots" type="button" aria-label="Actions">&middot;&middot;&middot;</button></td>
        </tr>`;
    }

    async function load() {
        if (controller) controller.abort(); // წინა გაუქმებული მოთხოვნა
        controller = new AbortController();

        const params = new URLSearchParams({
            filter: state.filter,
            orderBy: state.orderBy,
            direction: state.direction,
            pageNumber: state.pageNumber,
            pageSize: pageSize
        });

        try {
            const res = await fetch(`${apiUrl}?${params}`, { signal: controller.signal });
            if (!res.ok) throw new Error('API error ' + res.status);
            render(await res.json());
        } catch (err) {
            if (err.name === 'AbortError') return;
            console.error(err);
            body.innerHTML = '';
            emptyState.textContent = 'Failed to load data.';
            emptyState.hidden = false;
        }
    }

    function render(data) {
        // თუ ფილტრის შემდეგ მიმდინარე გვერდი აღარ არსებობს
        if (data.items.length === 0 && data.totalCount > 0 && state.pageNumber > 1) {
            state.pageNumber = Math.max(1, data.totalPages);
            return load();
        }

        body.innerHTML = data.items.map(rowHtml).join('');
        emptyState.textContent = 'No students found.';
        emptyState.hidden = data.items.length > 0;
        checkAll.checked = false;

        const from = data.totalCount === 0 ? 0 : (data.pageNumber - 1) * data.pageSize + 1;
        const to = (data.pageNumber - 1) * data.pageSize + data.items.length;
        showingInfo.innerHTML = `Showing <b>${from}-${to}</b> from <b>${data.totalCount}</b> data`;

        renderPagination(data.pageNumber, data.totalPages);
        renderSortIndicators();
    }

    function renderPagination(current, total) {
        if (total <= 1) { pagination.innerHTML = ''; return; }

        // ვაჩვენებთ მაქსიმუმ 3 გვერდის ღილაკს მიმდინარის გარშემო
        let start = Math.max(1, current - 1);
        let end = Math.min(total, start + 2);
        start = Math.max(1, end - 2);

        let html = `<button class="page-btn arrow-btn" data-page="${current - 1}" ${current === 1 ? 'disabled' : ''} aria-label="Previous">&#9664;</button>`;
        for (let p = start; p <= end; p++) {
            html += `<button class="page-btn ${p === current ? 'active' : ''}" data-page="${p}">${p}</button>`;
        }
        html += `<button class="page-btn arrow-btn" data-page="${current + 1}" ${current === total ? 'disabled' : ''} aria-label="Next">&#9654;</button>`;
        pagination.innerHTML = html;
    }

    function renderSortIndicators() {
        sortButtons.forEach(btn => {
            const active = btn.dataset.sort === state.orderBy;
            btn.classList.toggle('active', active);
            btn.querySelector('.arrow').textContent = active ? (state.direction === 'asc' ? '▲' : '▼') : '';
        });

        const key = `${state.orderBy}:${state.direction}`;
        const hasOption = Array.from(sortSelect.options).some(o => o.value === key);
        sortSelect.value = hasOption ? key : '';
    }

    // ძებნა (debounce, რომ ყოველ ასოზე არ გაიგზავნოს მოთხოვნა)
    searchInput.addEventListener('input', () => {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => {
            state.filter = searchInput.value.trim();
            state.pageNumber = 1;
            load();
        }, 300);
    });

    // დახარისხება dropdown-დან
    sortSelect.addEventListener('change', () => {
        if (!sortSelect.value) return;
        const [orderBy, direction] = sortSelect.value.split(':');
        state.orderBy = orderBy;
        state.direction = direction;
        state.pageNumber = 1;
        load();
    });

    // დახარისხება სვეტის სათაურზე დაჭერით (ხელახლა დაჭერა ცვლის მიმართულებას)
    sortButtons.forEach(btn => btn.addEventListener('click', () => {
        const column = btn.dataset.sort;
        if (state.orderBy === column) {
            state.direction = state.direction === 'asc' ? 'desc' : 'asc';
        } else {
            state.orderBy = column;
            state.direction = 'asc';
        }
        state.pageNumber = 1;
        load();
    }));

    // პაგინაცია
    pagination.addEventListener('click', e => {
        const btn = e.target.closest('.page-btn');
        if (!btn || btn.disabled) return;
        state.pageNumber = parseInt(btn.dataset.page, 10);
        load();
    });

    // checkbox-ები
    checkAll.addEventListener('change', () => {
        body.querySelectorAll('.row-check').forEach(c => {
            c.checked = checkAll.checked;
            c.closest('tr').classList.toggle('selected', c.checked);
        });
    });
    body.addEventListener('change', e => {
        if (e.target.classList.contains('row-check')) {
            e.target.closest('tr').classList.toggle('selected', e.target.checked);
        }
    });

    load();
})();
