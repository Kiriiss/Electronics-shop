async function registerUser() {
    const firstName = document.getElementById('firstName').value;
    const vatherName = document.getElementById('vatherName').value;
    const lastName = document.getElementById('lastName').value;
    const phone = document.getElementById('phone').value;
    const email = document.getElementById('email').value;
    const password = document.getElementById('password').value;
    const nonAlphanumericRegex = /[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]+/;
    if (!nonAlphanumericRegex.test(password)) {
        alert('Пароль должен содержать хотя бы один специальный символ (например, !, @, #, $)');
        return;
    }
    if (password.length < 6) {
        alert('Пароль должен содержать минимум 6 символов');
        return;
    }
    if (!/[0-9]/.test(password)) {
        alert('Пароль должен содержать хотя бы одну цифру');
        return;
    }
    if (!/[a-z]/.test(password)) {
        alert('Пароль должен содержать хотя бы одну строчную букву');
        return;
    }
    if (!/[A-Z]/.test(password)) {
        alert('Пароль должен содержать хотя бы одну заглавную букву');
        return;
    }
    try {
        const response = await fetch('Authenticate/register', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json; charset=utf-8' },
            body: JSON.stringify({
                Info1: firstName,
                Info2: vatherName, 
                Info3: lastName,
                Info4: phone,
                Info5: email,
                Info6: password 
            })
        });
        const data = await response.json();
        if (response.ok) {
            alert(data.Message);
            switchToLogin();
        } else {
            alert(data.Message || 'Ошибка регистрации');
        }
    } catch (error) {
        console.error('Ошибка регистрации:', error);
        alert('Ошибка регистрации');
    }
}

function switchToLogin() {
    window.location.href = '/login';
}
