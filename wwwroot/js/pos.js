const cart = new Map();
const money = value => new Intl.NumberFormat('en-MY', { style: 'currency', currency: 'MYR' }).format(value);

function addToCart(id) {
    const product = products.find(p => p.id === id);
    if (!product || product.stock < 1) return showMessage('This product is out of stock.', true);
    const current = cart.get(id)?.quantity || 0;
    if (current + 1 > product.stock) return showMessage('Not enough stock available.', true);
    cart.set(id, { product, quantity: current + 1 });
    renderCart();
}
function updateQuantity(id, change) {
    const item = cart.get(id);
    if (!item) return;
    const next = item.quantity + change;
    if (next <= 0) cart.delete(id);
    else if (next <= item.product.stock) item.quantity = next;
    else showMessage('Not enough stock available.', true);
    renderCart();
}
function clearCart() { cart.clear(); renderCart(); showMessage('Cart cleared.'); }
function totals() {
    const subtotal = [...cart.values()].reduce((sum, item) => sum + item.product.price * item.quantity, 0);
    const cash = Number(document.getElementById('cashReceived').value || 0);
    return { subtotal, cash, change: Math.max(0, cash - subtotal) };
}
function renderCart() {
    const rows = document.getElementById('cartRows');
    rows.innerHTML = '';
    document.getElementById('cartEmpty').classList.toggle('d-none', cart.size > 0);
    for (const [id, item] of cart) {
        const tr = document.createElement('tr');
        const name = document.createElement('td');
        name.textContent = item.product.name;
        const qty = document.createElement('td');
        qty.className = 'text-nowrap';
        qty.innerHTML = `<button class="btn btn-sm btn-outline-secondary" onclick="updateQuantity(${id},-1)">−</button> <strong>${item.quantity}</strong> <button class="btn btn-sm btn-outline-secondary" onclick="updateQuantity(${id},1)">+</button>`;
        const amount = document.createElement('td');
        amount.className = 'text-end text-nowrap';
        amount.textContent = money(item.product.price * item.quantity);
        tr.append(name, qty, amount);
        rows.appendChild(tr);
    }
    const t = totals();
    document.getElementById('subtotal').textContent = money(t.subtotal);
    document.getElementById('total').textContent = money(t.subtotal);
    document.getElementById('changeDue').textContent = money(t.change);
    document.getElementById('checkoutButton').disabled = cart.size === 0;
}
function showMessage(message, isError = false) {
    const el = document.getElementById('checkoutMessage');
    el.textContent = message;
    el.className = `small mt-2 ${isError ? 'text-danger' : 'text-success'}`;
}
document.getElementById('cashReceived').addEventListener('input', () => {
    const t = totals();
    document.getElementById('changeDue').textContent = money(t.change);
});
document.getElementById('productSearch').addEventListener('input', event => {
    const term = event.target.value.toLowerCase();
    document.querySelectorAll('.product-tile').forEach(tile => {
        tile.classList.toggle('d-none', !tile.dataset.search.includes(term));
    });
});
document.getElementById('productSearch').addEventListener('keydown', event => {
    if (event.key !== 'Enter') return;
    const term = event.target.value.trim().toLowerCase();
    const match = products.find(p => p.sku.toLowerCase() === term);
    if (match) { addToCart(match.id); event.target.select(); }
});
async function checkout() {
    const t = totals();
    if (t.cash < t.subtotal) return showMessage('Cash received is less than the total.', true);
    const button = document.getElementById('checkoutButton');
    button.disabled = true;
    try {
        const response = await fetch('/Pos/Checkout', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('#tokenForm input[name="__RequestVerificationToken"]').value
            },
            body: JSON.stringify({
                cashReceived: t.cash,
                items: [...cart.values()].map(item => ({ productId: item.product.id, quantity: item.quantity }))
            })
        });
        const result = await response.json();
        if (!response.ok) throw new Error(result.message || 'Checkout failed.');
        window.location.href = `/Pos/Receipt/${result.saleId}`;
    } catch (error) {
        showMessage(error.message, true);
        button.disabled = false;
    }
}
renderCart();
