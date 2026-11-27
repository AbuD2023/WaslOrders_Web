/**
 * Client-side API layer communicating with the ASP.NET Core MVC /api/orders endpoint.
 */
export async function fetchOrders() {
    const response = await fetch('/api/orders', {
        headers: { Accept: 'application/json' },
        cache: 'no-store'
    });

    let payload = null;
    try {
        payload = await response.json();
    } catch {
        payload = null;
    }

    if (!response.ok) {
        const message =
            payload && typeof payload.error === 'string'
                ? payload.error
                : `تعذّر تحميل الطلبات (رمز ${response.status}).`;
        throw new Error(message);
    }

    if (!payload || !Array.isArray(payload.orders)) {
        throw new Error('تنسيق بيانات الطلبات المستلمة غير صالح.');
    }

    return payload.orders;
}
