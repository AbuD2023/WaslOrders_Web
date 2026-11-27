# صفحة طلبات «وصّل» للتوصيل — ASP.NET Core 10 Web MVC (Clean Architecture)

صفحة ويب عربية بالكامل (RTL) ومتجاوبة للجوال والكمبيوتر لمتابعة طلبات زبائن شركة **«وصّل»** للتوصيل، مبنية بـ **ASP.NET Core 10 Web MVC** ضمن حلّ متعدّد المشاريع (**Multi-Project Clean Architecture Solution**) يفصل الطبقات على مستوى المشاريع والاعتماديات.

---

## المميزات المنفذة (المطلوب كامل بدون زيادة ولا نقص)
- **عرض قائمة الطلبات (22 طلباً تجريبياً من `wasl-orders.json`):** رقم الطلب، اسم الزبون، المبلغ بالريال اليمني، التاريخ بالعربي، والحالة (`جديد`، `في الطريق`، `تم التوصيل`).
- **البحث باسم الزبون:** بحث فوري أثناء الكتابة مع تطبيع الحروف العربية (`أ/إ/آ ← ا`، `ة ← ه`، `ى ← ي`، وإزالة التشكيل) وزر مسح سريع.
- **الترتيب حسب التاريخ أو المبلغ:** أزرار واضحة للتبديل بين الترتيب حسب **التاريخ** (الأحدث/الأقدم) أو **المبلغ** (الأعلى/الأقل).
- **معالجة حالات الواجهة الثلاث:**
  - رسالة وهيكل تحميل واضح أثناء جلب الطلبات.
  - رسالة خطأ واضحة بالعربي مع زر **«إعادة المحاولة»** عند تعذّر الاتصال بالمصدر.
  - رسالة واضحة عند عدم وجود نتائج للبحث مع زر **«عرض جميع الطلبات»**.
- **متجاوبة بالكامل (Mobile-First RTL):** بطاقات منظمة وسهلة القراءة على الجوال، وجدول واضح على الكمبيوتر، مع خط عربي مدمج (`NotoKufiArabic`).

---

## هيكل الحلّ (Multi-Project Clean Architecture)

```text
WaslOrders.sln
├── Dockerfile
├── render.yaml
└── src/
    ├── WaslOrders.Domain/               # 1. الكيانات والأخطاء (صفر اعتماديات خارجية)
    │   ├── Entities/Order.cs
    │   └── Exceptions/OrdersFetchException.cs
    ├── WaslOrders.Application/          # 2. العمليات والعقود (يعتمد على Domain فقط)
    │   ├── Common/ArabicTextNormalizer.cs
    │   ├── DTOs/OrderViewDto.cs
    │   ├── Interfaces/IOrdersRepository.cs
    │   └── UseCases/GetOrdersUseCase.cs
    ├── WaslOrders.Infrastructure/       # 3. جلب البيانات الخارجية عبر HttpClient (يعتمد على Application)
    │   ├── DependencyInjection.cs
    │   ├── Models/WaslOrderApiModel.cs
    │   └── Repositories/WaslOrdersRepository.cs
    └── WaslOrders.Web/                  # 4. طبقة العرض ASP.NET Core 10 MVC (Controllers + Views + wwwroot)
        ├── Program.cs
        ├── Controllers/
        │   ├── OrdersController.cs
        │   └── Api/OrdersApiController.cs
        ├── Views/
        │   ├── Shared/_Layout.cshtml
        │   └── Orders/Index.cshtml
        └── wwwroot/
            ├── css/site.css
            ├── fonts/NotoKufiArabic.ttf
            └── js/
                ├── orders-api.js
                ├── orders-formatters.js
                ├── orders-renderer.js
                └── orders-app.js
```

---

## التشغيل محلياً
```bash
dotnet restore WaslOrders.sln
dotnet run --project src/WaslOrders.Web/WaslOrders.Web.csproj
```
ثم افتح المتصفح على `http://localhost:5130`.

---

## النشر المجاني (بدون دفع أي مبلغ)
المشروع مجهّز بملفي `Dockerfile` و`render.yaml` للنشر المباشر على **Render.com** (خطة Free) بعد رفع المشروع على GitHub:
1. ارفع المجلد إلى مستودع GitHub عام (أو شاركه مع `bedouin7`).
2. في [Render.com](https://render.com) اختر **New → Web Service** واربط المستودع (سيكتشف `Dockerfile` تلقائياً، اختر الخطة **Free** ثم **Create Web Service**).
3. بديل مجاني آخر لـ ASP.NET Core بدون بطاقة ائتمان: **MonsterASP.NET** (رفع ناتج `dotnet publish src/WaslOrders.Web/WaslOrders.Web.csproj -c Release`).

---

## قرار تقني اتخذته ولماذا (جاهز لخانة التسليم — 3 أسطر)
اعتمدت فصل المشروع إلى أربع طبقات مستقلة في الحلّ (`Domain / Application / Infrastructure / Web MVC`) لضمان عزل منطق الأعمال ومصدر البيانات عن الواجهات، مع تمرير الطلبات عبر نقطة `/api/orders` بشكل غير متزامن لتظهر حالات التحميل والخطأ وزر «إعادة المحاولة» بوضوح دون حجب الصفحة، وتنفيذ البحث الفوري باسم الزبون (مع تطبيع الحروف العربية) والترتيب حسب التاريخ أو المبلغ على المتصفح، وبتصميم Mobile-First يحوّل الجدول إلى بطاقات مريحة على الجوال لأن أغلب موظفي «وصّل» يعملون منه.
