//import { loadAllProducts } from "././catalog/js/catalog.js"


async function loadAllProducts() {
    try {
        const response = await fetch(`Catalog/getAllProduct`, {
            method: 'GET',
            headers: { 'Content-Type': 'application/json' }
        });

        if (!response.ok) {
            throw new Error(`Failed to fetch products: ${response.status}`);
        }

        const products = await response.json();
        const productValues = document.getElementsByClassName('product-values')[0];
        const productList = products.$values || products;

        if (!productValues) {
            console.error("Элемент с классом 'product-values' не найден");
            return;
        }
        if (productValues && productValues.textContent.trim()) {
            productValues.innerText = ""
            productValues.innerHTML = ""
        } else {
            productValues.innerHTML = '';
            productList.forEach(product => {
                const option = document.createElement('div');
                option.value = product.productId;
                option.className = 'select-product';
                option.textContent = product.productName;
                option.onclick = () => {
                    setValueProduct(product.productId, product.productName);
                    productValues.parentElement.classList.remove('active');
                };
                productValues.appendChild(option);
            });
        }
    } catch (error) {
        console.error('Ошибка загрузки продуктов:', error);
    }
}

function showPanel(panelId) {
    document.querySelectorAll('.panel').forEach(p => p.classList.add('hidden'));
    document.getElementById(panelId).classList.remove('hidden');
}
async function setValueProduct(id, name) {
    var valueProduct = document.getElementById("value-product")
    valueProduct.setAttribute("value", id)
    var changeProduct = document.querySelector(".change-product")
    changeProduct.innerText = name

}
async function setValueCategory(id, name) {
    var valueCategory = document.getElementById("value-category")
    valueCategory.setAttribute("value", id)
    var changeCategory = document.querySelector(".change-category")
    changeCategory.innerText = name

}

async function loadCategories() {
    try {
        const response = await fetch("Catalog/getAllNameWithIdCategory", {
            method: "GET",
            headers: { "Content-Type": "application/json" }
        });

        if (!response.ok) {
            throw new Error(`Failed to fetch categories: ${response.status}`);
        }

        const categories = await response.json();
        const categoryValues = document.getElementsByClassName("category-values")[0];

        const categoryList = categories.categoriesNames.$values;
        if (categoryValues && categoryValues.textContent.trim()) {
            categoryValues.innerText = ""
            categoryValues.innerHTML = ""
        } else {
            categoryValues.innerHTML = ""
            categoryList.forEach(category => {
                const option = document.createElement("div");
                option.value = category.id;
                option.className = "select-category"
                option.textContent = category.name;
                option.onclick = () => setValueCategory(category.id , category.name)
                categoryValues.appendChild(option);

            });
        }

    } catch (error) {
        console.error("Error loading categories:", error);
    }
}


async function updateOrCreateProduct() {
    var valueCategory = document.getElementById("value-category")
    const model = {
        Info1: "newProduct",
        Info2: document.getElementById("productName").value,
        Info3: document.getElementById("productDescription").value,
        Info4: valueCategory.getAttribute("value"),
        Info5: "", 
        Number1: parseInt(document.getElementById("productPrice").value),
        Number2: parseInt(document.getElementById("productCount").value),
        Bool: false, 
        Bool1: false, 
        Bool2: false, 
        Bool3: false  
    };

    const res = await fetch("/Admin/updateOrCreateProduct", {
        method: "POST",
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(model)
    });

    const result = await res.json();
    alert(result.message);
}

async function deleteProduct() {
    const model = {
        info1: document.getElementById("value-product").getAttribute("value"),
    };

    const res = await fetch("Admin/deleteProduct", {
        method: "POST",
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(model)
    });

    const result = await res.json();
    var textpr = "change product"
    document.querySelector(".change-product").textContent = textpr
    alert(result.message);
}

async function updateOrCreateCategory() {
    const model = {
        info1: document.getElementById("categoryId").value,
        info2: document.getElementById("categoryName").value,
        info3: document.getElementById("categoryDescription").value
    };

    const res = await fetch("/updateOrCreateCategory", {
        method: "POST",
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(model)
    });

    const result = await res.json();
    alert(result.message);
}

async function deleteCategory() {
    const model = {
        info1: document.getElementById("categoryId").value
    };

    const res = await fetch("/deleteProduct", { // Да, у тебя два метода deleteProduct
        method: "POST",
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(model)
    });

    const result = await res.json();
    document.querySelector(".change-product").innerText="Выбрать продукт"
    alert(result.message);

}

async function loadUsers() {
    const res = await fetch("/getAllUsers");
    const data = await res.json();
    const container = document.getElementById("usersList");

    container.innerHTML = data.users.map(u => `
        <div class="user-card">
            <h4>${u.userName}</h4>
            <p>Email: ${u.email}</p>
            <p>Товаров в корзине: ${u.basket?.basketItems?.length || 0}</p>
        </div>
    `).join('');
}

document.addEventListener("DOMContentLoaded", () => {
    showPanel("products");
    loadUsers();
});

document.querySelectorAll("select.select-category").forEach(select => {
    select.addEventListener("change", () => setValueCategory(select.id));
});