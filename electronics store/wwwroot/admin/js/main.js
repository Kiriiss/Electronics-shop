function showPanel(panelId) {
    document.querySelectorAll('.panel').forEach(p => p.classList.add('hidden'));
    document.getElementById(panelId).classList.remove('hidden');
}
async function setValueCategory(id) {
    var valueCategory = document.getElementById("value-category")
    valueCategory.value = id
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
        const select = document.getElementById("productCategoryId");

        const categoryList = categories.categoriesNames.$values;

        categoryList.forEach(category => {
            const option = document.createElement("option");
            option.value = category.id; 
            option.className = "select-category"
            option.textContent = category.name; 
            select.appendChild(option);
        });

    } catch (error) {
        console.error("Error loading categories:", error);
    }
}


async function updateOrCreateProduct() {
    const model = {
        Info1: "newProduct", // или другое значение для productId
        Info2: document.getElementById("productName").value,
        Info3: document.getElementById("productDescription").value,
        Info4: document.getElementById("productCategoryId").value,
        Info5: "", // заполните, если нужно, или оставьте пустым
        Number1: parseInt(document.getElementById("productPrice").value),
        Number2: parseInt(document.getElementById("productCount").value),
        Bool: false, // укажите нужное значение
        Bool1: false, // укажите нужное значение
        Bool2: false, // укажите нужное значение
        Bool3: false  // укажите нужное значение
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
        info1: document.getElementById("productId").value
    };

    const res = await fetch("/deleteProduct", {
        method: "POST",
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(model)
    });

    const result = await res.json();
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
document.getElementById("productCategoryId").addEventListener("focus", loadCategories);

document.querySelectorAll("select.select-category").forEach(select => {
    select.addEventListener("change", () => setValueCategory(select.id));
});