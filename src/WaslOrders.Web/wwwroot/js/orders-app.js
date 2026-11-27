import { fetchOrders } from './orders-api.js';
import { normalizeArabic } from './orders-formatters.js';
import { renderOrdersCards, renderOrdersTable } from './orders-renderer.js';

const state = {
    allOrders: [],
    searchQuery: '',
    sortBy: 'date', // 'date' | 'amount'
    sortDir: 'desc' // 'desc' | 'asc'
};

const elements = {
    searchInput: document.getElementById('customerSearchInput'),
    clearSearchBtn: document.getElementById('clearSearchBtn'),
    sortByDateBtn: document.getElementById('sortByDateBtn'),
    sortByAmountBtn: document.getElementById('sortByAmountBtn'),
    sortDateDirLabel: document.getElementById('sortDateDirLabel'),
    sortAmountDirLabel: document.getElementById('sortAmountDirLabel'),
    ordersCountBadge: document.getElementById('ordersCountBadge'),
    loadingState: document.getElementById('loadingState'),
    errorState: document.getElementById('errorState'),
    errorMessage: document.getElementById('errorMessage'),
    retryBtn: document.getElementById('retryBtn'),
    emptyState: document.getElementById('emptyState'),
    emptyMessage: document.getElementById('emptyMessage'),
    resetEmptySearchBtn: document.getElementById('resetEmptySearchBtn'),
    ordersContent: document.getElementById('ordersContent'),
    ordersTableBody: document.getElementById('ordersTableBody'),
    ordersCardsList: document.getElementById('ordersCardsList')
};

function showView(viewName) {
    elements.loadingState.hidden = viewName !== 'loading';
    elements.errorState.hidden = viewName !== 'error';
    elements.emptyState.hidden = viewName !== 'empty';
    elements.ordersContent.hidden = viewName !== 'content';
}

function updateSortButtonsUI() {
    const isDate = state.sortBy === 'date';
    elements.sortByDateBtn.classList.toggle('sort-btn--active', isDate);
    elements.sortByAmountBtn.classList.toggle('sort-btn--active', !isDate);
    elements.sortByDateBtn.setAttribute('aria-pressed', String(isDate));
    elements.sortByAmountBtn.setAttribute('aria-pressed', String(!isDate));

    elements.sortDateDirLabel.textContent =
        isDate && state.sortDir === 'asc' ? 'الأقدم' : 'الأحدث';
    elements.sortAmountDirLabel.textContent =
        !isDate && state.sortDir === 'asc' ? 'الأقل' : 'الأعلى';
}

function getFilteredAndSortedOrders() {
    const normalizedQuery = normalizeArabic(state.searchQuery);

    const filtered = normalizedQuery
        ? state.allOrders.filter((order) =>
              normalizeArabic(order.customer).includes(normalizedQuery)
          )
        : [...state.allOrders];

    const multiplier = state.sortDir === 'asc' ? 1 : -1;

    filtered.sort((a, b) => {
        if (state.sortBy === 'amount') {
            return (Number(a.total) - Number(b.total)) * multiplier;
        }
        return String(a.created_at).localeCompare(String(b.created_at)) * multiplier;
    });

    return filtered;
}

function renderCurrentOrders() {
    const visibleOrders = getFilteredAndSortedOrders();
    const totalCount = state.allOrders.length;

    elements.ordersCountBadge.textContent =
        visibleOrders.length === totalCount
            ? `${totalCount} طلب`
            : `${visibleOrders.length} من ${totalCount} طلب`;

    if (visibleOrders.length === 0) {
        elements.emptyMessage.textContent = state.searchQuery.trim()
            ? `لم يتم العثور على طلبات مطابقة للزبون «${state.searchQuery.trim()}».`
            : 'لا توجد طلبات متاحة حالياً.';
        showView('empty');
        return;
    }

    renderOrdersTable(elements.ordersTableBody, visibleOrders);
    renderOrdersCards(elements.ordersCardsList, visibleOrders);
    showView('content');
}

async function loadOrders() {
    showView('loading');
    elements.ordersCountBadge.textContent = '';

    try {
        state.allOrders = await fetchOrders();
        updateSortButtonsUI();
        renderCurrentOrders();
    } catch (error) {
        elements.errorMessage.textContent =
            error instanceof Error
                ? error.message
                : 'حدث خطأ أثناء تحميل الطلبات. يرجى إعادة المحاولة.';
        showView('error');
    }
}

function handleSortClick(field) {
    if (state.sortBy === field) {
        state.sortDir = state.sortDir === 'desc' ? 'asc' : 'desc';
    } else {
        state.sortBy = field;
        state.sortDir = 'desc';
    }
    updateSortButtonsUI();
    if (state.allOrders.length > 0) {
        renderCurrentOrders();
    }
}

function clearSearch() {
    state.searchQuery = '';
    elements.searchInput.value = '';
    elements.clearSearchBtn.hidden = true;
    if (state.allOrders.length > 0) {
        renderCurrentOrders();
    }
    elements.searchInput.focus();
}

function bindEvents() {
    elements.searchInput.addEventListener('input', (event) => {
        state.searchQuery = event.target.value;
        elements.clearSearchBtn.hidden = state.searchQuery.length === 0;
        if (state.allOrders.length > 0) {
            renderCurrentOrders();
        }
    });

    elements.clearSearchBtn.addEventListener('click', clearSearch);
    elements.resetEmptySearchBtn.addEventListener('click', clearSearch);
    elements.sortByDateBtn.addEventListener('click', () => handleSortClick('date'));
    elements.sortByAmountBtn.addEventListener('click', () => handleSortClick('amount'));
    elements.retryBtn.addEventListener('click', loadOrders);
}

bindEvents();
updateSortButtonsUI();
loadOrders();
