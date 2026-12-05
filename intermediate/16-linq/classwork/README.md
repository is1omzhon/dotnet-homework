# 16 — LINQ Classwork

## Maqsad
`Data.Products` ro'yxati ustida LINQ yordamida filterlash, tartiblash,
guruhlash, agregatsiya va dictionary operatsiyalarini bajarish.

## Talablar
- `Data.cs` faylidagi `Product` classi va `Data.Products` ro'yxatidan foydalaning
- Har bir mashq uchun method chain yoki query syntax tanlang
- Natijalarni `foreach` yoki `Console.WriteLine` orqali chiqaring

---

## Mashqlar

| # | Mashq | Methodlar |
|---|-------|-----------|
| 1 | Narxi 1 mln dan katta | `Where` |
| 2 | Faol productlar | `Where` |
| 3 | Category = "Texnika" | `Where` + `Select` |
| 4 | Brand = "Samsung" | `Where` + `Any` / `FirstOrDefault` |
| 5 | Eng arzon 5 ta | `OrderBy` + `Take` |
| 6 | Eng qimmat 10 ta | `OrderByDescending` + `Take` |
| 7 | Rating ≥ 4.5 | `Where` + `OrderByDescending` |
| 8 | Stock == 0 + soni | `Where` + `Count()` |
| 9 | Noyob categorylar | `Select` + `Distinct` |
| 10 | Category bo'yicha guruh | `GroupBy` |
| 11 | Category o'rtachalari | `GroupBy` + `Select` + `Average` |
| 12 | Dictionary (Id → Product) | `ToDictionary` + `TryGetValue` |
| 13 | Price × Stock jami | `Sum` |
| 14 | Top 3 brand | `GroupBy` + `Select` + `OrderByDescending` + `Take` |
| 15 | Kompleks so'rov | `Where` + `OrderBy` + `ThenByDescending` + `Select` |

---

## Tez-tez uchraydigan xatolar

- **Imlo:** `Avarage` → `Average`, `Decending` → `Descending`, `Texnike` → `Texnika`
- **`FirstOrDefault` + `foreach`** ishlamaydi → `if (x != null)` ishlatiladi
- **`Count()`** ni `foreach` dan keyin chaqiring (yoki `ToList()` bilan saqlang)
- **`Select` dan keyin** faqat tanlangan fieldlar qoladi (`item.Brand`, `item.Count`)
- **Tartib:** `OrderBy` → `Take` (teskari emas); `Where` → `OrderBy` → `Select`
- **`GroupBy` + `Average`:** `.Select(g => g.Average(...))` kerak, to'g'ridan-to'g'ri emas

---

## Chiqarish qoidasi

| Natija turi | Chiqarish |
|-------------|-----------|
| Ro'yxat (`Where`, `Select`, `GroupBy`) | `foreach` |
| Bitta son/object (`Sum`, `Count`, `FirstOrDefault`) | `Console.WriteLine` yoki `if (x != null)` |

---

## Asosiy methodlar

| Vazifa | Method |
|--------|--------|
| Filtrlash | `Where` |
| O'zgartirish | `Select` |
| Tartiblash | `OrderBy` / `OrderByDescending` / `ThenBy` |
| Sahifalash | `Take` / `Skip` |
| Agregatsiya | `Sum`, `Average`, `Min`, `Max`, `Count` |
| Guruhlash | `GroupBy` |
| Dictionary | `ToDictionary` |
| Takrorlarni olib tashlash | `Distinct`, `DistinctBy` |
| Tekshiruv | `Any`, `All`, `Contains` |
| Bitta element | `First`, `FirstOrDefault`, `Single`, `SingleOrDefault` |

