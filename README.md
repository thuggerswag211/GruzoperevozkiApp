# АИС Груз-Борхиммаш

Автоматизированная информационная система учёта грузоперевозок АО «Борхиммаш».

---

## Технологии

| | |
|---|---|
| Платформа | .NET Framework 4.8 + WPF |
| ORM | Entity Framework 6.4.4 |
| СУБД | MS SQL Server / LocalDB |
| IDE | Visual Studio 2019 / 2022 |

---

## Быстрый старт

### 1. Установить NuGet-пакет EntityFramework

В Package Manager Console (Tools → NuGet → Package Manager Console):

```
Install-Package EntityFramework -Version 6.4.4
```

### 2. Выбрать строку подключения в `App.config`

По умолчанию используется **LocalDB** — она встроена в Visual Studio и не требует установки.

Для SQL Server Express раскомментируйте ВАРИАНТ 2 в `App.config`:

```xml
<add name="GruzBormashDb"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=GruzBormash;Integrated Security=True;MultipleActiveResultSets=True"
     providerName="System.Data.SqlClient" />
```

### 3. Запустить приложение

При первом запуске EF автоматически создаёт таблицы (пустые).

### 4. Загрузить тестовые данные

Откройте **SQL Server Management Studio** или **Visual Studio → SQL Server Object Explorer**,
подключитесь к базе и выполните скрипт:

```
SQL\GruzBormash_Data.sql
```

> ⚠️ Скрипт начинается с `USE GruzBormash;` — для LocalDB эту строку можно закомментировать,
> если подключаетесь к файлу `.mdf` напрямую.

---

## Учётные записи по умолчанию

| Логин | Пароль | Роль |
|---|---|---|
| `admin` | `admin123` | Администратор |
| `dispatcher` | `disp123` | Диспетчер |
| `logist` | `logist123` | Логист |

---

## Разграничение прав

| Функция | Диспетчер | Логист | Администратор |
|---|:---:|:---:|:---:|
| Заявки (просмотр/создание) | ✓ | ✓ | ✓ |
| Рейсы (создание/закрытие) | ✓ | ✓ | ✓ |
| Путевые листы | ✓ | ✓ | ✓ |
| Отчёты | ✓ | ✓ | ✓ |
| Справочники (ТС, водители…) | — | — | ✓ |
| Управление пользователями | — | — | ✓ |

---

## Структура проекта

```
GruzBormash/
├── Models/
│   └── Models.cs          — сущности БД (EF-модели)
├── AppData/
│   └── GruzContext.cs     — DbContext, настройка связей
├── Helpers/
│   └── Helpers.cs         — Session, PasswordHelper, Nav, конвертеры
├── Pages/
│   ├── LoginWindow.*      — форма входа
│   ├── MainWindow.*       — основная оболочка (sidebar + Frame)
│   ├── RequestsPage.*     — реестр заявок на перевозку
│   ├── AddRequestPage.*   — создание / редактирование заявки
│   ├── TripsPage.*        — реестр рейсов
│   ├── AddTripPage.*      — создание / редактирование рейса
│   ├── WaybillsPage.*     — путевые листы
│   ├── AddWaybillPage.*   — создание / редактирование путевого листа
│   ├── ReportsPage.*      — аналитика (3 отчёта)
│   ├── DictionariesPage.* — справочники (ТС, водители, контрагенты, грузы)
│   └── UsersPage.*        — управление пользователями
├── SQL/
│   └── GruzBormash_Data.sql — скрипт заполнения БД тестовыми данными
├── App.xaml / App.xaml.cs
├── App.config             — строки подключения (LocalDB / SQL Server Express / SQL Server)
└── packages.config
```

---

## Расчёты (требование ТЗ п. 4.3.3)

- **Расход топлива по норме** — автоматически рассчитывается на форме рейса при вводе расстояния (FuelNorm × Distance / 100)
- **Пробег по путевому листу** — рассчитывается как разность одометров (OdometerEnd − OdometerStart)
- **Стоимость рейса** — вводится вручную на форме рейса
- **Сводные итоги** — страница «Отчёты» суммирует пробег, топливо, стоимость и тоннаж за выбранный период

---

## Возможные проблемы

**«База данных не найдена»**
- Убедитесь, что LocalDB установлен (входит в Visual Studio)
- Выполните в командной строке: `sqllocaldb start MSSQLLocalDB`

**«EF dll не найдена»**
- Выполните `Install-Package EntityFramework` или восстановите NuGet-пакеты (ПКМ на проекте → Restore NuGet Packages)

**Ошибка компиляции «LangVersion»**
- Убедитесь, что в .csproj установлено `<LangVersion>8.0</LangVersion>` (уже вписано)
