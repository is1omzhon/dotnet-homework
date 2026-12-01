# C# Generics — Amaliy mashqlar

## Umumiy ma'lumot

**Mavzu:** Generics (Umumlashtirilgan turlar)

**Maqsad:** C# dasturlash tilida Generic Class, Generic Interface, Generic Constraints, Generic Collections va Generic Repository bilan ishlashni o‘rganish.

Ushbu amaliy ishda 5 ta mashq bajariladi. Mashqlar oddiydan murakkabga qarab joylashtirilgan.

## Loyihaning tuzilishi

Barcha mashqlar bitta Console Application loyihasida bajariladi.

- `Program.cs` — obyektlar yaratish va metodlarni chaqirish.
- `Models` — mashqlarda ishlatiladigan class va interface'lar.

Top-level kodlar `Program.cs` faylining yuqorisida, class va interface e'lonlari esa pastki qismida joylashtiriladi.

---

## 1. ValueHolder<T> — Bitta generik qiymat

**Daraja:** Oson

**Maqsad:** Generic Class yaratish va bitta qiymat bilan turli ma'lumot turlarida ishlashni o‘rganish.

`ValueHolder<T>` generic classi quyidagi imkoniyatlarga ega:

- Private `_value` field orqali qiymatni saqlash.
- `Value` property orqali qiymatni olish va o‘zgartirish.
- Constructor orqali boshlang‘ich qiymat berish.
- `Show()` metodi orqali qiymatni chiqarish.

Uchta tur bilan ishlash:
- `ValueHolder<int>` — 25.
- `ValueHolder<string>` — C#.
- `ValueHolder<decimal>` — 149.99.

**Kutilgan natija:**

```text
Qiymat: 25
Qiymat: C#
Qiymat: 149.99
```

**O‘rganilgan tushunchalar:** Generic Class, Type Parameter (`T`), Field, Property, Constructor va Method.

---

## 2. NamedValue<TKey, TValue> — Kalit va qiymat

**Daraja:** Oson

**Maqsad:** Bir vaqtning o‘zida ikkita generic type parameter bilan ishlashni o‘rganish.

`NamedValue<TKey, TValue>` classi ikkita generic parametrdan foydalanadi:

- `TKey` — kalitning ma'lumot turi.
- `TValue` — qiymatning ma'lumot turi.

Class tarkibida:
- `Key` property.
- `Value` property.
- Constructor orqali qiymatlarni o‘rnatish.
- `Describe()` metodi orqali kalit va qiymatni chiqarish.

Ikkita obyekt yaratiladi:

1. `int` kalit va `string` qiymat.
2. `string` kalit va `double` qiymat.

**Kutilgan natija:**

```text
Kalit: 101, Qiymat: Laptop
Kalit: Currency, Qiymat: 12450.50
```

**O‘rganilgan tushunchalar:** Multiple Generic Parameters, `TKey` va `TValue`, Read-only Property.

---

## 3. GenericQueue<T> — Generic navbat

**Daraja:** Oson

**Maqsad:** Generic Class yordamida navbat (Queue) ma'lumotlar strukturasini yaratish.

`GenericQueue<T>` classi ichida `List<T>` ishlatiladi.

Quyidagi metodlar yaratiladi:

- `Enqueue(T item)` — navbat oxiriga element qo‘shadi.
- `Dequeue()` — birinchi elementni qaytaradi va ro‘yxatdan o‘chiradi.
- `Peek()` — birinchi elementni o‘chirmasdan qaytaradi.
- `Count` — navbatdagi elementlar sonini qaytaradi.

Agar navbat bo‘sh bo‘lsa, `Dequeue()` yoki `Peek()` chaqirilganda `InvalidOperationException` chiqariladi.

Navbat `string` va `int` turlari bilan sinab ko‘riladi.

**Tekshirish:**

- Element qo‘shilganda `Count` oshishi.
- `Peek()` birinchi elementni o‘chirmasligi.
- `Dequeue()` birinchi elementni qaytarib, o‘chirishi.
- Bo‘sh navbatda exception yuzaga kelishi.

**O‘rganilgan tushunchalar:** Generic Collections, `List<T>`, Queue mantig‘i, Exception Handling.

---

## 4. IEntityRepository<T> — Generic Repository

**Daraja:** O‘rtacha

**Maqsad:** Generic Interface va Generic Constraints yordamida umumiy repository yaratish.

Dastlab `IEntity` interface yaratiladi:

```csharp
public interface IEntity
{
    int Id { get; }
}
```

`Book` classi ushbu interface'ni implement qiladi va `Id` hamda `Title` xususiyatlariga ega bo‘ladi.

Keyin quyidagi generic interface yaratiladi:

```csharp
IEntityRepository<T> where T : IEntity
```

Interface tarkibidagi metodlar:

- `Add(T entity)` — yangi entity qo‘shish.
- `FindById(int id)` — ID bo‘yicha qidirish.
- `GetAll()` — barcha entity'larni olish.
- `Remove(int id)` — ID bo‘yicha o‘chirish.

`InMemoryEntityRepository<T>` classi ushbu interfeysni implement qiladi va ma'lumotlarni saqlash uchun `List<T>` ishlatadi.

**Sinov uchun ma'lumotlar:**

| ID | Title |
|---|---|
| 1 | Clean Code |
| 2 | C# in Depth |

**Kutilgan natijalar:**

- `FindById(2)` — C# in Depth.
- Barcha kitoblar soni — 2.
- Mavjud ID o‘chirilganda — `true`.
- Mavjud bo‘lmagan ID o‘chirilganda — `false`.
- Topilmagan ID uchun — `null`.

**O‘rganilgan tushunchalar:** Generic Interface, `where T : IEntity`, Repository Pattern, `IReadOnlyList<T>`.

---

## 5. EntityStore<TKey, TEntity> — Cache va Generic Repository

**Daraja:** Qiyin

**Maqsad:** Generic Constraints va Dictionary yordamida universal ma'lumotlar omborini yaratish.

`EntityStore<TKey, TEntity>` classi ikkita generic parametrdan foydalanadi.

Constraints:

```csharp
where TKey : notnull
where TEntity : class, IEntity
```

Bu cheklovlar:
- `TKey` null bo‘lmasligi kerakligini.
- `TEntity` reference type va `IEntity` interface'ini implement qilishi kerakligini bildiradi.

Ma'lumotlarni saqlash uchun `Dictionary<TKey, TEntity>` ishlatiladi.

**Class metodlari:**

| Metod yoki property | Vazifasi |
|---|---|
| `Add(TKey key, TEntity entity)` | Yangi ma'lumot qo‘shish |
| `Get(TKey key)` | Kalit orqali ma'lumot olish |
| `TryGet(TKey key, out TEntity? entity)` | Ma'lumotni xavfsiz qidirish |
| `Contains(TKey key)` | Kalit mavjudligini tekshirish |
| `Remove(TKey key)` | Ma'lumotni o‘chirish |
| `GetAll()` | Barcha ma'lumotlarni olish |
| `Count` | Elementlar sonini olish |

Agar bir xil kalit mavjud bo‘lsa, `Add()` eski qiymatni almashtirmasligi kerak. Buning uchun `ContainsKey()` tekshiriladi va `ArgumentException` chiqariladi.

**ProductEntity classi**

`ProductEntity` classi `IEntity` interface'ini implement qiladi va quyidagi xususiyatlarga ega:

- `Id` — int.
- `Name` — string.

**Sinov uchun ma'lumotlar:**

| Kalit | Product nomi |
|---|---|
| SKU-001 | Laptop |
| SKU-002 | Mouse |
| SKU-003 | Keyboard |

**Bajariladigan tekshiruvlar:**

1. Uchta product qo‘shish.
2. Mavjud SKU-001 kalitiga boshqa product qo‘shib, `ArgumentException` tekshirish.
3. SKU-002 orqali Mouse mahsulotini topish.
4. Mavjud va mavjud bo‘lmagan kalitlarni `TryGet()` orqali tekshirish.
5. SKU-003 mahsulotini o‘chirish.
6. Yakuniy `Count` va barcha product nomlarini chiqarish.

**Kutilgan natijalar:**

| Tekshiruv | Natija |
|---|---|
| Takroriy Add | ArgumentException |
| SKU-002 qidiruvi | Mouse |
| Mavjud TryGet | true |
| Mavjud bo‘lmagan TryGet | false va null |
| SKU-003 o‘chirish | true |
| Yakuniy Count | 2 |

**O‘rganilgan tushunchalar:** Multiple Generic Parameters, Generic Constraints, `Dictionary<TKey, TValue>`, `TryGetValue()`, `notnull`, `class`, `IEntity`.

---
