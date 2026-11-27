import {
    formatArabicDate,
    formatCurrency,
    normalizeStatusKey,
    statusArabicLabel
} from './orders-formatters.js';

function createStatusBadge(order) {
    const key = normalizeStatusKey(order.status);
    const badge = document.createElement('span');
    badge.className = `status-badge status-badge--${key}`;
    badge.textContent = statusArabicLabel(key, order.status_ar);
    return badge;
}

function createOrderIdSpan(orderId) {
    const span = document.createElement('span');
    span.className = 'order-id';
    span.textContent = orderId;
    return span;
}

/**
 * Renders desktop table rows safely via DOM APIs (zero HTML string injection).
 */
export function renderOrdersTable(tableBody, orders) {
    const fragment = document.createDocumentFragment();

    for (const order of orders) {
        const row = document.createElement('tr');

        const idCell = document.createElement('td');
        idCell.appendChild(createOrderIdSpan(order.id));

        const customerCell = document.createElement('td');
        customerCell.textContent = order.customer;

        const amountCell = document.createElement('td');
        amountCell.className = 'order-amount';
        amountCell.textContent = formatCurrency(order.total, order.currency);

        const dateCell = document.createElement('td');
        dateCell.textContent = formatArabicDate(order.created_at);

        const statusCell = document.createElement('td');
        statusCell.appendChild(createStatusBadge(order));

        row.append(idCell, customerCell, amountCell, dateCell, statusCell);
        fragment.appendChild(row);
    }

    tableBody.replaceChildren(fragment);
}

/**
 * Renders mobile-first order cards safely via DOM APIs.
 */
export function renderOrdersCards(cardsContainer, orders) {
    const fragment = document.createDocumentFragment();

    for (const order of orders) {
        const card = document.createElement('article');
        card.className = 'order-card';

        const top = document.createElement('div');
        top.className = 'order-card__top';
        top.append(createOrderIdSpan(order.id), createStatusBadge(order));

        const customer = document.createElement('h2');
        customer.className = 'order-card__customer';
        customer.textContent = order.customer;

        const footer = document.createElement('div');
        footer.className = 'order-card__footer';

        const date = document.createElement('span');
        date.className = 'order-card__date';
        date.textContent = formatArabicDate(order.created_at);

        const amount = document.createElement('span');
        amount.className = 'order-amount';
        amount.textContent = formatCurrency(order.total, order.currency);

        footer.append(date, amount);
        card.append(top, customer, footer);
        fragment.appendChild(card);
    }

    cardsContainer.replaceChildren(fragment);
}
