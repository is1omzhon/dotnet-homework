# Uy vazifasi — Files and JSON

## Maqsad
Fayl va JSON bilan ishlash: path, matnli fayllar, serialization,
xatolar va task tracker.

## Talablar
- Mashqlarni ketma-ket bajaring
- Natijani avval taxmin qiling, keyin tekshiring
- Fayllarni `data` papkasida saqlang

---

## Mashqlar

| # | Mashq | Asosiy methodlar |
|---|-------|------------------|
| 1 | Relative/absolute path | `Path.Combine`, `GetFullPath`, `GetFileName`, `GetExtension` |
| 2 | Matnli fayl | `WriteAllText`, `AppendAllText`, `ReadAllText`, `Environment.NewLine` |
| 3 | Papka fayllari | `Directory.GetFiles`, `Path.GetFileName` |
| 4 | Bitta object JSON | `Serialize`, `Deserialize<Student>`, `WriteIndented` |
| 5 | JSON ro'yxati | `List<Student>`, `Serialize`, `Deserialize<List<Student>>` |
| 6 | Xatolar | `try/catch`, `IOException`, `JsonException` |
| 7 | Task Tracker | Menyu + JSON saqlash/yuklash |

---

## Muhim qoidalar

- `WriteAllText` — **almashtiradi**
- `AppendAllText` — **qo'shadi**
- `Path.GetFullPath` — **fayl yaratmaydi**
- `Deserialize` — **`null` bo'lishi mumkin** → tekshiring
- JSON buzilgan bo'lsa — **faylni o'zgartirmang**

---

## Task Tracker (7)

- `TaskItem` — `Title`, `IsCompleted`
- Menyu: qo'shish, ko'rish, belgilash, chiqish
- `data/tasks.json` — formatlangan JSON
- Ochilganda — yuklash; o'zgarganda — saqlash
- Xato bo'lsa — xabar, faylni o'zgartirmaslik


### Loyihani iwka tushirish
![1,2,3 Programma ishlashi](assets/tasks.gif)


### 4
![1,2,3 Programma ishlashi](assets/task_4.gif)

### 5
![5 Programma ishlashi](assets/task_5.gif)

### 6
![6 Programma ishlashi](assets/task_6.gif)

### 7
![7 Programma ishlashi](assets/task_7_1.gif)
