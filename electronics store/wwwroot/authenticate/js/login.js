async function login() {
    const username = document.getElementById('username').value;
    const password = document.getElementById('password').value;

    try {
        const response = await fetch('Authenticate/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json; charset=utf-8' },
            body: JSON.stringify({ Info1: username, Info2: password })
        });
        const data = await response.json();
        if (response.ok) {
            alert(data.Message);
            // Перенаправление на главную страницу или обновление меню
            window.location.href = '/';
        } else {
            alert(data.Message || 'Ошибка авторизации');
        }
    } catch (error) {
        console.error('Ошибка авторизации:', error);
        alert('Ошибка авторизации');
    }
}

function switchToRegister() {
    window.location.href = '/register';
}


