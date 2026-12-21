(() => {
    const form = document.querySelector('[data-register-form]');
    if (!form) {
        return;
    }

    const names = ['HoTen', 'TenDangNhap', 'Email', 'MatKhau', 'XacNhanMatKhau', 'DongYDieuKhoan'];
    // MVC also renders a hidden input for the checkbox; select the visible control.
    const fields = names.map((name) => form.querySelector('[name="' + name + '"]:not([type="hidden"])'));
    const password = form.elements.MatKhau;
    const confirmation = form.elements.XacNhanMatKhau;
    const summary = form.querySelector('.validation-summary');

    function validate(field) {
        const value = field.type === 'password' || field.autocomplete === 'new-password'
            ? field.value : field.value.trim();
        let message = '';
        if (field.type === 'checkbox') {
            message = field.checked ? '' : 'Bạn cần đồng ý với điều khoản sử dụng.';
        } else if (!value) {
            message = field.getAttribute('data-val-required') || 'Vui lòng điền thông tin này.';
        } else if (field.name === 'TenDangNhap' && (value.length < 3 || value.length > 50)) {
            message = 'Tên đăng nhập từ 3 đến 50 ký tự.';
        } else if (field.name === 'Email' && (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value) || value.length > 150)) {
            message = 'Email chưa đúng định dạng hoặc vượt quá 150 ký tự.';
        } else if (field.name === 'MatKhau' && (value.length < 6 || value.length > 100)) {
            message = 'Mật khẩu cần có từ 6 đến 100 ký tự.';
        } else if (field.name === 'XacNhanMatKhau' && value !== password.value) {
            message = 'Mật khẩu xác nhận không khớp.';
        }

        document.getElementById(field.getAttribute('aria-describedby')).textContent = message;
        field.classList.toggle('input-validation-error', Boolean(message));
        field.setAttribute('aria-invalid', String(Boolean(message)));
        return !message;
    }

    fields.forEach((field) => {
        if (field.classList.contains('input-validation-error')) {
            field.setAttribute('aria-invalid', 'true');
        }
        field.addEventListener('blur', () => validate(field));
        field.addEventListener(field.type === 'checkbox' ? 'change' : 'input', () => {
            summary.hidden = true;
            if (field.getAttribute('aria-invalid') === 'true' || field.type === 'checkbox') {
                validate(field);
            }
            if (field === password && confirmation.value) {
                validate(confirmation);
            }
        });
    });

    form.addEventListener('submit', (event) => {
        const results = fields.map(validate);
        const invalid = results.indexOf(false);
        if (invalid !== -1) {
            event.preventDefault();
            fields[invalid].focus();
        }
    });

    form.querySelectorAll('[data-password-toggle]').forEach((toggle) => {
        const input = document.getElementById(toggle.getAttribute('aria-controls'));
        toggle.addEventListener('click', () => {
            const show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            toggle.setAttribute('aria-pressed', String(show));
            toggle.setAttribute('aria-label', show ? 'Ẩn mật khẩu' : 'Hiện mật khẩu');
            toggle.querySelector('[data-password-show]').hidden = show;
            toggle.querySelector('[data-password-hide]').hidden = !show;
        });
    });
})();
