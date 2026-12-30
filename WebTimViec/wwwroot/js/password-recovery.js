(() => {
    const form = document.querySelector('[data-recovery-form]');
    if (!form) {
        return;
    }

    const password = form.elements.MatKhau;
    const confirmation = form.elements.XacNhanMatKhau;
    if (password && confirmation) {
        const checkConfirmation = () => {
            confirmation.setCustomValidity(confirmation.value && confirmation.value !== password.value
                ? 'Mật khẩu xác nhận không khớp.' : '');
        };
        password.addEventListener('input', checkConfirmation);
        confirmation.addEventListener('input', checkConfirmation);
    }

    form.querySelectorAll('[data-recovery-toggle]').forEach((button) => {
        const input = document.getElementById(button.getAttribute('aria-controls'));
        button.addEventListener('click', () => {
            const show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            button.textContent = show ? 'Ẩn' : 'Hiện';
            button.setAttribute('aria-pressed', String(show));
            button.setAttribute('aria-label', show ? 'Ẩn mật khẩu' : 'Hiện mật khẩu');
        });
    });
})();
