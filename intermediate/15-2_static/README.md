# 📘 Static va Extension Methodlar — Uy Vazifasi

Bu loyiha C# tilida **static class** va **extension method** tushunchalarini amaliyotda qo'llash uchun yaratilgan. Barcha 5 ta mashq bitta konsol loyihasida bajarilgan.

---

## 📂 Loyiha tuzilishi

| Fayl / Papka | Vazifasi |
| :--- | :--- |
| `Program.cs` | Barcha metodlarni tekshirish (testlar) |
| `Models/TemperatureConverter.cs` | Harorat konvertatsiyasi (static) |
| `Models/StringExtensions.cs` | Matn bilan ishlash (extension) |
| `Models/CollectionExtensions.cs` | Ro'yxatlar bilan ishlash (extension) |
| `Models/OrderExtensions.cs` | Buyurtmalar modeli va amallari (extension) |
| `Models/StudentExtensions.cs` | Akademik tahlil (extension) |

---

## ✅ Bajarilgan mashqlar

### 1. TemperatureConverter (Oson)
- `CelsiusToFahrenheit`, `FahrenheitToCelsius`, `CelsiusToKelvin`
- **Static class** — obyekt yaratmasdan chaqiriladi.

### 2. StringExtensions (Oson)
- `IsBlank()` — null/bo'sh/bo'shliqni tekshiradi
- `RemoveSpaces()` — bo'shliqlarni o'chiradi
- `ToInitials()` — bosh harflardan qisqartma yasaydi (`" Ali Valiyev "` → `"AV"`)

### 3. CollectionExtensions (Oson)
- `HasItems<T>()` — element bor-yo'qligini aniqlaydi
- `CountGreaterThan()` — berilgan qiymatdan kattalar sonini sanaydi
- `TakeFirst<T>()` — birinchi `count` ta elementni qaytaradi

### 4. OrderExtensions (O'rtacha)
- `IsPaid()`, `IsLarge()`, `FormatTotal()`
- `PaidTotal()`, `OnlyPaid()`, `LargeOrders()` — ro'yxat uchun
- `ToString("N0")` yordamida summalar formatlanadi.

### 5. StudentExtensions (Qiyin)
- `AverageScore()`, `HasFailedSubject()`, `GetGradeLevel()`, `GetSummary()`
- `TopStudents()`, `FailedStudents()` — ro'yxat uchun
- Bahosi yo'q student uchun ham to'g'ri ishlaydi (`0`, `"Yiqildi"`).

---

## 🚀 Ishga tushirish

Loyihani ishga tushirish uchun terminalda quyidagi buyruqni bering:
