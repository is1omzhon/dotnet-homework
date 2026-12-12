# Uy vazifasi — Nullability va Exception

## Maqsad
Null holatlar, foydalanuvchi kiritishi, standart exceptionlar,
exception tartibi va custom exception yordamida xatolarni
aniq va tushunarli qayta ishlashni mashq qilish.

## Talablar
- Bitta konsol loyihasida 10 ta mashqni bajaring
- Har bir mashq uchun oldindan natijani taxmin qiling, keyin tekshiring
- Natijalarni `Console.WriteLine` orqali chiqaring

---

## Mashqlar

### OSON

| # | Mashq | Kerakli tushunchalar |
|---|-------|----------------------|
| 1 | `null` ni tekshirish | `if`, `??` |
| 2 | `?.` operatori | `?.`, `??` |
| 3 | `TryParse` bilan son o'qish | `int.TryParse` |
| 4 | Nullable age | `int?`, `HasValue` |
| 5 | FormatException ni qayta ishlash | `try/catch`, `FormatException` |
| 6 | Divide-by-zero | `throw`, `DivideByZeroException` |

### O'RTACHA

| # | Mashq | Kerakli tushunchalar |
|---|-------|----------------------|
| 7 | Catch bloklari tartibi | `FormatException` → `DivideByZeroException` → `Exception` |
| 8 | Argument exceptionlar | `ArgumentOutOfRangeException`, `ArgumentNullException` |
| 9 | Custom exception — 3 constructor | `InvalidGradeException` |
| 10 | Nullable va null-coalescing | `decimal?`, `string?`, `??`, `?.` |
| 11 | Student validation | `InvalidStudentException`, `ValidateStudent` |

---

## Muhim qoidalar

### Null bilan ishlash
- `null` — object **yo'q**, `""` — object **bor**, lekin **bo'sh**
- `string?` — **null bo'lishi mumkin**
- `?.` — **null bo'lsa davom etmaydi**
- `??` — **null bo'lsa zaxira qiymat**
- `TryParse` — **exception siz** parsing

### Exception bilan ishlash
- **Catch tartibi:** aniqdan umumiyga (`FormatException` → `DivideByZeroException` → `Exception`)
- **`throw;`** — stack trace saqlanadi
- **`throw ex;`** — stack trace **yo'qoladi**
- **Bo'sh `catch`** — ❌ **hech qachon**
- **Custom exception** — `Exception` dan voris, `*Exception` bilan tugaydi

### Custom exception — 3 constructor
```csharp
public class MyException : Exception
{
    public MyException() { }
    public MyException(string message) : base(message) { }
    public MyException(string message, Exception inner) : base(message, inner) { }
}

### 1
![1 Programma ishlashi](Assets/task_1.gif)

### 2
![2 Programma ishlashi](Assets/task_2.gif)

### 3
![3 Programma ishlashi](Assets/task_3.gif)

### 4
![4 Programma ishlashi](Assets/task_4.gif)

### 5
![5 Programma ishlashi](Assets/task_5.gif)

### 6
![6 Programma ishlashi](Assets/task_6.gif)

### 7
![7 Programma ishlashi](Assets/task_7.gif)

### 8
![8 Programma ishlashi](Assets/task_8.gif)

### 9
![9 Programma ishlashi](Assets/task_9.gif)

### 10
![10 Programma ishlashi](Assets/task_10.gif)