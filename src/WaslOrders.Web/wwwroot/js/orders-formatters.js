const ARABIC_MONTHS = [
    'يناير',
    'فبراير',
    'مارس',
    'أبريل',
    'مايو',
    'يونيو',
    'يوليو',
    'أغسطس',
    'سبتمبر',
    'أكتوبر',
    'نوفمبر',
    'ديسمبر'
];

const NUMBER_FORMATTER = new Intl.NumberFormat('en-US', {
    maximumFractionDigits: 0
});

/**
 * Normalizes Arabic characters so customer search matches flexibly (e.g. احمد == أحمد).
 */
export function normalizeArabic(text) {
    return String(text || '')
        .trim()
        .toLowerCase()
        .replace(/[\u064B-\u065F\u0670]/g, '')
        .replace(/[أإآ]/g, 'ا')
        .replace(/ة/g, 'ه')
        .replace(/ى/g, 'ي');
}

/**
 * Formats ISO-8601 date strings using explicit wall-clock date parts in Arabic.
 */
export function formatArabicDate(isoString) {
    const match = String(isoString || '').match(/^(\d{4})-(\d{2})-(\d{2})/);
    if (!match) {
        return isoString || '—';
    }
    const year = Number(match[1]);
    const monthIndex = Number(match[2]) - 1;
    const day = Number(match[3]);
    const monthName = ARABIC_MONTHS[monthIndex] || match[2];
    return `${day} ${monthName} ${year}`;
}

export function formatCurrency(amount, currency = 'YER') {
    const formatted = NUMBER_FORMATTER.format(Number(amount) || 0);
    const code = String(currency || 'YER').toUpperCase();
    const label = code === 'YER' ? 'ر.ي' : code === 'SAR' ? 'ر.س' : code;
    return `${formatted} ${label}`;
}

export function normalizeStatusKey(status) {
    const raw = String(status || 'new').toLowerCase();
    if (raw === 'on_the_way' || raw === 'delivered') {
        return raw;
    }
    return 'new';
}

export function statusArabicLabel(statusKey, providedLabel) {
    if (providedLabel && String(providedLabel).trim()) {
        return String(providedLabel).trim();
    }
    if (statusKey === 'on_the_way') return 'في الطريق';
    if (statusKey === 'delivered') return 'تم التوصيل';
    return 'جديد';
}
