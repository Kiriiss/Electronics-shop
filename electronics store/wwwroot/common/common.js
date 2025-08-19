async function loadMenu() {
    const nav = document.getElementById('get-menu');

    let isLoggedIn = false;
    let isAdmin = false;
    try {
        const response = await fetch('Authenticate/isauth');
        if (response.ok) {
            const data = await response.json();
            isLoggedIn = data.isLoggedIn;
            isAdmin = data.isAdmin; 
        }
    } catch (error) {
        console.error('Ошибка проверки аутентификации:', error);
    }

    let menuHtml = `
        <div class="nav-container">
            <button id="all-categories" class="nav-item active"><a href="/" class="nav-item" data-nav>Каталог</a></button>
    `;

    if (isLoggedIn) {
        menuHtml += `
            <button id="all-categories" class="nav-item active"><a href="/profile" class="nav-item" data-nav>Личный кабинет</a></button>
            <button id="all-categories" class="nav-item active"><a href="/cart" class="nav-item" data-nav>Корзина</a></button> <!-- Предполагаем маршрут для корзины -->
            <button id="all-categories" class="nav-item active"><a href="#" onclick="logout()" class="nav-item" data-nav>Выйти</a></button>
        `;

        if (isAdmin) {
            menuHtml += `
                <button id="all-categories" class="nav-item active"><a href="/admin" class="nav-item" data-nav>Админка</a></button>
            `;
        }
    } else {
        menuHtml += `
            <button id="all-categories" class="nav-item active"><a href="/login" class="nav-item" data-nav>Войти</a></button>
            <button id="all-categories" class="nav-item active"><a href="/register" class="nav-item" data-nav>Регистрация</a></button>
        `;
    }

    menuHtml += `</div>`;

    nav.innerHTML = menuHtml;
}
function loadFooter() {
    const footer = document.getElementById('footer'); 
    if (footer) {
        footer.innerHTML = `
            &copy; 2025 Магазин электроники
        `;
    }
}
async function logout() {
    try {
        const response = await fetch(`Authenticate/logout`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json; charset=UTF-8' },
            credentials: 'include' 
        });
        if (!response.ok) throw new Error(`HTTP error: ${response.status}`);
        const result = await response.json();
        console.log(result.message);
        window.location.href = '/'; 
    } catch (error) {
        console.error('Ошибка выхода:', error);
    }
}
loadFooter()
loadMenu()