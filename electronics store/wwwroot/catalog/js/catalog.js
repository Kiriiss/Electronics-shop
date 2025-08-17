// Функция для загрузки категорий
let apiBase = "Catalog/"
async function loadCategories() {
    try {
        const response = await fetch(`${apiBase}getAllCategory`, { method: 'GET' });
        const data = await response.json();
        const categoriesList = document.getElementById('categories');

        data.categories.$values.forEach(category => {
            const li = document.createElement('li');
            const button = document.createElement('button');
            button.textContent = category.name;
            button.dataset.categoryId = category.id;
            button.addEventListener('click', () => loadProductsByCategory(category.id));
            li.appendChild(button);
            categoriesList.appendChild(li);
        });
    } catch (error) {
        console.error('Ошибка загрузки категорий:', error);
    }
}

async function loadAllProducts() {
    try {
        const response = await fetch(`${apiBase}getAllProduct`, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json'
            }
        });
        const data = await response.json();
        displayProducts(data.$values);
    } catch (error) {
        console.error('Ошибка загрузки продуктов:', error);
    }
}

// Функция для загрузки продуктов по категории
async function loadProductsByCategory(categoryId) {
    try {
        const response = await fetch(`${apiBase}getProductFromCategory`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ Info1: categoryId })
        });
        const data = await response.json();
        displayProducts(data.products);
        setActiveCategory(categoryId);
    } catch (error) {
        console.error('Ошибка загрузки продуктов по категории:', error);
    }
}

// Функция для отображения продуктов
function displayProducts(products) {
    const productsContainer = document.getElementById('products');
    productsContainer.innerHTML = ''; // Очистка

    if (products && products.length > 0) {
        products.forEach(product => {
            const card = document.createElement('div');
            card.classList.add('product-card');
            card.innerHTML = `
                        <h3>${product.productName}</h3>
                        <p>${product.description}</p>
                        <p class="price">Цена: ${product.price} руб.</p>
                        <p class="count">В наличии: ${product.count} шт.</p>
                        <p class="category">Категория: ${product.categoryName}</p>
                    `;
            card.addEventListener('click', () => loadProductDetails(product.productId));
            productsContainer.appendChild(card);
        });
    } else {
        productsContainer.innerHTML = '<p>Нет продуктов в этой категории.</p>';
    }
}

// Функция для загрузки деталей продукта (модальное окно или замена)
async function loadProductDetails(productId) {
    try {
        const response = await fetch(`${apiBase}getProductById`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ Info1: productId })
        });
        const data = await response.json();
        if (data.product) {
            alert(`Детали продукта:\nНазвание: ${data.product.productName}\nОписание: ${data.product.description}\nЦена: ${data.product.Price}\nВ наличии: ${data.product.Count}\nКатегория: ${data.product.CategoryName}`);
            // Здесь можно добавить модальное окно вместо alert для стиля
        }
    } catch (error) {
        console.error('Ошибка загрузки деталей продукта:', error);
    }
}

// Установка активной категории
function setActiveCategory(categoryId) {
    document.querySelectorAll('nav button').forEach(btn => btn.classList.remove('active'));
    const activeBtn = document.querySelector(`button[data-category-id="${categoryId}"]`);
    if (activeBtn) activeBtn.classList.add('active');
}

// Обработчик для "Все категории"
document.getElementById('all-categories').addEventListener('click', () => {
    loadAllProducts();
    setActiveCategory(null); // Снимаем активность с категорий
    document.getElementById('all-categories').classList.add('active');
});

// Инициализация
loadCategories();
loadAllProducts();