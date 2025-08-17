async function loadMenu() {
    const nav = document.getElementById('get-menu');
    nav.innerHTML = `
        <div class="nav-container">
            <button id="all-categories" class="nav-item active"><a href="/" class="nav-item" id="profile-link" data-nav>Каталог</a></button>

            <button id="all-categories" class="nav-item active"><a href="/profile" class="nav-item" id="profile-link" data-nav>Личный кабинет</a></button>

            <button id="all-categories" class="nav-item active"><a href="/profile" class="nav-item" id="profile-link" data-nav>Корзина</a></button>

            <button id="all-categories" class="nav-item active"><a href="/profile" class="nav-item" id="profile-link" data-nav>Войти</a></button>

            <button id="all-categories" class="nav-item active"><a href="/profile" class="nav-item" id="profile-link" data-nav>Выйти</a></button>

            <button id="all-categories" class="nav-item active"><a href="/admin" class="nav-item" id="profile-link" data-nav>Админка</a></button></button>

        </div>
    `;
}
function loadFooter() {
    const footer = document.getElementById('footer'); // Берем первый элемент коллекции
    if (footer) {
        footer.innerHTML = `
            &copy; 2025 Магазин электроники
        `;
    }
}

loadFooter()
loadMenu()