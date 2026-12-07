# 📘 LINQ — Uy Vazifasi

Bu loyiha C# tilida **LINQ (Language Integrated Query)** yordamida collectionlar ustida turli amallarni bajarishni o'rganish uchun yaratilgan. Barcha 10 ta mashq `Data.cs` faylidagi `Data.Products` ro'yxati bilan bajarilgan.

---

## 📂 Loyiha tuzilishi

| Fayl | Vazifasi |
| :--- | :--- |
| `Program.cs` | Barcha LINQ mashqlarini bajarish va natijalarni chiqarish |
| `Data.cs` | `Product` modeli va `Data.Products` mock ma'lumotlari |

---

## 🧠 Ishlatilgan LINQ methodlari

| Method | Vazifasi |
| :--- | :--- |
| `Where` | Shartga mos elementlarni filtrlash |
| `Select` | Elementlarni yangi ko'rinishga aylantirish |
| `OrderBy` / `OrderByDescending` | Tartiblash (o'sish / kamayish) |
| `ThenBy` | Qo'shimcha tartiblash |
| `GroupBy` | Guruhlash |
| `Sum`, `Average`, `Min`, `Max`, `Count` | Agregatsiya |
| `MinBy`, `MaxBy` | Eng kichik/katta elementni topish |
| `Skip`, `Take` | Sahifalash |
| `Distinct` | Takrorlanuvchilarni olib tashlash |
| `Any` | Kamida bitta element borligini tekshirish |
| `Reverse`, `Last` | Teskari tartib / oxirgi element |
| `ToList` | Natijani ro'yxatga aylantirish |

---

## ✅ Bajarilgan mashqlar

### 1. Ishlab chiqarish stocki kam
`Stock <= 5`, `Stock > 0`, `IsActive == true` bo'lgan productlar. `Stock` bo'yicha o'sish tartibida. `Where`, `OrderBy`, `Select`.
![1 Programma ishlashi](assests/task_1.gif)

### 2. Category va brand filtri
`Category` — "Telefonlar" yoki "Texnika", `IsActive == true`, `Brand` — "Samsung" yoki "Sony". Narx bo'yicha kamayish tartibida. `Contains` ishlatilgan.
![1 Programma ishlashi](assests/task_2.gif)

### 3. Har bir categorydan 2 ta eng qimmat product
`GroupBy(Category)` → har bir guruh ichida `OrderByDescending(Price).Take(2)` → `SelectMany`. Category nomi bo'yicha tartiblangan.
![1 Programma ishlashi](assests/task_3.gif)

### 4. Brand reytingi hisoboti
Har bir brand uchun: productlar soni, o'rtacha reyting, eng yaxshi reyting. Faqat `AverageRating >= 4.5`. O'rtacha reyting bo'yicha kamayish tartibida.
![1 Programma ishlashi](assests/task_4.gif)

### 5. 1 000 000 so'mdan oshiq stock qiymati
Har bir brand uchun `Sum(Stock * Price)`. Faqat `TotalStockValue > 1_000_000`. Kamayish tartibida. `Brand`, `TotalStockValue`, `ProductCount`.
![1 Programma ishlashi](assests/task_5.gif)

### 6. Sahifalashdan foydalanib nomlar ro'yxati
`OrderBy(Brand).ThenBy(Name)`. Sahifa o'lchami 10, sahifa raqami 2: `Skip((2-1)*10).Take(10)`. Faqat `Brand` va `Name`.
![1 Programma ishlashi](assests/task_6.gif)

### 7. "Investment Score" tayyorlash
Faol productlar uchun `Price * Stock * Rating`. `Select` avval (bir marta hisoblash), keyin `Where(InvestmentScore >= 1_000_000)`. Kamayish tartibida, eng yuqori 10 tasi.
![1 Programma ishlashi](assests/)

### 8. So'nggi va noyob brandlar
Faol productlar → `Select(Brand).Distinct()` → `OrderBy` → `Any()` tekshiruvi → `Last()` yoki `Reverse()` bilan oxirgi brand.

### 9. Category report — birlashtirilgan hisobot
Har bir category uchun: `ProductCount`, `ActiveCount`, `AverageRating`, `TotalStockValue`, `LowestPrice`, `HighestPrice`. `ActiveCount` va `AverageRating` bo'yicha kamayish tartibida. Faqat `ProductCount >= 3`.

### 10. Online katalog tahlili
Faol, `Stock > 0`, narxi 150 000 – 8 000 000 oralig'idagi productlar. Category bo'yicha guruhlash. Har bir guruhda: `Category`, `ProductCount`, `AveragePrice`, `AverageRating`, `CheapestName`, `HighestRatedName`, `TotalStockValue`. Faqat `AverageRating >= 4.5`. O'rtacha narx bo'yicha kamayish tartibida, eng yuqori 5 ta category.

---

## 🚀 Ishga tushirish

```bash
dotnet run