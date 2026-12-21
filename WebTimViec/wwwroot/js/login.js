(() => {
    const form = document.querySelector('[data-login-form]');
    if (!form) {
        return;
    }

    const identifier = form.elements.Identifier;
    const password = form.elements.MatKhau;
    const fields = [identifier, password];
    const toggle = form.querySelector('[data-password-toggle]');
    const summary = form.querySelector('.validation-summary');
    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    function validate(field) {
        let message = '';
        if (field === identifier) {
            const value = identifier.value.trim();
            if (!value) {
                message = 'Vui lòng nhập email hoặc tên đăng nhập.';
            } else if (value.includes('@') && !emailPattern.test(value)) {
                message = 'Email chưa đúng định dạng. Ví dụ: tenban@gmail.com.';
            }
        } else if (!password.value) {
            message = 'Vui lòng nhập mật khẩu.';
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
        field.addEventListener('input', () => {
            summary.hidden = true;
            if (field.getAttribute('aria-invalid') === 'true') {
                validate(field);
            }
        });
    });

    form.addEventListener('submit', (event) => {
        const validFields = fields.map(validate);
        const firstInvalid = validFields.indexOf(false);
        if (firstInvalid !== -1) {
            event.preventDefault();
            fields[firstInvalid].focus();
        }
    });

    toggle.addEventListener('click', () => {
        const showPassword = password.type === 'password';
        password.type = showPassword ? 'text' : 'password';
        toggle.setAttribute('aria-pressed', String(showPassword));
        toggle.setAttribute('aria-label', showPassword ? 'Ẩn mật khẩu' : 'Hiện mật khẩu');
        toggle.querySelector('[data-password-show]').hidden = showPassword;
        toggle.querySelector('[data-password-hide]').hidden = !showPassword;
    });
})();
