document.addEventListener('DOMContentLoaded', () => {
    let modal;
    let pendingAction;
    let previousFocus;
    const approvedForms = new WeakSet();
    let submittedForms = new WeakSet();

    const openModal = options => {
        if (!modal) {
            modal = document.createElement('dialog');
            modal.className = 'app-modal';
            modal.setAttribute('aria-labelledby', 'app-modal-title');
            modal.setAttribute('aria-describedby', 'app-modal-message');
            modal.innerHTML = '<button class="app-modal-close" type="button" aria-label="Đóng thông báo">×</button>' +
                '<span class="app-modal-icon" aria-hidden="true">' +
                '<svg viewBox="0 0 24 24">' +
                '<circle cx="12" cy="12" r="9"/>' +
                '<path d="M12 7v6m0 4h.01"/>' +
                '</svg>' +
                '</span>' +
                '<h2 id="app-modal-title">' +
                '</h2>' +
                '<p id="app-modal-message">' +
                '</p>' +
                '<div class="app-modal-actions">' +
                '<button class="app-modal-cancel" type="button">Hủy</button>' +
                '<button class="app-modal-accept" type="button">Xác nhận</button>' +
                '</div>';
            document.body.append(modal);
            modal.querySelector('.app-modal-close').addEventListener('click', () => modal.close());
            modal.querySelector('.app-modal-cancel').addEventListener('click', () => modal.close());
            modal.addEventListener('close', () => {
                if (modal.open) {
                    return;
                }
                pendingAction = null;
                document.body.classList.remove('app-modal-open');
                if (previousFocus?.isConnected) {
                    previousFocus.focus({ preventScroll: true });
                }
            });
            modal.querySelector('.app-modal-accept').addEventListener('click', () => {
                const action = pendingAction;
                if (!action) {
                    return;
                }
                pendingAction = null;
                modal.querySelector('.app-modal-accept').disabled = true;
                modal.close();
                if (!action.form) {
                    return;
                }
                const form = action.form;
                if (!form.isConnected || form.closest('[aria-busy="true"]') ||
                    (action.submitter && (!action.submitter.isConnected || action.submitter.form !== form))) {
                    openModal({
                        title: 'Danh sách đã thay đổi',
                        message: 'Vui lòng chọn lại thao tác trên danh sách hiện tại.',
                        label: 'Đã hiểu',
                        notice: true
                    });
                    return;
                }
                approvedForms.add(form);
                try {
                    form.requestSubmit(action.submitter || undefined);
                } finally {
                    approvedForms.delete(form);
                }
            });
        }
        if (modal.open) {
            return;
        }
        previousFocus = document.activeElement;
        pendingAction = options;
        modal.className = 'app-modal is-' + (options.tone || 'info');
        modal.querySelector('#app-modal-title').textContent = options.title;
        modal.querySelector('#app-modal-message').textContent = options.message;
        const accept = modal.querySelector('.app-modal-accept');
        const cancel = modal.querySelector('.app-modal-cancel');
        accept.textContent = options.label;
        accept.disabled = false;
        cancel.hidden = Boolean(options.notice);
        document.body.classList.add('app-modal-open');
        modal.showModal();
        (options.notice ? accept : cancel).focus();
    };

    document.addEventListener('submit', event => {
        const form = event.target;
        if (event.defaultPrevented || !(form instanceof HTMLFormElement)) {
            return;
        }
        if (submittedForms.has(form)) {
            event.preventDefault();
            return;
        }
        if (approvedForms.has(form)) {
            submittedForms.add(form);
            return;
        }
        if (form.hasAttribute('data-blocked-catalog-delete')) {
            event.preventDefault();
            const template = document.querySelector('[data-catalog-delete-notice]');
            const content = template?.content.cloneNode(true);
            const name = form.dataset.blockedCatalogDelete;
            const item = content?.querySelector('[data-blocked-catalog-name]');
            if (item) {
                item.textContent = name;
            }
            openModal({
                title: content?.querySelector('h2')?.textContent || 'Chưa thể xóa',
                message: content?.querySelector('p')?.textContent.trim() || ('“' + name + '” đang được sử dụng. Bạn có thể ẩn mục này.'),
                label: 'Đã hiểu', notice: true
            });
            return;
        }
        const message = form.dataset.confirmMessage;
        if (!message) {
            return;
        }
        const condition = form.dataset.confirmWhen;
        if (condition && form.elements.namedItem(condition)?.value !== 'true') {
            return;
        }
        event.preventDefault();
        if (!form.reportValidity()) {
            return;
        }
        const isDelete = /\/Delete[^/]*(?:\/|$)/i.test(new URL(form.action).pathname);
        const label = event.submitter?.textContent.trim() || 'Xác nhận';
        openModal({
            form, submitter: event.submitter,
            title: form.dataset.confirmTitle || (isDelete ? 'Xác nhận xóa' : label + ' tài khoản'),
            message, label, tone: isDelete ? 'danger' : (condition ? 'info' : 'warning')
        });
    });
    window.addEventListener('pageshow', () => {
        submittedForms = new WeakSet();
    });

    document.querySelectorAll('[data-group-photo]').forEach(photo => {
        const showIcon = () => {
            photo.hidden = true;
            photo.closest('.category-card').querySelector('.category-icon').hidden = false;
        };
        photo.addEventListener('error', showIcon);
        if (photo.complete && photo.naturalWidth === 0) {
            showIcon();
        }
    });

    document.querySelectorAll('[data-admin-live-search]').forEach(searchForm => {
        const key = searchForm.dataset.adminLiveSearch;
        const resultsSelector = `[data-admin-live-results="${key}"]`;
        const descriptionSelector = `[data-admin-live-description="${key}"]`;
        const results = document.querySelector(resultsSelector);
        if (!results) {
            return;
        }
        const keywordField = searchForm.dataset.liveKeyword;
        const input = searchForm.elements[keywordField];
        const filters = [...searchForm.querySelectorAll('select[name]')];
        const description = document.querySelector(descriptionSelector);
        const status = document.querySelector(`[data-admin-live-status="${key}"]`);
        let timer;
        let currentRequest;
        let sequence = 0;
        let composing = false;

        const cancelPending = () => {
            clearTimeout(timer);
            currentRequest?.abort();
            sequence++;
        };
        const busy = value => results.setAttribute('aria-busy', String(value));
        const searchUrl = () => {
            const url = new URL(searchForm.action);
            url.searchParams.delete(searchForm.dataset.livePage);
            url.searchParams.delete('maNguoiDung');
            new FormData(searchForm).forEach((value, name) => {
                url.searchParams.delete(name);
                if (typeof value === 'string' && value.trim()) {
                    url.searchParams.set(name, value.trim());
                }
            });
            return url;
        };
        const load = async (url, version) => {
            const request = new AbortController();
            currentRequest = request;
            try {
                const response = await fetch(url, {
                    method: 'GET',
                    credentials: 'same-origin',
                    cache: 'no-store',
                    signal: request.signal
                });
                if (!response.ok || response.redirected) {
                    throw new Error('Could not load search results');
                }
                const html = await response.text();
                if (request.signal.aborted || version !== sequence) {
                    return;
                }
                const page = new DOMParser().parseFromString(html, 'text/html');
                const nextResults = page.querySelector(resultsSelector);
                const nextDescription = page.querySelector(descriptionSelector);
                if (!nextResults || (description && !nextDescription)) {
                    throw new Error('Missing search results');
                }
                results.innerHTML = nextResults.innerHTML;
                results.dataset.resultCount = nextResults.dataset.resultCount;
                if (description) {
                    description.textContent = nextDescription.textContent;
                }
                status.textContent = nextDescription
                    ? (Number(nextResults.dataset.resultCount) === 0 ? searchForm.dataset.liveEmptyMessage : nextDescription.textContent)
                    : '';
                history.replaceState(history.state, '', url);
            } catch {
                if (!request.signal.aborted && version === sequence) {
                    status.textContent = 'Chưa tải được kết quả. Nhấn nút tìm kiếm để thử lại.';
                }
            } finally {
                if (version === sequence) {
                    busy(false);
                    currentRequest = null;
                }
            }
        };
        const schedule = (delay = 250, url = searchUrl()) => {
            cancelPending();
            busy(true);
            status.textContent = `Đang tìm ${searchForm.dataset.liveSubject}…`;
            const version = sequence;
            timer = setTimeout(() => load(url, version), delay);
        };
        input.addEventListener('compositionstart', () => {
            composing = true;
            cancelPending();
            busy(true);
            status.textContent = 'Đang nhập từ khóa…';
        });
        input.addEventListener('compositionend', () => {
            composing = false; schedule();
        });
        input.addEventListener('input', event => {
            if (!composing && !event.isComposing) {
                schedule();
            }
        });
        filters.forEach(filter => filter.addEventListener('change', () => schedule(0)));
        searchForm.addEventListener('submit', event => {
            event.preventDefault();
            if (!composing) {
                schedule(0);
            }
        });
        const handleResultLink = event => {
            if (results.contains(event.target) && results.getAttribute('aria-busy') === 'true') {
                event.preventDefault();
                event.stopImmediatePropagation();
                return;
            }
            const link = event.target.closest('.dashboard-resume-pagination a, [data-resume-reset], [data-admin-live-page], [data-admin-live-reset]');
            if (!link || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) {
                return;
            }
            event.preventDefault();
            const url = new URL(link.href);
            input.value = url.searchParams.get(keywordField) || '';
            filters.forEach(filter => {
                filter.value = url.searchParams.get(filter.name) || '';
            });
            schedule(0, url);
            if (link.matches('[data-resume-reset], [data-admin-live-reset]')) {
                input.focus();
            }
        };
        results.addEventListener('click', handleResultLink, true);
        searchForm.addEventListener('click', handleResultLink, true);
        results.addEventListener('submit', event => {
            if (results.getAttribute('aria-busy') === 'true') {
                event.preventDefault();
                event.stopImmediatePropagation();
                return;
            }
            const jump = event.target.closest('form[data-admin-live-jump]');
            if (!jump) {
                return;
            }
            event.preventDefault();
            if (!jump.reportValidity()) {
                return;
            }
            const url = new URL(jump.action);
            new FormData(jump).forEach((value, name) => {
                url.searchParams.delete(name);
                if (typeof value === 'string' && value.trim()) {
                    url.searchParams.set(name, value.trim());
                }
            });
            schedule(0, url);
        }, true);
    });

    document.querySelectorAll('[data-resume-editor]').forEach((form) => {
        const salary = form.querySelector('[data-salary-input]');
        if (salary) {
            const salaryError = form.querySelector('#resume-salary-error');
            const formatSalary = () => {
                const raw = salary.value;
                const caret = salary.selectionStart ?? raw.length;
                const digitsBeforeCaret = raw.slice(0, caret).replace(/\D/g, '').length;
                const validCharacters = /^[0-9.]*$/.test(raw);
                const digits = raw.replace(/\./g, '').replace(/^0+(?=\d)/, '');
                const message = !validCharacters ? 'Chỉ nhập số tiền nguyên, không âm.'
                    : digits.length > 18 ? 'Mức lương tối đa 18 chữ số.' : '';
                salary.setCustomValidity(message);
                salaryError.textContent = message;
                if (!validCharacters) {
                    return;
                }
                const formatted = digits.replace(/\B(?=(\d{3})+(?!\d))/g, '.');
                salary.value = formatted;
                let position = 0;
                let seen = 0;
                while (position < formatted.length && seen < digitsBeforeCaret) {
                    if (/\d/.test(formatted[position])) {
                        seen++;
                    }
                    position++;
                }
                if (document.activeElement === salary) {
                    salary.setSelectionRange(position, position);
                }
            };
            salary.addEventListener('input', formatSalary);
            salary.addEventListener('paste', (event) => {
                const pasted = event.clipboardData?.getData('text').trim();
                if (!pasted) {
                    return;
                }
                event.preventDefault();
                if (!/^(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+)$/.test(pasted)) {
                    salaryError.textContent = 'Dán số tiền nguyên, ví dụ 100000 hoặc 100.000.';
                    return;
                }
                salary.setRangeText(pasted, salary.selectionStart, salary.selectionEnd, 'end');
                formatSalary();
            });
            salary.addEventListener('beforeinput', (event) => {
                const caret = salary.selectionStart;
                if (caret !== salary.selectionEnd) {
                    return;
                }
                if (event.inputType === 'deleteContentBackward' && salary.value[caret - 1] === '.') {
                    salary.setSelectionRange(caret - 1, caret - 1);
                } else if (event.inputType === 'deleteContentForward' && salary.value[caret] === '.') {
                    salary.setSelectionRange(caret + 1, caret + 1);
                }
            });
            if (/^[0-9]*$/.test(salary.value)) {
                formatSalary();
            }
        }

        form.addEventListener('invalid', (event) => {
            if (event.target.matches('[data-skill-years]')) {
                event.target.closest('details').open = true;
            }
        }, true);

        const select = form.querySelector('[data-province-select], [data-skill-select], [data-certificate-select]');
        if (!select) {
            return;
        }
        const isSkill = select.hasAttribute('data-skill-select');
        const isCertificate = select.hasAttribute('data-certificate-select');
        const isCatalogChoice = isSkill || isCertificate;
        const subject = isCertificate ? 'chứng chỉ' : isSkill ? 'kỹ năng' : 'tỉnh, thành';
        const error = form.querySelector('[data-choice-error], [data-location-error]') || form.querySelector('#resume-location-error');
        const options = [...select.options].filter(option => option.value && !option.hasAttribute('data-legacy-location'));
        const labelOf = option => isCatalogChoice ? option.textContent.trim() : option.value;
        const fold = value => value.normalize('NFD').replace(/\p{M}/gu, '').replace(/[đĐ]/g, 'd').toLowerCase().trim().replace(/\s+/g, ' ');
        const nameOnly = value => isCatalogChoice ? fold(value) : fold(value).replace(/^thanh pho /, '');
        const id = select.id;
        const wrapper = document.createElement('div');
        wrapper.className = 'province-picker';
        const input = document.createElement('input');
        input.type = 'text';
        input.id = id;
        input.placeholder = `Gõ để tìm ${subject}`;
        input.required = select.required;
        input.autocomplete = 'off';
        input.spellcheck = false;
        input.setAttribute('role', 'combobox');
        input.setAttribute('aria-autocomplete', 'list');
        input.setAttribute('aria-expanded', 'false');
        input.setAttribute('aria-controls', `${id}-suggestions`);
        input.setAttribute('aria-describedby', select.getAttribute('aria-describedby'));
        input.value = select.value ? labelOf(select.selectedOptions[0]) : '';
        const toggle = document.createElement('button');
        toggle.type = 'button';
        toggle.className = 'province-toggle';
        toggle.innerHTML = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m6 9 6 6 6-6" /></svg>';
        toggle.setAttribute('aria-label', `Mở danh sách ${subject}`);
        toggle.setAttribute('aria-expanded', 'false');
        toggle.setAttribute('aria-controls', `${id}-suggestions`);
        const list = document.createElement('div');
        list.id = `${id}-suggestions`;
        list.className = 'province-options';
        list.setAttribute('role', 'listbox');
        list.setAttribute('aria-label', `Danh sách ${subject}`);
        list.hidden = true;
        const status = document.createElement('span');
        status.className = 'province-status';
        status.setAttribute('role', 'status');
        let matches = [];
        let active = -1;
        let composing = false;
        const close = () => {
            list.hidden = true;
            input.setAttribute('aria-expanded', 'false');
            toggle.setAttribute('aria-expanded', 'false');
            toggle.setAttribute('aria-label', `Mở danh sách ${subject}`);
            input.removeAttribute('aria-activedescendant');
            active = -1;
        };
        const validateLocation = (showError = false) => {
            const invalid = (input.required || Boolean(input.value.trim())) && !options.some(option => option.value === select.value);
            const message = invalid ? `Hãy chọn ${subject} trong danh sách gợi ý.` : '';
            input.setCustomValidity(message);
            input.setAttribute('aria-invalid', String(invalid && (showError || Boolean(error.textContent))));
            if (showError || !invalid) {
                error.textContent = message;
            }
        };
        const choose = (option) => {
            select.value = option.value;
            input.value = labelOf(option);
            select.dispatchEvent(new Event('change', { bubbles: true }));
            validateLocation();
            close();
        };
        const highlight = (index) => {
            active = index;
            [...list.children].forEach((item, i) => {
                item.classList.toggle('is-active', i === active);
                item.setAttribute('aria-selected', String(i === active));
            });
            if (active >= 0) {
                const item = list.children[active];
                input.setAttribute('aria-activedescendant', item.id);
                item.scrollIntoView({ block: 'nearest' });
            }
        };
        const render = (query = input.value) => {
            const key = nameOnly(query);
            matches = options.filter(option => nameOnly(labelOf(option)).includes(key)
                || (!isCatalogChoice && key === 'thanh pho' && fold(option.value).startsWith('thanh pho '))
                || (!isCatalogChoice && nameOnly(option.value) === 'ho chi minh' && ['hcm', 'tphcm', 'tp hcm'].includes(key)));
            list.replaceChildren();
            active = -1;
            input.removeAttribute('aria-activedescendant');
            matches.forEach((option, index) => {
                const item = document.createElement('div');
                item.id = `${id}-option-${index}`;
                item.className = 'province-option';
                item.setAttribute('role', 'option');
                item.setAttribute('aria-selected', String(option.value === select.value));
                item.textContent = option.textContent;
                item.addEventListener('click', () => {
                    choose(option); input.focus(); close();
                });
                list.append(item);
            });
            if (!matches.length) {
                const empty = document.createElement('p');
                empty.className = 'province-empty';
                empty.textContent = `Không tìm thấy ${subject} phù hợp.`;
                list.append(empty);
            }
            list.hidden = false;
            input.setAttribute('aria-expanded', 'true');
            toggle.setAttribute('aria-expanded', 'true');
            toggle.setAttribute('aria-label', `Đóng danh sách ${subject}`);
            status.textContent = `${matches.length} ${subject} phù hợp`;
        };
        input.addEventListener('focus', () => render(select.value ? '' : input.value));
        input.addEventListener('compositionstart', () => {
            composing = true;
        });
        input.addEventListener('compositionend', () => {
            composing = false; select.value = ''; error.textContent = ''; render(); validateLocation();
        });
        input.addEventListener('input', () => {
            select.value = '';
            error.textContent = '';
            if (!composing) {
                render();
            }
            validateLocation();
        });
        input.addEventListener('keydown', (event) => {
            if (composing || event.isComposing) {
                return;
            }
            if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
                event.preventDefault();
                if (list.hidden) {
                    render(select.value ? '' : input.value);
                }
                if (matches.length) {
                    highlight((active + (event.key === 'ArrowDown' ? 1 : (active < 0 ? 0 : -1)) + matches.length) % matches.length);
                }
            } else if (event.key === 'Enter' && !list.hidden && active >= 0) {
                event.preventDefault();
                choose(matches[active]);
            } else if (event.key === 'Escape') {
                event.preventDefault();
                close();
            }
        });
        input.addEventListener('blur', () => {
            const exact = options.find(option => nameOnly(labelOf(option)) === nameOnly(input.value));
            if (exact) {
                choose(exact);
            }
            else if (!input.value.trim()) {
                select.value = '';
            }
            validateLocation(true);
            close();
        });
        list.addEventListener('mousedown', event => event.preventDefault());
        toggle.addEventListener('mousedown', event => event.preventDefault());
        toggle.addEventListener('click', () => {
            const wasOpen = !list.hidden;
            input.focus();
            if (wasOpen) {
                close();
            } else render(select.value ? '' : input.value);
        });
        form.addEventListener('submit', () => validateLocation(true));
        select.id = `${id}-value`;
        select.required = false;
        select.hidden = true;
        select.before(wrapper);
        wrapper.append(input, toggle, list, status);
        validateLocation(Boolean(select.selectedOptions[0]?.hasAttribute('data-legacy-location')));
    });

    const industryForm = document.querySelector('[data-industry-form]');
    if (industryForm) {
        const cards = [...industryForm.querySelectorAll('.industry-option')];
        const search = industryForm.querySelector('[data-industry-search]');
        const group = industryForm.querySelector('[data-industry-group]');
        const fold = value => value.normalize('NFD').replace(/\p{M}/gu, '').replace(/[đĐ]/g, 'd').toLowerCase().trim().replace(/\s+/g, ' ');
        const searchableCards = cards.map(card => ({
            card,
            text: fold(`${card.dataset.industryName} ${card.dataset.industryCategory}`)
        }));
        const filter = () => {
            const keyword = fold(search.value);
            let visible = 0;
            searchableCards.forEach(({ card, text }) => {
                card.hidden = !text.includes(keyword) || (group.value !== '' && card.dataset.industryCategory !== group.value);
                if (!card.hidden) {
                    visible++;
                }
            });
            industryForm.querySelector('[data-industry-results]').textContent = `Hiển thị ${visible} / ${cards.length} ngành nghề`;
            industryForm.querySelector('[data-industry-empty]').hidden = visible > 0 || cards.length === 0;
        };
        const updateSelected = () => {
            const count = cards.filter(card => card.querySelector('input[type="checkbox"]').checked).length;
            industryForm.querySelector('[data-industry-selected]').textContent = `Đã chọn ${count} ngành nghề`;
        };
        search.addEventListener('input', filter);
        group.addEventListener('change', filter);
        industryForm.addEventListener('change', updateSelected);
        industryForm.querySelector('[data-industry-reset]').addEventListener('click', () => {
            search.value = '';
            group.value = '';
            filter();
            search.focus();
        });
        industryForm.querySelector('[data-industry-toolbar]').hidden = cards.length === 0;
        filter();
        updateSelected();
    }

    const photoPicker = document.querySelector('.profile-photo-picker');
    if (photoPicker) {
        const photoInput = photoPicker.querySelector('input[type="file"]');
        const photoPreview = photoPicker.querySelector('.profile-photo-preview');
        const photoStatus = document.querySelector('[data-avatar-status]');
        const savedPhoto = photoPreview.getAttribute('src');
        let previewUrl;

        photoInput.addEventListener('change', () => {
            if (previewUrl) {
                URL.revokeObjectURL(previewUrl);
                previewUrl = undefined;
            }

            const file = photoInput.files[0];
            const acceptedTypes = ['image/png', 'image/jpeg', 'image/webp'];
            if (file && file.size <= 2 * 1024 * 1024 && acceptedTypes.includes(file.type)) {
                previewUrl = URL.createObjectURL(file);
                photoStatus.textContent = 'Ảnh mới sẽ được cập nhật khi bạn bấm Lưu thông tin.';
            } else if (file) {
                photoInput.value = '';
                photoStatus.textContent = 'Chọn ảnh PNG, JPEG hoặc WebP tối đa 2 MB.';
            }

            const photoUrl = previewUrl || savedPhoto;
            photoPreview.hidden = !photoUrl;
            if (photoUrl) {
                photoPreview.src = photoUrl;
            } else {
                photoPreview.removeAttribute('src');
            }

            photoStatus.hidden = !file;
        });
    }

    const profileMenu = document.querySelector('.profile-menu');
    const profileTrigger = profileMenu?.querySelector('.profile-trigger');
    const profileDropdown = profileMenu?.querySelector('.profile-dropdown');

    if (profileTrigger && profileDropdown) {
        let openedByHover = false;

        profileTrigger.addEventListener('pointerenter', (event) => {
            if (event.pointerType === 'mouse' && !profileMenu.open) {
                profileMenu.open = true;
                openedByHover = true;
            }
        });

        profileMenu.addEventListener('pointerleave', (event) => {
            if (event.pointerType !== 'mouse' || !openedByHover) {
                return;
            }

            if (!profileDropdown.contains(document.activeElement)) {
                profileMenu.open = false;
            }

            openedByHover = false;
        });

        profileTrigger.addEventListener('click', () => {
            openedByHover = false;
        });

        profileMenu.addEventListener('keydown', (event) => {
            if (event.key === 'Escape' && profileMenu.open) {
                profileMenu.open = false;
                openedByHover = false;
                profileTrigger.focus();
            }
        });
    }

    const toggle = document.querySelector('.menu-toggle');
    const nav = document.querySelector('.main-nav');
    const actions = document.querySelector('.nav-actions');
    if (!toggle) {
        return;
    }
    toggle.addEventListener('click', () => {
        const open = nav.classList.toggle('open');
        actions.classList.toggle('open', open);
        toggle.setAttribute('aria-expanded', open.toString());
    });
});
