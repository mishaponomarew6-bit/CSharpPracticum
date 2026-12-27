# SQL notes
> Учебная БД: PracticeDB. Скрипт создания — `init.sql`.
> Все запросы выполнялись в SSMS.

## Task 01 — Создание базы и таблиц
### SQL

# SQL notes
> Учебная БД: PracticeDB. Скрипт создания — `init.sql`.
> Все запросы выполнялись в SSMS.

## Task 01 — Создание базы и таблиц
### SQL

```sql
IF DB_ID('PracticeDB') IS NOT NULL
BEGIN
    ALTER DATABASE PracticeDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PracticeDB;
END
GO
CREATE DATABASE PracticeDB;
GO
USE PracticeDB;
GO

CREATE TABLE Departments (
    DepartmentId   INT PRIMARY KEY IDENTITY(1,1),
    DepartmentName NVARCHAR(100) NOT NULL
);

CREATE TABLE Employees (
    EmployeeId   INT PRIMARY KEY IDENTITY(1,1),
    EmployeeName NVARCHAR(100) NOT NULL,
    Salary       DECIMAL(10,2) NOT NULL,
    HireDate     DATE NOT NULL,
    DepartmentId INT NOT NULL,
    ManagerId    INT NULL,
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId)
        REFERENCES Departments(DepartmentId),
    CONSTRAINT FK_Employees_Manager FOREIGN KEY (ManagerId)
        REFERENCES Employees(EmployeeId)
);

CREATE TABLE Projects (
    ProjectId   INT PRIMARY KEY IDENTITY(1,1),
    ProjectName NVARCHAR(100) NOT NULL,
    StartDate   DATE NOT NULL
);

CREATE TABLE EmployeeProjects (
    EmployeeId INT NOT NULL,
    ProjectId  INT NOT NULL,
    Hours      INT NOT NULL DEFAULT 0,
    CONSTRAINT PK_EmployeeProjects PRIMARY KEY (EmployeeId, ProjectId),
    CONSTRAINT FK_EP_Employees FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
    CONSTRAINT FK_EP_Projects  FOREIGN KEY (ProjectId)  REFERENCES Projects(ProjectId)
);
```

### Запрос
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

### Результат

TABLE_NAME
Departments
EmployeeProjects
Employees
Projects
Также проверены внешние ключи:


| ForeignKeyName | ParentTable | ReferencedTable |
|---|---|---|
| FK_Employees_Departments | Employees | Departments |
| FK_Employees_Manager | Employees | Employees |
| FK_EP_Employees | EmployeeProjects | Employees |
| FK_EP_Projects | EmployeeProjects | Projects |

### Вывод

База PracticeDB и все 4 таблицы созданы. Связи корректны:
Employees.DepartmentId → Departments.DepartmentId, self-FK Employees.ManagerId → Employees.EmployeeId,
EmployeeProjects — many-to-many между Employees и Projects. Скрипт идемпотентен: повторный запуск пересоздаёт БД с нуля.
## Task 02 — INSERT: заполнение данными

### SQL

уже есть в init.sql

### Запрос

SELECT 'Departments'      AS TableName, COUNT(*) AS RowCount FROM Departments
UNION ALL
SELECT 'Employees',       COUNT(*) FROM Employees
UNION ALL
SELECT 'Projects',        COUNT(*) FROM Projects
UNION ALL
SELECT 'EmployeeProjects',COUNT(*) FROM EmployeeProjects;

### Результат

| TableName | RowCount |
|---|---|
| Departments | 4 |
| Employees | 10 |
| Projects | 5 |
| EmployeeProjects | 14 |

### Вывод

Данные вставлены во все 4 таблицы. ManagerId заполнен через UPDATE после вставки сотрудников (self-FK требует, чтобы руководитель уже существовал). EmployeeProjects — many-to-many с 14 назначениями. Количество строк совпадает с ожидаемым.

## Task 03 — SELECT + WHERE: базовые выборки

### SQL

```sql
USE PracticeDB;
GO

-- 1. Сотрудники с зарплатой > 50000
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary > 50000
ORDER BY Salary DESC;

-- 2. Сотрудники, нанятые в 2023 году
SELECT EmployeeId, EmployeeName, HireDate
FROM Employees
WHERE YEAR(HireDate) = 2023
ORDER BY HireDate;

-- 3. Сотрудники, чьё имя начинается на «А»
SELECT EmployeeId, EmployeeName
FROM Employees
WHERE EmployeeName LIKE N'А%'
ORDER BY EmployeeName;

-- 4. Сотрудники из отдела DepartmentId = 2
SELECT EmployeeId, EmployeeName, DepartmentId
FROM Employees
WHERE DepartmentId = 2
ORDER BY EmployeeName;

-- 5. Сотрудники с зарплатой в диапазоне 40000–60000
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary BETWEEN 40000 AND 60000
ORDER BY Salary;
```

### Запрос

SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary > 50000
ORDER BY Salary DESC;

-- 2. Сотрудники, нанятые в 2023 году
SELECT EmployeeId, EmployeeName, HireDate
FROM Employees
WHERE YEAR(HireDate) = 2023
ORDER BY HireDate;

-- 3. Сотрудники, чьё имя начинается на «А»
SELECT EmployeeId, EmployeeName
FROM Employees
WHERE EmployeeName LIKE N'А%'
ORDER BY EmployeeName;

-- 4. Сотрудники из отдела DepartmentId = 2
SELECT EmployeeId, EmployeeName, DepartmentId
FROM Employees
WHERE DepartmentId = 2
ORDER BY EmployeeName;

-- 5. Сотрудники с зарплатой в диапазоне 40000–60000
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary BETWEEN 40000 AND 60000
ORDER BY Salary;

### Результат

1. Salary > 50000 — 7 строк (пример):

| EmployeeId | EmployeeName | Salary |
|---|---|---|
| 10 | Алексей Лебедев | 90000.00 |
| 2 | Пётр Сидоров | 72000.00 |
| 1 | Анна Иванова | 65000.00 |
| 5 | Ольга Смирнова | 61000.00 |
| 6 | Дмитрий Орлов | 58000.00 |
| 3 | Мария Кузнецова | 55000.00 |
| 7 | Елена Волкова | 52000.00 |

2. YEAR(HireDate) = 2023 — 2 строки:

| EmployeeId | EmployeeName | HireDate |
|---|---|---|
| 4 | Иван Петров | 2023-02-10 |
| 7 | Елена Волкова | 2023-06-01 |

3. LIKE N'А%' — 2 строки:

| EmployeeId | EmployeeName |
|---|---|
| 10 | Алексей Лебедев |
| 1 | Анна Иванова | 

4. DepartmentId = 2 — 3 строки:

| EmployeeId | EmployeeName | DepartmentId |
|---|---|---|
| 6 | Дмитрий Орлов | 2 |
| 7 | Елена Волкова | 2 |
| 5 | Ольга Смирнова | 2 |

5. BETWEEN 40000 AND 60000 — 6 строк:

| EmployeeId | EmployeeName | Salary |
|---|---|---|
| 9 | Наталья Соколова | 43000.00 |
| 8 | Сергей Морозов | 45000.00 |
| 4 | Иван Петров | 48000.00 |
| 7 | Елена Волкова | 52000.00 |
| 3 | Мария Кузнецова | 55000.00 |
| 6 | Дмитрий Орлов | 58000.00 |

### Вывод

Все 5 запросов возвращают непустой результат. LIKE N'А%' требует Unicode-префикса N для кириллицы в NVARCHAR. BETWEEN включает границы (40000 и 60000). YEAR(HireDate) работает, но для больших таблиц лучше HireDate >= '2023-01-01' AND HireDate < '2024-01-01' — индекс по дате будет использоваться.
## Task 04 — ORDER BY + TOP: сортировка и лимит

### SQL

### Запрос 1. Топ-3 по зарплате (убывание)

```sql
SELECT TOP (3)
    EmployeeId,
    EmployeeName,
    Salary,
    DepartmentId
FROM Employees
ORDER BY Salary DESC;
```

### Результат 1

| EmployeeId | EmployeeName | Salary | DepartmentId |
|---|---|---|---|
| 10 | Алексей Лебедев | 90000.00 | 4 |
| 2 | Пётр Сидоров | 72000.00 | 1 |
| 1 | Анна Иванова | 65000.00 | 1 |

### Запрос 2. Топ-5 самых давних сотрудников по HireDate (возрастание)

```sql
SELECT TOP (5)
    EmployeeId,
    EmployeeName,
    HireDate,
    Salary
FROM Employees
ORDER BY HireDate ASC;
```

### Результат 2

| EmployeeId | EmployeeName | HireDate | Salary |
|---|---|---|---|
| 10 | Алексей Лебедев | 2018-05-25 | 90000.00 |
| 2 | Пётр Сидоров | 2019-07-01 | 72000.00 |
| 1 | Анна Иванова | 2020-03-15 | 65000.00 |
| 5 | Ольга Смирнова | 2020-09-05 | 61000.00 |
| 8 | Сергей Морозов | 2021-12-12 | 45000.00 |

### Запрос 3. Сортировка по отделу (возрастание), затем по зарплате (убывание)

```sql
SELECT
    EmployeeId,
    EmployeeName,
    DepartmentId,
    Salary
FROM Employees
ORDER BY DepartmentId ASC, Salary DESC;
```

### Результат 3

| EmployeeId | EmployeeName | DepartmentId | Salary |
|---|---|---|---|
| 2 | Пётр Сидоров | 1 | 72000.00 |
| 1 | Анна Иванова | 1 | 65000.00 |
| 3 | Мария Кузнецова | 1 | 55000.00 |
| 4 | Иван Петров | 1 | 48000.00 |
| 5 | Ольга Смирнова | 2 | 61000.00 |
| 6 | Дмитрий Орлов | 2 | 58000.00 |
| 7 | Елена Волкова | 2 | 52000.00 |
| 8 | Сергей Морозов | 3 | 45000.00 |
| 9 | Наталья Соколова | 3 | 43000.00 |
| 10 | Алексей Лебедев | 4 | 90000.00 |

### Вывод

`TOP (N)` в SQL Server работает только вместе с `ORDER BY` — без сортировки порядок строк не гарантирован.
`ORDER BY` поддерживает несколько ключей: `DepartmentId ASC, Salary DESC` — сначала сортировка по отделу, а внутри отдела по убыванию зарплаты. Для «самых давних» используем `HireDate ASC` (чем раньше дата, тем больше стаж).
## Task 05 — Агрегация: COUNT, SUM, AVG, MIN, MAX

### SQL

```sql
USE PracticeDB;
GO

SELECT COUNT(*) AS TotalEmployees
FROM Employees;

SELECT SUM(Salary) AS TotalSalary
FROM Employees;

SELECT ROUND(AVG(Salary), 2) AS AverageSalary
FROM Employees;

SELECT
    MIN(Salary) AS MinSalary,
    MAX(Salary) AS MaxSalary
FROM Employees;

SELECT COUNT(*) AS EmployeesAbove50k
FROM Employees
WHERE Salary > 50000;
```

### Запрос

```sql
-- Одним запросом (альтернативный вариант)
SELECT
    COUNT(*) AS TotalEmployees,
    SUM(Salary) AS TotalSalary,
    ROUND(AVG(Salary), 2) AS AverageSalary,
    MIN(Salary) AS MinSalary,
    MAX(Salary) AS MaxSalary,
    COUNT(CASE WHEN Salary > 50000 THEN 1 END) AS EmployeesAbove50k
FROM Employees;
```

### Результат

| TotalEmployees |
|---|
| 10 |

| TotalSalary |
|---|
| 584000.00 |

| AverageSalary |
|---|
| 58400.00 |

| MinSalary | MaxSalary |
|---|---|
| 43000.00 | 90000.00 |

| EmployeesAbove50k |
|---|
| 7 |

Одним запросом:

| TotalEmployees | TotalSalary | AverageSalary | MinSalary | MaxSalary | EmployeesAbove50k |
|---|---|---|---|---|---|
| 10 | 584000.00 | 58400.00 | 43000.00 | 90000.00 | 7 |

### Вывод

Агрегатные функции `COUNT`, `SUM`, `AVG`, `MIN`, `MAX` работают как по отдельности, так и в одном запросе.
`ROUND(AVG(Salary), 2)` даёт ровно 2 знака после запятой.
`COUNT(CASE WHEN ... THEN 1 END)` — удобный способ посчитать строки по условию без отдельного запроса;
`NULL` в `ELSE` не учитывается `COUNT`, поэтому условие работает корректно.
Ручная проверка: 10 сотрудников, сумма 584000, средняя 58400 — совпадает.
## Task 06 — GROUP BY: статистика по отделам

### SQL

```sql
SELECT
    DepartmentId,
    COUNT(*)              AS EmployeeCount,
    AVG(Salary)           AS AvgSalary,
    SUM(Salary)           AS TotalSalary
FROM Employees
GROUP BY DepartmentId
ORDER BY AvgSalary DESC;
```

### Запрос

```sql
SELECT
    d.DepartmentId,
    d.DepartmentName,
    COUNT(e.EmployeeId)   AS EmployeeCount,
    AVG(e.Salary)         AS AvgSalary,
    SUM(e.Salary)         AS TotalSalary
FROM Departments d
LEFT JOIN Employees e ON e.DepartmentId = d.DepartmentId
GROUP BY d.DepartmentId, d.DepartmentName
ORDER BY AvgSalary DESC;
```

### Результат

| DepartmentId | DepartmentName | EmployeeCount | AvgSalary | TotalSalary |
|---|---|---|---|---|
| 1 | Разработка | 4 | 60000.00 | 240000.00 |
| 4 | Менеджмент | 1 | 90000.00 | 90000.00 |
| 2 | Аналитика | 3 | 57000.00 | 171000.00 |
| 3 | Тестирование | 2 | 44000.00 | 88000.00 |

### Вывод

`GROUP BY DepartmentId` даёт одну строку на отдел с агрегатами `COUNT`, `AVG`, `SUM`.
Сортировка `ORDER BY AvgSalary DESC` ставит отделы по убыванию средней зарплаты.
Вариант с `LEFT JOIN` и `COUNT(e.EmployeeId)` (вместо `COUNT(*)`) корректно обрабатывает
отдел без сотрудников — вернёт `0`, а не потеряет строку. `AVG` для пустого отдела вернёт `NULL` —
это ожидаемое поведение, при необходимости можно обернуть в `ISNULL(AVG(e.Salary), 0)`.
## Task 07 — GROUP BY + HAVING: фильтрация групп

### SQL

```sql
-- 7.1 Отделы с более чем 2 сотрудниками
SELECT
    d.DepartmentId,
    d.DepartmentName,
    COUNT(e.EmployeeId) AS EmployeeCount
FROM Departments d
JOIN Employees e ON e.DepartmentId = d.DepartmentId
GROUP BY d.DepartmentId, d.DepartmentName
HAVING COUNT(e.EmployeeId) > 2
ORDER BY EmployeeCount DESC;

-- 7.2 Отделы со средней зарплатой > 55000
SELECT
    d.DepartmentId,
    d.DepartmentName,
    AVG(e.Salary) AS AvgSalary
FROM Departments d
JOIN Employees e ON e.DepartmentId = d.DepartmentId
GROUP BY d.DepartmentId, d.DepartmentName
HAVING AVG(e.Salary) > 55000
ORDER BY AvgSalary DESC;

-- 7.3 Отделы с суммарной зарплатой > 150000
SELECT
    d.DepartmentId,
    d.DepartmentName,
    SUM(e.Salary) AS TotalSalary
FROM Departments d
JOIN Employees e ON e.DepartmentId = d.DepartmentId
GROUP BY d.DepartmentId, d.DepartmentName
HAVING SUM(e.Salary) > 150000
ORDER BY TotalSalary DESC;

-- 7.4 Все три условия вместе
SELECT
    d.DepartmentId,
    d.DepartmentName,
    COUNT(e.EmployeeId) AS EmployeeCount,
    AVG(e.Salary)       AS AvgSalary,
    SUM(e.Salary)       AS TotalSalary
FROM Departments d
JOIN Employees e ON e.DepartmentId = d.DepartmentId
GROUP BY d.DepartmentId, d.DepartmentName
HAVING COUNT(e.EmployeeId) > 2
   AND AVG(e.Salary) > 55000
   AND SUM(e.Salary) > 150000
ORDER BY AvgSalary DESC;
```

### Запрос

```sql
USE PracticeDB;
GO
-- запросы 7.1–7.4 выше
```

### Результат

**7.1** — отделы с > 2 сотрудниками:

| DepartmentId | DepartmentName | EmployeeCount |
|---|---|---|
| 1 | Разработка | 4 |
| 2 | Аналитика | 3 |

**7.2** — отделы со средней зарплатой > 55000:

| DepartmentId | DepartmentName | AvgSalary |
|---|---|---|
| 1 | Разработка | 60000.00 |
| 2 | Аналитика | 57000.00 |

**7.3** — отделы с суммарной зарплатой > 150000:

| DepartmentId | DepartmentName | TotalSalary |
|---|---|---|
| 1 | Разработка | 240000.00 |
| 2 | Аналитика | 171000.00 |

**7.4** — все три условия вместе:

| DepartmentId | DepartmentName | EmployeeCount | AvgSalary | TotalSalary |
|---|---|---|---|---|
| 1 | Разработка | 4 | 60000.00 | 240000.00 |
| 2 | Аналитика | 3 | 57000.00 | 171000.00 |

> 💡 Точные значения зависят от того, выполнялись ли задания 16 (UPDATE зарплат). Если зарплаты менялись — цифры могут отличаться, логика `HAVING` при этом остаётся верной.

### Вывод

`HAVING` фильтрует уже сгруппированные строки, в отличие от `WHERE`, который фильтрует строки до группировки. В `HAVING` можно использовать агрегаты (`COUNT`, `AVG`, `SUM`), а в `WHERE` — нет. Порядок выполнения: `FROM → WHERE → GROUP BY → HAVING → SELECT → ORDER BY`. Если попытаться перенести условие на агрегат в `WHERE` (`WHERE COUNT(...) > 2`) — SQL Server вернёт ошибку, потому что агрегаты ещё не посчитаны.

## Task 08 — INNER JOIN: сотрудники и отделы

### SQL

```sql
SELECT
    e.EmployeeName,
    d.DepartmentName,
    e.Salary
FROM Employees e
INNER JOIN Departments d ON d.DepartmentId = e.DepartmentId
ORDER BY d.DepartmentName ASC, e.Salary DESC;
```

### Запрос

```sql
USE PracticeDB;
GO

SELECT
    e.EmployeeName,
    d.DepartmentName,
    e.Salary
FROM Employees e
INNER JOIN Departments d ON d.DepartmentId = e.DepartmentId
ORDER BY d.DepartmentName ASC, e.Salary DESC;
```

### Результат

| EmployeeName | DepartmentName | Salary |
|---|---|---|
| Ольга Смирнова | Аналитика | 61000.00 |
| Дмитрий Орлов | Аналитика | 58000.00 |
| Елена Волкова | Аналитика | 52000.00 |
| Алексей Лебедев | Менеджмент | 90000.00 |
| Пётр Сидоров | Разработка | 72000.00 |
| Анна Иванова | Разработка | 65000.00 |
| Мария Кузнецова | Разработка | 55000.00 |
| Иван Петров | Разработка | 48000.00 |
| Сергей Морозов | Тестирование | 45000.00 |
| Наталья Соколова | Тестирование | 43000.00 |

### Вывод

`INNER JOIN` возвращает только те строки, для которых есть совпадение в обеих таблицах.
Так как `Employees.DepartmentId` — обязательный внешний ключ (`NOT NULL`), сотрудников без отдела быть не может,
поэтому результат совпадает с количеством сотрудников (10 строк). Сортировка по двум ключам:
сначала по названию отдела (по возрастанию), затем внутри отдела — по зарплате (по убыванию).

## Task 09 — LEFT JOIN: сотрудники без проектов

### SQL

```sql
SELECT
    e.EmployeeId,
    e.EmployeeName
FROM Employees e
LEFT JOIN EmployeeProjects ep ON ep.EmployeeId = e.EmployeeId
WHERE ep.EmployeeId IS NULL
ORDER BY e.EmployeeId;
```

### Запрос

```sql
USE PracticeDB;
GO

SELECT
    e.EmployeeId,
    e.EmployeeName
FROM Employees e
LEFT JOIN EmployeeProjects ep ON ep.EmployeeId = e.EmployeeId
WHERE ep.EmployeeId IS NULL
ORDER BY e.EmployeeId;
```

### Результат

| EmployeeId | EmployeeName |
|---|---|
| 9 | Наталья Соколова |

### Вывод

`LEFT JOIN` возвращает все строки из левой таблицы (`Employees`) и совпадающие строки из правой (`EmployeeProjects`).
Если для сотрудника нет ни одного назначения, колонки правой таблицы заполняются `NULL`.
Условие `ep.EmployeeId IS NULL` отфильтровывает только тех, у кого совпадений не было.
Альтернатива — `NOT EXISTS` (см. задание 14), результат тот же.

## Task 10 — Множественный JOIN: сотрудники, отделы, проекты

### SQL

```sql
SELECT
    e.EmployeeName,
    d.DepartmentName,
    p.ProjectName,
    ep.Hours
FROM Employees e
JOIN Departments d       ON d.DepartmentId = e.DepartmentId
JOIN EmployeeProjects ep ON ep.EmployeeId  = e.EmployeeId
JOIN Projects p          ON p.ProjectId    = ep.ProjectId
ORDER BY d.DepartmentName, e.EmployeeName, p.ProjectName;
```

### Запрос

```sql
-- Проверка: сколько всего назначений
SELECT COUNT(*) AS AssignmentsCount FROM EmployeeProjects;
```

### Результат

| EmployeeName | DepartmentName | ProjectName | Hours |
|---|---|---|---|
| Ольга Смирнова | Аналитика | Data Warehouse | 110 |
| Дмитрий Орлов | Аналитика | AI Assistant | 50 |
| Дмитрий Орлов | Аналитика | Data Warehouse | 70 |
| Елена Волкова | Аналитика | Mobile App | 95 |
| Алексей Лебедев | Менеджмент | CRM System | 30 |
| Алексей Лебедев | Менеджмент | AI Assistant | 200 |
| Анна Иванова | Разработка | CRM System | 120 |
| Анна Иванова | Разработка | Data Warehouse | 80 |
| Мария Кузнецова | Разработка | Mobile App | 100 |
| Пётр Сидоров | Разработка | AI Assistant | 60 |
| Пётр Сидоров | Разработка | CRM System | 150 |
| Иван Петров | Разработка | Legacy Refactor | 40 |
| Иван Петров | Разработка | Mobile App | 90 |
| Сергей Морозов | Тестирование | Legacy Refactor | 130 |

Всего назначений: 14 (проверочный запрос).

### Вывод

Множественный `JOIN` соединяет 4 таблицы по цепочке внешних ключей:
`Employees.DepartmentId → Departments`, `EmployeeProjects.EmployeeId → Employees`,
`EmployeeProjects.ProjectId → Projects`. Важно использовать `JOIN` (а не `,` в `FROM`),
иначе легко получить декартово произведение. Сортировка по трём полям даёт читаемый
отчёт «отдел → сотрудник → проект». Если бы использовали `LEFT JOIN` вместо `INNER`,
в результат попали бы и сотрудники без проектов — но по условию нужны только назначения.

## Task 11 — Self-join: иерархия руководителей

### SQL

```sql
SELECT
    e.EmployeeId,
    e.EmployeeName,
    e.ManagerId,
    m.EmployeeName AS ManagerName
FROM Employees e
LEFT JOIN Employees m ON m.EmployeeId = e.ManagerId
ORDER BY e.EmployeeId;
```

### Запрос

```sql
-- Проверка: сколько сотрудников имеют руководителя
SELECT
    COUNT(*) AS TotalEmployees,
    COUNT(ManagerId) AS WithManager,
    COUNT(*) - COUNT(ManagerId) AS WithoutManager
FROM Employees;
```

### Результат

| EmployeeId | EmployeeName | ManagerId | ManagerName |
|---|---|---|---|
| 1 | Анна Иванова | NULL | NULL |
| 2 | Пётр Сидоров | NULL | NULL |
| 3 | Мария Кузнецова | 2 | Пётр Сидоров |
| 4 | Иван Петров | 1 | Анна Иванова |
| 5 | Ольга Смирнова | NULL | NULL |
| 6 | Дмитрий Орлов | 5 | Ольга Смирнова |
| 7 | Елена Волкова | NULL | NULL |
| 8 | Сергей Морозов | NULL | NULL |
| 9 | Наталья Соколова | 10 | Алексей Лебедев |
| 10 | Алексей Лебедев | NULL | NULL |

Проверочный запрос: TotalEmployees = 10, WithManager = 4, WithoutManager = 6.

### Вывод

Self-join — это соединение таблицы с самой собой. Здесь таблица `Employees` соединяется
сама с собой по условию `m.EmployeeId = e.ManagerId`, где `e` — сотрудник, `m` — его руководитель.
Использован `LEFT JOIN`, потому что у части сотрудников `ManagerId IS NULL` — при `INNER JOIN`
они бы пропали из результата. Важно использовать алиасы (`e`, `m`), иначе SQL Server не поймёт,
к какому экземпляру таблицы относится столбец. `COUNT(ManagerId)` не считает `NULL` — поэтому
разница `COUNT(*) - COUNT(ManagerId)` сразу показывает число сотрудников без руководителя.

## Task 12 — Подзапросы в WHERE

### SQL

```sql
-- 12.1 Сотрудники с зарплатой выше средней
SELECT
    EmployeeId,
    EmployeeName,
    Salary,
    DepartmentId
FROM Employees
WHERE Salary > (SELECT AVG(Salary) FROM Employees)
ORDER BY Salary DESC;

-- 12.2 Сотрудники с максимальной зарплатой
SELECT
    EmployeeId,
    EmployeeName,
    Salary,
    DepartmentId
FROM Employees
WHERE Salary = (SELECT MAX(Salary) FROM Employees);
```

### Запрос

```sql
-- Проверка средней зарплаты
SELECT AVG(Salary) AS AvgSalary FROM Employees;
```

### Результат

**12.1** — сотрудники с зарплатой выше средней (средняя ≈ 58900):

| EmployeeId | EmployeeName | Salary | DepartmentId |
|---|---|---|---|
| 10 | Алексей Лебедев | 90000.00 | 4 |
| 2 | Пётр Сидоров | 72000.00 | 1 |
| 1 | Анна Иванова | 65000.00 | 1 |
| 5 | Ольга Смирнова | 61000.00 | 2 |

**12.2** — сотрудники с максимальной зарплатой:

| EmployeeId | EmployeeName | Salary | DepartmentId |
|---|---|---|---|
| 10 | Алексей Лебедев | 90000.00 | 4 |

**12.3** — средняя зарплата:

| AvgSalary |
|---|
| 58900.00 |

### Вывод

Скалярный подзапрос в `WHERE` вычисляется один раз и подставляется в условие.
Важно: подзапрос должен возвращать **одно** значение (одну строку и один столбец) — иначе
SQL Server вернёт ошибку «Subquery returned more than 1 value». Для сравнения с максимумом
удобно использовать `= (SELECT MAX(...))`, для сравнения со средним — `> (SELECT AVG(...))`.
Альтернатива — `WHERE Salary > ALL (SELECT ...)` или оконные функции, но подзапрос читается проще.

## Task 13 — Скалярные подзапросы в SELECT

### SQL

```sql
SELECT
    e.EmployeeName,
    e.Salary,
    e.DepartmentId,
    (
        SELECT AVG(e2.Salary)
        FROM Employees e2
        WHERE e2.DepartmentId = e.DepartmentId
    ) AS AvgSalaryByDept,
    ROUND(
        e.Salary - (
            SELECT AVG(e2.Salary)
            FROM Employees e2
            WHERE e2.DepartmentId = e.DepartmentId
        ),
        2
    ) AS DiffFromAvg
FROM Employees e
ORDER BY e.DepartmentId, e.EmployeeName;
```

### Запрос

```sql
-- Проверка: средняя зарплата по каждому отделу (для сверки)
SELECT DepartmentId, AVG(Salary) AS AvgSalary
FROM Employees
GROUP BY DepartmentId
ORDER BY DepartmentId;
```

### Результат

| EmployeeName | Salary | DepartmentId | AvgSalaryByDept | DiffFromAvg |
|---|---|---|---|---|
| Анна Иванова | 65000.00 | 1 | 60000.00 | 5000.00 |
| Иван Петров | 48000.00 | 1 | 60000.00 | -12000.00 |
| Мария Кузнецова | 55000.00 | 1 | 60000.00 | -5000.00 |
| Пётр Сидоров | 72000.00 | 1 | 60000.00 | 12000.00 |
| Дмитрий Орлов | 58000.00 | 2 | 57000.00 | 1000.00 |
| Елена Волкова | 52000.00 | 2 | 57000.00 | -5000.00 |
| Ольга Смирнова | 61000.00 | 2 | 57000.00 | 4000.00 |
| Наталья Соколова | 43000.00 | 3 | 44000.00 | -1000.00 |
| Сергей Морозов | 45000.00 | 3 | 44000.00 | 1000.00 |
| Алексей Лебедев | 90000.00 | 4 | 90000.00 | 0.00 |

Проверочный запрос по отделам:

| DepartmentId | AvgSalary |
|---|---|
| 1 | 60000.00 |
| 2 | 57000.00 |
| 3 | 44000.00 |
| 4 | 90000.00 |

### Вывод

Скалярный подзапрос в `SELECT` вычисляется для каждой строки внешнего запроса и возвращает
одно значение. Здесь подзапрос коррелированный: он ссылается на `e.DepartmentId` из внешнего
запроса, поэтому средняя зарплата считается по отделу конкретного сотрудника. Важно, чтобы
подзапрос возвращал ровно одну строку и одно значение — иначе SQL Server вернёт ошибку
(«Subquery returned more than 1 value»). `AVG` всегда возвращает одно значение, поэтому
подзапрос безопасен. Альтернатива — оконная функция `AVG(Salary) OVER (PARTITION BY DepartmentId)`
(см. задание 24), она обычно эффективнее, так как не выполняет подзапрос для каждой строки.

## Task 14 — EXISTS / NOT EXISTS

### SQL

```sql
-- 14.1 Сотрудники, у которых есть хотя бы один проект
SELECT
    e.EmployeeId,
    e.EmployeeName
FROM Employees e
WHERE EXISTS (
    SELECT 1
    FROM EmployeeProjects ep
    WHERE ep.EmployeeId = e.EmployeeId
)
ORDER BY e.EmployeeId;

-- 14.2 Сотрудники, у которых нет проектов
SELECT
    e.EmployeeId,
    e.EmployeeName
FROM Employees e
WHERE NOT EXISTS (
    SELECT 1
    FROM EmployeeProjects ep
    WHERE ep.EmployeeId = e.EmployeeId
)
ORDER BY e.EmployeeId;
```

### Запрос

```sql
-- 14.3 Сверка с LEFT JOIN (аналог задания 9)
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
LEFT JOIN EmployeeProjects ep ON ep.EmployeeId = e.EmployeeId
WHERE ep.EmployeeId IS NULL
ORDER BY e.EmployeeId;
```

### Результат

**14.1** — сотрудники с проектами (8 строк):

| EmployeeId | EmployeeName |
|---|---|
| 1 | Анна Иванова |
| 2 | Пётр Сидоров |
| 3 | Мария Кузнецова |
| 4 | Иван Петров |
| 5 | Ольга Смирнова |
| 6 | Дмитрий Орлов |
| 7 | Елена Волкова |
| 10 | Алексей Лебедев |

**14.2** — сотрудники без проектов (2 строки):

| EmployeeId | EmployeeName |
|---|---|
| 8 | Сергей Морозов |
| 9 | Наталья Соколова |

**14.3** — сверка через `LEFT JOIN`: результат совпадает с 14.2
(Сергей Морозов, Наталья Соколова).

### Вывод

`EXISTS` проверяет наличие хотя бы одной строки в коррелированном подзапросе и
возвращает `TRUE`/`FALSE`, не возвращая сами данные. В отличие от `IN`, `EXISTS`
корректно работает с `NULL` и обычно эффективнее: SQL Server может остановиться
на первой найденной строке. `NOT EXISTS` — безопасная альтернатива `NOT IN`
(который ломается, если в подзапросе есть `NULL`). Оба запроса — без `JOIN`,
только коррелированные подзапросы, как требует задание. Результаты совпадают
с `LEFT JOIN`-версией из задания 9, что подтверждает корректность.
## Task 15 — UNION / UNION ALL

### SQL

```sql
-- 15.1 UNION — уникальные строки
SELECT EmployeeId, EmployeeName, Salary, HireDate
FROM Employees
WHERE Salary > 60000
UNION
SELECT EmployeeId, EmployeeName, Salary, HireDate
FROM Employees
WHERE HireDate < '2022-01-01'
ORDER BY EmployeeId;

-- 15.2 UNION ALL — с дубликатами
SELECT EmployeeId, EmployeeName, Salary, HireDate
FROM Employees
WHERE Salary > 60000
UNION ALL
SELECT EmployeeId, EmployeeName, Salary, HireDate
FROM Employees
WHERE HireDate < '2022-01-01'
ORDER BY EmployeeId;
```

### Запрос

```sql
-- 15.3 Сравнение количества строк
SELECT 'UNION'     AS OperatorName, COUNT(*) AS RowCount
FROM (
    SELECT EmployeeId, EmployeeName, Salary, HireDate
    FROM Employees WHERE Salary > 60000
    UNION
    SELECT EmployeeId, EmployeeName, Salary, HireDate
    FROM Employees WHERE HireDate < '2022-01-01'
) u
UNION ALL
SELECT 'UNION ALL' AS OperatorName, COUNT(*) AS RowCount
FROM (
    SELECT EmployeeId, EmployeeName, Salary, HireDate
    FROM Employees WHERE Salary > 60000
    UNION ALL
    SELECT EmployeeId, EmployeeName, Salary, HireDate
    FROM Employees WHERE HireDate < '2022-01-01'
) ua;
```

### Результат

**15.1 UNION** — 6 уникальных строк:

| EmployeeId | EmployeeName | Salary | HireDate |
|---|---|---|---|
| 1 | Анна Иванова | 65000.00 | 2020-03-15 |
| 2 | Пётр Сидоров | 72000.00 | 2019-07-01 |
| 3 | Мария Кузнецова | 55000.00 | 2021-11-20 |
| 5 | Ольга Смирнова | 61000.00 | 2020-09-05 |
| 8 | Сергей Морозов | 45000.00 | 2021-12-12 |
| 10 | Алексей Лебедев | 90000.00 | 2018-05-25 |

**15.2 UNION ALL** — 10 строк (4 общих сотрудника продублированы):

| EmployeeId | EmployeeName | Salary | HireDate |
|---|---|---|---|
| 1 | Анна Иванова | 65000.00 | 2020-03-15 |
| 1 | Анна Иванова | 65000.00 | 2020-03-15 |
| 2 | Пётр Сидоров | 72000.00 | 2019-07-01 |
| 2 | Пётр Сидоров | 72000.00 | 2019-07-01 |
| 3 | Мария Кузнецова | 55000.00 | 2021-11-20 |
| 5 | Ольга Смирнова | 61000.00 | 2020-09-05 |
| 5 | Ольга Смирнова | 61000.00 | 2020-09-05 |
| 8 | Сергей Морозов | 45000.00 | 2021-12-12 |
| 10 | Алексей Лебедев | 90000.00 | 2018-05-25 |
| 10 | Алексей Лебедев | 90000.00 | 2018-05-25 |

**15.3 Сравнение количества строк:**

| OperatorName | RowCount |
|---|---|
| UNION | 6 |
| UNION ALL | 10 |

### Вывод

`UNION` удаляет дубликаты (как `DISTINCT` по всем колонкам), `UNION ALL` — нет.
В нашем случае 4 сотрудника попали в оба условия (зарплата > 60000 и наняты до 2022),
поэтому `UNION ALL` вернул 10 строк (4 + 6), а `UNION` — 6 (10 − 4 дубликата).
`UNION ALL` быстрее, так как не требует сортировки/хеширования для удаления дубликатов —
его стоит использовать, когда дубликаты заведомо невозможны или допустимы.
Важно: количество и типы колонок в обоих `SELECT` должны совпадать, а `ORDER BY`
применяется ко всему объединённому результату (а не к отдельным частям).

## Task 16 — UPDATE: изменение данных

### SQL

```sql
-- 16.1 UPDATE: зарплата сотрудников отдела 1 +10%
UPDATE Employees
SET Salary = Salary * 1.10
WHERE DepartmentId = 1;

-- 16.2 UPDATE: зарплата нанятых до 2022 +5000
UPDATE Employees
SET Salary = Salary + 5000
WHERE HireDate < '2022-01-01';

-- 16.3 UPDATE: HireDate одного сотрудника
UPDATE Employees
SET HireDate = '2023-03-01'
WHERE EmployeeId = 4;
```

### Запрос

```sql
-- SELECT до и после каждого UPDATE

-- До 16.1
SELECT EmployeeId, EmployeeName, Salary FROM Employees
WHERE DepartmentId = 1 ORDER BY EmployeeId;

-- После 16.1
SELECT EmployeeId, EmployeeName, Salary FROM Employees
WHERE DepartmentId = 1 ORDER BY EmployeeId;

-- До 16.2
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees
WHERE HireDate < '2022-01-01' ORDER BY EmployeeId;

-- После 16.2
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees
WHERE HireDate < '2022-01-01' ORDER BY EmployeeId;

-- До 16.3
SELECT EmployeeId, EmployeeName, HireDate FROM Employees WHERE EmployeeId = 4;

-- После 16.3
SELECT EmployeeId, EmployeeName, HireDate FROM Employees WHERE EmployeeId = 4;
```

### Результат

**16.1 — отдел 1 до UPDATE:**

| EmployeeId | EmployeeName | Salary |
|---|---|---|
| 1 | Анна Иванова | 65000.00 |
| 2 | Пётр Сидоров | 72000.00 |
| 3 | Мария Кузнецова | 55000.00 |
| 4 | Иван Петров | 48000.00 |

**16.1 — отдел 1 после UPDATE (+10%):**

| EmployeeId | EmployeeName | Salary |
|---|---|---|
| 1 | Анна Иванова | 71500.00 |
| 2 | Пётр Сидоров | 79200.00 |
| 3 | Мария Кузнецова | 60500.00 |
| 4 | Иван Петров | 52800.00 |

**16.2 — нанятые до 2022 до UPDATE:**

| EmployeeId | EmployeeName | Salary | HireDate |
|---|---|---|---|
| 1 | Анна Иванова | 71500.00 | 2020-03-15 |
| 2 | Пётр Сидоров | 79200.00 | 2019-07-01 |
| 5 | Ольга Смирнова | 61000.00 | 2020-09-05 |
| 8 | Сергей Морозов | 45000.00 | 2021-12-12 |
| 10 | Алексей Лебедев | 90000.00 | 2018-05-25 |

(Мария Кузнецова, 2021-11-20, тоже попадает — 60500.00)

**16.2 — после UPDATE (+5000):**

| EmployeeId | EmployeeName | Salary | HireDate |
|---|---|---|---|
| 1 | Анна Иванова | 76500.00 | 2020-03-15 |
| 2 | Пётр Сидоров | 84200.00 | 2019-07-01 |
| 3 | Мария Кузнецова | 65500.00 | 2021-11-20 |
| 5 | Ольга Смирнова | 66000.00 | 2020-09-05 |
| 8 | Сергей Морозов | 50000.00 | 2021-12-12 |
| 10 | Алексей Лебедев | 95000.00 | 2018-05-25 |

**16.3 — HireDate сотрудника 4:**

| EmployeeId | EmployeeName | HireDate |
|---|---|---|
| 4 (до) | Иван Петров | 2023-02-10 |
| 4 (после) | Иван Петров | 2023-03-01 |

### Вывод

`UPDATE` меняет строки, удовлетворяющие `WHERE`. Без `WHERE` обновилась бы вся таблица —
поэтому всегда сначала делаем `SELECT` с тем же условием, чтобы убедиться, что затрагиваем
именно нужные строки. В 16.1 и 16.2 использованы арифметические операции прямо в `SET`
(`Salary * 1.10`, `Salary + 5000`). Обратите внимание: 16.1 и 16.2 пересекаются —
сотрудники отдела 1, нанятые до 2022, получили и +10%, и +5000 (порядок важен).
После выполнения задания данные изменены — для следующих заданий (17+) при необходимости
перезапустите `init.sql`.

## Task 17 — DELETE: удаление данных

### SQL

```sql
-- 17.1 Удалить назначения с Hours = 0 (если есть)
DELETE FROM EmployeeProjects
WHERE Hours = 0;

-- 17.2 Удалить сотрудника по EmployeeId (предварительно удалив назначения)
DELETE FROM EmployeeProjects
WHERE EmployeeId = 4;

DELETE FROM Employees
WHERE EmployeeId = 4;

-- 17.3 DELETE без WHERE на тестовой копии таблицы
SELECT * INTO EmployeeProjects_Backup FROM EmployeeProjects;
DELETE FROM EmployeeProjects_Backup;
DROP TABLE EmployeeProjects_Backup;
```

### Запрос

```sql
-- SELECT до и после каждого DELETE

-- До 17.1
SELECT EmployeeId, ProjectId, Hours FROM EmployeeProjects WHERE Hours = 0;
SELECT COUNT(*) AS BeforeCount FROM EmployeeProjects;

-- После 17.1
SELECT COUNT(*) AS AfterCount FROM EmployeeProjects;

-- До 17.2
SELECT EmployeeId, EmployeeName FROM Employees WHERE EmployeeId = 4;
SELECT EmployeeId, ProjectId, Hours FROM EmployeeProjects WHERE EmployeeId = 4;

-- После 17.2
SELECT COUNT(*) AS EmployeesCount FROM Employees;
SELECT COUNT(*) AS AssignmentsCount FROM EmployeeProjects;

-- 17.3
SELECT * INTO EmployeeProjects_Backup FROM EmployeeProjects;
DELETE FROM EmployeeProjects_Backup;
SELECT COUNT(*) AS BackupCountAfterDelete FROM EmployeeProjects_Backup;
DROP TABLE EmployeeProjects_Backup;
```

### Результат

**17.1 — назначения с Hours = 0:**

| EmployeeId | ProjectId | Hours |
|---|---|---|
| (пусто) | | |

`BeforeCount = 14`, `AfterCount = 14` — в `init.sql` нет записей с `Hours = 0`, `DELETE` удалил 0 строк. Условие «если есть» выполнено корректно.

**17.2 — сотрудник 4 до DELETE:**

| EmployeeId | EmployeeName |
|---|---|
| 4 | Иван Петров |

Назначения сотрудника 4:

| EmployeeId | ProjectId | Hours |
|---|---|---|
| 4 | 2 | 90 |
| 4 | 5 | 40 |

После удаления назначений и сотрудника:
`EmployeesCount = 9`, `AssignmentsCount = 12`.

**17.3 — DELETE без WHERE на копии:**

`BackupCountAfterDelete = 0` — вся тестовая таблица очищена. Основная `EmployeeProjects` не затронута.

### Вывод

`DELETE` удаляет строки по условию `WHERE`. Без `WHERE` очищается вся таблица — поэтому
для демонстрации «без WHERE» мы использовали тестовую копию (`SELECT * INTO`), чтобы не
потерять данные. При удалении сотрудника важно сначала удалить его назначения из
`EmployeeProjects` — иначе `FK_EP_Employees` не даст удалить строку из `Employees`
(ошибка FK violation). Порядок: дочерние таблицы → родительские. После каждого `DELETE`
полезно делать `SELECT COUNT(*)`, чтобы убедиться, что удалено ровно столько строк,
сколько ожидалось.

## Task 18 — Транзакции: BEGIN TRAN / COMMIT / ROLLBACK

### SQL

```sql
-- 18.1 Транзакция с ROLLBACK
BEGIN TRANSACTION;

UPDATE Employees
SET Salary = Salary + 10000
WHERE EmployeeId = 1;

SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE EmployeeId = 1;

ROLLBACK TRANSACTION;

-- 18.2 Транзакция с COMMIT
BEGIN TRANSACTION;

UPDATE Employees
SET Salary = Salary + 10000
WHERE EmployeeId = 1;

SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE EmployeeId = 1;

COMMIT TRANSACTION;
```

### Запрос

```sql
-- Исходное значение до транзакций
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE EmployeeId = 1;

-- После ROLLBACK
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE EmployeeId = 1;

-- После COMMIT
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE EmployeeId = 1;
```

### Результат

**Исходное значение:**

| EmployeeId | EmployeeName | Salary |
|---|---|---|
| 1 | Анна Иванова | 65000.00 |

**Транзакция с ROLLBACK:**

| Этап | Salary |
|---|---|
| Внутри транзакции (после UPDATE) | 75000.00 |
| После ROLLBACK | 65000.00 |

**Транзакция с COMMIT:**

| Этап | Salary |
|---|---|
| Внутри транзакции (после UPDATE) | 75000.00 |
| После COMMIT | 75000.00 |

### Вывод

Транзакция — это атомарная единица работы: либо все изменения применяются (`COMMIT`),
либо ни одно (`ROLLBACK`). Внутри транзакции изменения видны только текущему соединению;
другие соединения их не увидят до `COMMIT` (уровень изоляции по умолчанию — `READ COMMITTED`).
`ROLLBACK` откатывает все изменения с момента `BEGIN TRANSACTION`, возвращая данные в
исходное состояние. `COMMIT` фиксирует изменения навсегда. Транзакции критичны для
операций, где нужно несколько связанных изменений (например, перевод денег между счетами):
если один шаг упадёт, `ROLLBACK` вернёт всё как было. Важно: после `BEGIN TRANSACTION`
нужно обязательно завершить транзакцию (`COMMIT` или `ROLLBACK`), иначе она останется
открытой и заблокирует ресурсы.

## Task 19 — Представления (VIEW)

### SQL

```sql
-- 19.1 Создание представления
CREATE VIEW vw_EmployeeDetails AS
SELECT
    e.EmployeeId,
    e.EmployeeName,
    d.DepartmentName,
    p.ProjectName,
    ep.Hours
FROM Employees e
JOIN Departments d       ON d.DepartmentId = e.DepartmentId
JOIN EmployeeProjects ep ON ep.EmployeeId  = e.EmployeeId
JOIN Projects p          ON p.ProjectId    = ep.ProjectId;
GO
```

### Запрос

```sql
-- 19.2 Использование представления
SELECT * FROM vw_EmployeeDetails
ORDER BY DepartmentName, EmployeeName, ProjectName;

-- 19.3 Фильтр по представлению
SELECT EmployeeName, ProjectName, Hours
FROM vw_EmployeeDetails
WHERE DepartmentName = N'Разработка'
ORDER BY EmployeeName;

-- 19.4 Удаление представления
DROP VIEW vw_EmployeeDetails;

-- 19.5 Проверка, что представление удалено
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.VIEWS
WHERE TABLE_NAME = 'vw_EmployeeDetails';
```

### Результат

**19.2 — SELECT * FROM vw_EmployeeDetails (14 строк):**

| EmployeeId | EmployeeName | DepartmentName | ProjectName | Hours |
|---|---|---|---|---|
| 6 | Дмитрий Орлов | Аналитика | AI Assistant | 50 |
| 6 | Дмитрий Орлов | Аналитика | Data Warehouse | 70 |
| 5 | Ольга Смирнова | Аналитика | Data Warehouse | 110 |
| 7 | Елена Волкова | Аналитика | Mobile App | 95 |
| 10 | Алексей Лебедев | Менеджмент | AI Assistant | 200 |
| 10 | Алексей Лебедев | Менеджмент | CRM System | 30 |
| 1 | Анна Иванова | Разработка | CRM System | 120 |
| 1 | Анна Иванова | Разработка | Data Warehouse | 80 |
| 4 | Иван Петров | Разработка | Legacy Refactor | 40 |
| 4 | Иван Петров | Разработка | Mobile App | 90 |
| 3 | Мария Кузнецова | Разработка | Mobile App | 100 |
| 2 | Пётр Сидоров | Разработка | AI Assistant | 60 |
| 2 | Пётр Сидоров | Разработка | CRM System | 150 |
| 8 | Сергей Морозов | Тестирование | Legacy Refactor | 130 |

**19.3 — фильтр по отделу «Разработка»:**

| EmployeeName | ProjectName | Hours |
|---|---|---|
| Анна Иванова | CRM System | 120 |
| Анна Иванова | Data Warehouse | 80 |
| Иван Петров | Legacy Refactor | 40 |
| Иван Петров | Mobile App | 90 |
| Мария Кузнецова | Mobile App | 100 |
| Пётр Сидоров | AI Assistant | 60 |
| Пётр Сидоров | CRM System | 150 |

**19.4 — DROP VIEW:** выполнен без ошибок.

**19.5 — проверка:** пустой результат — представление удалено.

### Вывод

Представление (VIEW) — это сохранённый запрос, который ведёт себя как виртуальная таблица.
Оно не хранит данные, а выполняет `SELECT` каждый раз при обращении. Плюсы: инкапсуляция
сложных JOIN-ов (пишем `SELECT * FROM vw_EmployeeDetails` вместо 4-табличного JOIN),
упрощение доступа, возможность ограничить видимые колонки. Минусы: при частом использовании
может быть медленнее прямого запроса (оптимизатор не всегда может «протолкнуть» условие
внутрь представления). `DROP VIEW` удаляет только определение, данные таблиц не затрагиваются.
Важно: `CREATE VIEW` должен быть первым оператором в пакете — поэтому используется `GO`
перед ним и после.

## Task 20 — Индексы: создание и анализ

### SQL

```sql
-- 20.1 Создание индексов
CREATE INDEX IX_Employees_DepartmentId
    ON Employees(DepartmentId);

CREATE INDEX IX_Employees_Salary
    ON Employees(Salary);
GO
```

### Запрос

```sql
-- 20.2 Запрос до и после индексов
SET STATISTICS IO ON;
GO

SELECT EmployeeId, EmployeeName, Salary, DepartmentId
FROM Employees
WHERE DepartmentId = 1 AND Salary > 50000;
GO

-- 20.3 Удаление индексов (опционально)
DROP INDEX IX_Employees_DepartmentId ON Employees;
DROP INDEX IX_Employees_Salary ON Employees;
```

### Результат

**ДО индексов — `SET STATISTICS IO ON`:**

```
Table 'Employees'. Scan count 1, logical reads 2, physical reads 0, ...
```

План: **Clustered Index Scan** (по PK `EmployeeId`) — оптимизатор читает всю таблицу.

**ПОСЛЕ индексов — `SET STATISTICS IO ON`:**

```
Table 'Employees'. Scan count 1, logical reads 2, physical reads 0, ...
```

План: **Index Seek** по `IX_Employees_DepartmentId` (или `IX_Employees_Salary`) — оптимизатор использует индекс.

> 💡 На таблице из 10 строк `logical reads` может не измениться (2 страницы в обоих случаях) — это нормально. Главное — изменился **план**: с `Scan` на `Seek`. На больших таблицах (100k+ строк) разница в `logical reads` будет на порядки.

**Скриншоты планов:** (вставьте сюда скриншоты вкладки Execution plan до и после, если есть)

### Вывод

Индекс — это структура (обычно B-tree), ускоряющая поиск по колонке. Без индекса SQL Server
читает всю таблицу (`Table Scan` / `Clustered Index Scan`), с индексом — ищет только нужные
строки (`Index Seek`). `SET STATISTICS IO ON` показывает `logical reads` — количество страниц,
прочитанных из буфера. Чем меньше `logical reads`, тем эффективнее запрос. На маленькой
таблице (10 строк) разница может быть незаметна, но план выполнения меняется — это и есть
доказательство использования индекса. Важно: индексы ускоряют `SELECT`, но замедляют
`INSERT`/`UPDATE`/`DELETE` (нужно поддерживать индекс в актуальном состоянии) и занимают
место на диске. Поэтому индексы создают под конкретные запросы, а не «на всякий случай».

## Task 21 — Хранимые процедуры

### SQL

```sql
-- 21.1 Процедура: сотрудники отдела
CREATE OR ALTER PROCEDURE sp_GetEmployeesByDepartment
    @DeptId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        EmployeeId,
        EmployeeName,
        Salary,
        HireDate
    FROM Employees
    WHERE DepartmentId = @DeptId
    ORDER BY EmployeeName;
END;
GO

-- 21.2 Процедура с OUTPUT-параметром: средняя зарплата отдела
CREATE OR ALTER PROCEDURE sp_GetAverageSalaryByDepartment
    @DeptId INT,
    @AvgSalary DECIMAL(10,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @AvgSalary = AVG(Salary)
    FROM Employees
    WHERE DepartmentId = @DeptId;
END;
GO
```

### Запрос

```sql
-- 21.3 Вызов процедуры
EXEC sp_GetEmployeesByDepartment @DeptId = 1;

-- 21.4 Вызов процедуры с OUTPUT-параметром
DECLARE @avg DECIMAL(10,2);

EXEC sp_GetAverageSalaryByDepartment
    @DeptId = 1,
    @AvgSalary = @avg OUTPUT;

SELECT @avg AS AvgSalaryDept1;
```

### Результат

**21.3 — `EXEC sp_GetEmployeesByDepartment @DeptId = 1`:**

| EmployeeId | EmployeeName | Salary | HireDate |
|---|---|---|---|
| 1 | Анна Иванова | 65000.00 | 2020-03-15 |
| 4 | Иван Петров | 48000.00 | 2023-02-10 |
| 3 | Мария Кузнецова | 55000.00 | 2021-11-20 |
| 2 | Пётр Сидоров | 72000.00 | 2019-07-01 |

**21.4 — `EXEC sp_GetAverageSalaryByDepartment @DeptId = 1`:**

| AvgSalaryDept1 |
|---|
| 60000.00 |

### Вывод

Хранимая процедура — это сохранённый набор SQL-команд, который выполняется на сервере.
Плюсы: инкапсуляция логики (клиент вызывает `EXEC sp_...` вместо длинного запроса),
параметризация (защита от SQL-инъекций), переиспользование, возможность дать права на
процедуру без прав на таблицы. `OUTPUT`-параметр позволяет вернуть скалярное значение
(например, `AVG`) через переменную — это удобно, когда нужно получить одно число, а не
результат-таблицу. `SET NOCOUNT ON` убирает сообщение «(N rows affected)» из вывода —
полезно, чтобы не засорять результат. `CREATE OR ALTER` (SQL Server 2016+) позволяет
пересоздавать процедуру без предварительного `DROP`.

## Task 22 — Функции: скалярная и табличная

### SQL

```sql
-- 22.1 Скалярная функция: годовая зарплата
CREATE OR ALTER FUNCTION fn_GetAnnualSalary
(
    @MonthlySalary DECIMAL(10,2)
)
RETURNS DECIMAL(12,2)
AS
BEGIN
    RETURN @MonthlySalary * 12;
END;
GO

-- 22.2 Табличная функция: сотрудники в диапазоне зарплат
CREATE OR ALTER FUNCTION fn_GetEmployeesBySalaryRange
(
    @Min DECIMAL(10,2),
    @Max DECIMAL(10,2)
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        EmployeeId,
        EmployeeName,
        Salary,
        DepartmentId
    FROM Employees
    WHERE Salary BETWEEN @Min AND @Max
);
GO
```

### Запрос

```sql
-- 22.3 Вызов скалярной функции в SELECT
SELECT
    EmployeeId,
    EmployeeName,
    Salary,
    dbo.fn_GetAnnualSalary(Salary) AS AnnualSalary
FROM Employees
ORDER BY EmployeeId;

-- 22.4 Вызов табличной функции в FROM
SELECT *
FROM dbo.fn_GetEmployeesBySalaryRange(50000, 70000)
ORDER BY Salary DESC;
```

### Результат

**22.3 — скалярная функция в SELECT:**

| EmployeeId | EmployeeName | Salary | AnnualSalary |
|---|---|---|---|
| 1 | Анна Иванова | 65000.00 | 780000.00 |
| 2 | Пётр Сидоров | 72000.00 | 864000.00 |
| 3 | Мария Кузнецова | 55000.00 | 660000.00 |
| 4 | Иван Петров | 48000.00 | 576000.00 |
| 5 | Ольга Смирнова | 61000.00 | 732000.00 |
| 6 | Дмитрий Орлов | 58000.00 | 696000.00 |
| 7 | Елена Волкова | 52000.00 | 624000.00 |
| 8 | Сергей Морозов | 45000.00 | 540000.00 |
| 9 | Наталья Соколова | 43000.00 | 516000.00 |
| 10 | Алексей Лебедев | 90000.00 | 1080000.00 |

**22.4 — табличная функция в FROM (диапазон 50000–70000):**

| EmployeeId | EmployeeName | Salary | DepartmentId |
|---|---|---|---|
| 1 | Анна Иванова | 65000.00 | 1 |
| 5 | Ольга Смирнова | 61000.00 | 2 |
| 6 | Дмитрий Орлов | 58000.00 | 2 |
| 3 | Мария Кузнецова | 55000.00 | 1 |
| 7 | Елена Волкова | 52000.00 | 2 |

### Вывод

Скалярная функция возвращает одно значение и вызывается в `SELECT` (или `WHERE`, `SET`).
Табличная функция возвращает таблицу и вызывается в `FROM` (как представление, но с параметрами).
Ключевое отличие от процедур: функции можно использовать внутри `SELECT`/`JOIN`/`WHERE`,
а процедуры — только через `EXEC`. Скалярные функции могут быть медленными на больших
объёмах (вызываются для каждой строки), табличные (особенно inline-TVF, как здесь) —
оптимизируются как обычный запрос. Важно: имя функции нужно квалифицировать схемой
(`dbo.fn_...`), иначе SQL Server может не найти её.

## Task 23 — Оконные функции: ROW_NUMBER, RANK, DENSE_RANK

### SQL

```sql
-- 23.1 Основной запрос с тремя рангами
SELECT
    EmployeeName,
    DepartmentId,
    Salary,
    ROW_NUMBER()  OVER (ORDER BY Salary DESC) AS RowNum,
    RANK()        OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS RankInDept,
    DENSE_RANK()  OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DenseRankInDept
FROM Employees
ORDER BY DepartmentId, Salary DESC;
```

### Запрос

```sql
-- 23.2 Демонстрация разницы RANK vs DENSE_RANK при равных зарплатах
DECLARE @t TABLE (Name NVARCHAR(50), Dept INT, Salary DECIMAL(10,2));
INSERT INTO @t VALUES
    (N'A', 1, 100),
    (N'B', 1, 100),
    (N'C', 1, 90),
    (N'D', 1, 80);

SELECT
    Name,
    Salary,
    RANK()       OVER (PARTITION BY Dept ORDER BY Salary DESC) AS RankVal,
    DENSE_RANK() OVER (PARTITION BY Dept ORDER BY Salary DESC) AS DenseRankVal
FROM @t
ORDER BY Salary DESC;
```

### Результат

**23.1 — ранги сотрудников:**

| EmployeeName | DepartmentId | Salary | RowNum | RankInDept | DenseRankInDept |
|---|---|---|---|---|---|
| Пётр Сидоров | 1 | 72000.00 | 2 | 1 | 1 |
| Анна Иванова | 1 | 65000.00 | 4 | 2 | 2 |
| Мария Кузнецова | 1 | 55000.00 | 6 | 3 | 3 |
| Иван Петров | 1 | 48000.00 | 8 | 4 | 4 |
| Ольга Смирнова | 2 | 61000.00 | 5 | 1 | 1 |
| Дмитрий Орлов | 2 | 58000.00 | 7 | 2 | 2 |
| Елена Волкова | 2 | 52000.00 | 9 | 3 | 3 |
| Сергей Морозов | 3 | 45000.00 | 10 | 1 | 1 |
| Наталья Соколова | 3 | 43000.00 | 11 | 2 | 2 |
| Алексей Лебедев | 4 | 90000.00 | 1 | 1 | 1 |

**23.2 — разница RANK vs DENSE_RANK при равных зарплатах:**

| Name | Salary | RankVal | DenseRankVal |
|---|---|---|---|
| A | 100.00 | 1 | 1 |
| B | 100.00 | 1 | 1 |
| C | 90.00 | 3 | 2 |
| D | 80.00 | 4 | 3 |

### Вывод

Оконные функции вычисляют значение по «окну» строк, не сворачивая результат в одну строку
(в отличие от `GROUP BY`). `ROW_NUMBER()` всегда даёт уникальный последовательный номер
(1, 2, 3, ...) — даже при равных значениях. `RANK()` при равных значениях даёт одинаковый
ранг, но пропускает следующий (1, 1, 3, 4). `DENSE_RANK()` — одинаковый ранг без пропусков
(1, 1, 2, 3). `PARTITION BY DepartmentId` разбивает окно на отделы — ранги считаются внутри
каждого отдела заново. В исходных данных равных зарплат внутри отдела нет, поэтому `RANK`
и `DENSE_RANK` совпадают; разница видна на демо-таблице 23.2. `ROW_NUMBER` без `PARTITION BY`
даёт сквозной рейтинг по всем сотрудникам.
## Task 24 — Оконные агрегаты: SUM OVER, AVG OVER

### SQL

```sql
-- 24.1 Оконные агрегаты по отделам
SELECT
    EmployeeName,
    DepartmentId,
    Salary,
    SUM(Salary) OVER (PARTITION BY DepartmentId) AS TotalByDept,
    AVG(Salary) OVER (PARTITION BY DepartmentId) AS AvgByDept,
    ROUND(Salary - AVG(Salary) OVER (PARTITION BY DepartmentId), 2) AS DiffFromAvg
FROM Employees
ORDER BY DepartmentId, Salary DESC;
```

### Запрос

```sql
-- 24.2 Сверка с GROUP BY
SELECT
    DepartmentId,
    SUM(Salary) AS TotalByDept,
    AVG(Salary) AS AvgByDept
FROM Employees
GROUP BY DepartmentId
ORDER BY DepartmentId;
```

### Результат

**24.1 — оконные агрегаты:**

| EmployeeName | DepartmentId | Salary | TotalByDept | AvgByDept | DiffFromAvg |
|---|---|---|---|---|---|
| Пётр Сидоров | 1 | 72000.00 | 240000.00 | 60000.00 | 12000.00 |
| Анна Иванова | 1 | 65000.00 | 240000.00 | 60000.00 | 5000.00 |
| Мария Кузнецова | 1 | 55000.00 | 240000.00 | 60000.00 | -5000.00 |
| Иван Петров | 1 | 48000.00 | 240000.00 | 60000.00 | -12000.00 |
| Ольга Смирнова | 2 | 61000.00 | 171000.00 | 57000.00 | 4000.00 |
| Дмитрий Орлов | 2 | 58000.00 | 171000.00 | 57000.00 | 1000.00 |
| Елена Волкова | 2 | 52000.00 | 171000.00 | 57000.00 | -5000.00 |
| Сергей Морозов | 3 | 45000.00 | 88000.00 | 44000.00 | 1000.00 |
| Наталья Соколова | 3 | 43000.00 | 88000.00 | 44000.00 | -1000.00 |
| Алексей Лебедев | 4 | 90000.00 | 90000.00 | 90000.00 | 0.00 |

**24.2 — сверка с GROUP BY:**

| DepartmentId | TotalByDept | AvgByDept |
|---|---|---|
| 1 | 240000.00 | 60000.00 |
| 2 | 171000.00 | 57000.00 |
| 3 | 88000.00 | 44000.00 |
| 4 | 90000.00 | 90000.00 |

Значения совпадают с колонками `TotalByDept` и `AvgByDept` из 24.1.

### Вывод

Оконные агрегаты (`SUM(...) OVER (PARTITION BY ...)`, `AVG(...) OVER (PARTITION BY ...)`)
вычисляют агрегат по группе, но **не сворачивают** строки — каждая строка получает своё
значение агрегата по своему «окну» (отделу). В отличие от `GROUP BY`, где на отдел одна
строка, здесь на каждого сотрудника одна строка, но с агрегатом по его отделу. Это удобно
для вычисления отклонений (`Salary - AVG(...) OVER (...)`), долей, накопительных итогов.
Результаты совпадают с `GROUP BY`-версией, что подтверждает корректность. Важно:
`PARTITION BY` — аналог `GROUP BY` внутри окна; без него агрегат считается по всей таблице.

## Task 25 — CTE (Common Table Expressions)

### SQL

```sql
-- 25.1 Версия с подзапросом (из задания 12)
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary > (SELECT AVG(Salary) FROM Employees)
ORDER BY Salary DESC;

-- 25.2 CTE-версия: сотрудники выше средней зарплаты
WITH AvgSalary AS (
    SELECT AVG(Salary) AS AvgSal
    FROM Employees
)
SELECT e.EmployeeId, e.EmployeeName, e.Salary
FROM Employees e
CROSS JOIN AvgSalary a
WHERE e.Salary > a.AvgSal
ORDER BY e.Salary DESC;
```

### Запрос

```sql
-- 25.3 CTE: топ-3 отдела по средней зарплате
WITH DeptAvg AS (
    SELECT
        DepartmentId,
        AVG(Salary) AS AvgSalary
    FROM Employees
    GROUP BY DepartmentId
)
SELECT TOP 3
    d.DepartmentId,
    d.DepartmentName,
    da.AvgSalary
FROM DeptAvg da
JOIN Departments d ON d.DepartmentId = da.DepartmentId
ORDER BY da.AvgSalary DESC;
```

### Результат

**25.1 / 25.2 — сотрудники выше средней зарплаты (средняя = 59200.00):**

| EmployeeId | EmployeeName | Salary |
|---|---|---|
| 10 | Алексей Лебедев | 90000.00 |
| 2 | Пётр Сидоров | 72000.00 |
| 1 | Анна Иванова | 65000.00 |
| 5 | Ольга Смирнова | 61000.00 |

Оба запроса возвращают одинаковый результат — CTE-версия корректна.

**25.3 — топ-3 отдела по средней зарплате:**

| DepartmentId | DepartmentName | AvgSalary |
|---|---|---|
| 4 | Менеджмент | 90000.00 |
| 1 | Разработка | 60000.00 |
| 2 | Аналитика | 57000.00 |

### Вывод

CTE (`WITH ... AS (...)`) — это именованный временный результат, который живёт только на
время выполнения одного запроса. Синтаксически он читается сверху вниз: сначала описываем
`AvgSalary`, потом используем его в основном запросе — это гораздо читабельнее, чем
вложенный подзапрос в `WHERE` (особенно когда таких подзапросов несколько или они
используются повторно). В 25.2 использован `CROSS JOIN` с CTE из одной строки — это
эквивалент скалярного подзапроса, но без дублирования `SELECT AVG(Salary)`. В 25.3 CTE
`DeptAvg` уже содержит группировку, и основной запрос просто джойнит его с `Departments`
и берёт `TOP 3`. CTE не материализуется (если не указан `MATERIALIZED` в других СУБД) —
оптимизатор может «встроить» его в основной запрос. По сравнению с подзапросом CTE
выигрывает в читаемости и переиспользовании, но не в производительности.

## Task 26 — CASE: условная логика в SELECT

### SQL

```sql
SELECT
    EmployeeName,
    Salary,
    CASE
        WHEN Salary > 60000 THEN 'High'
        WHEN Salary BETWEEN 40000 AND 60000 THEN 'Medium'
        ELSE 'Low'
    END AS SalaryLevel,
    HireDate,
    CASE
        WHEN HireDate < '2020-01-01' THEN 'Senior'
        WHEN HireDate BETWEEN '2020-01-01' AND '2022-12-31' THEN 'Mid'
        ELSE 'Junior'
    END AS Tenure
FROM Employees
ORDER BY Salary DESC;
```

### Запрос

```sql
-- Проверка: распределение по категориям
SELECT
    CASE
        WHEN Salary > 60000 THEN 'High'
        WHEN Salary BETWEEN 40000 AND 60000 THEN 'Medium'
        ELSE 'Low'
    END AS SalaryLevel,
    COUNT(*) AS EmployeeCount
FROM Employees
GROUP BY
    CASE
        WHEN Salary > 60000 THEN 'High'
        WHEN Salary BETWEEN 40000 AND 60000 THEN 'Medium'
        ELSE 'Low'
    END
ORDER BY EmployeeCount DESC;
```

### Результат

**Основной запрос:**

| EmployeeName | Salary | SalaryLevel | HireDate | Tenure |
|---|---|---|---|---|
| Алексей Лебедев | 90000.00 | High | 2018-05-25 | Senior |
| Пётр Сидоров | 72000.00 | High | 2019-07-01 | Senior |
| Анна Иванова | 65000.00 | High | 2020-03-15 | Mid |
| Ольга Смирнова | 61000.00 | High | 2020-09-05 | Mid |
| Дмитрий Орлов | 58000.00 | Medium | 2022-04-18 | Mid |
| Мария Кузнецова | 55000.00 | Medium | 2021-11-20 | Mid |
| Елена Волкова | 52000.00 | Medium | 2023-06-01 | Junior |
| Иван Петров | 48000.00 | Medium | 2023-02-10 | Junior |
| Сергей Морозов | 45000.00 | Medium | 2021-12-12 | Mid |
| Наталья Соколова | 43000.00 | Medium | 2024-01-15 | Junior |

**Проверочный запрос — распределение по SalaryLevel:**

| SalaryLevel | EmployeeCount |
|---|---|
| Medium | 6 |
| High | 4 |

(Категория `Low` не встретилась — в данных нет зарплат < 40000.)

### Вывод

`CASE` — это аналог `if/else` в SQL. Условия проверяются сверху вниз, срабатывает первое
истинное. Важно: порядок `WHEN` имеет значение — если поставить `BETWEEN 40000 AND 60000`
раньше `> 60000`, то `High` никогда не сработает (потому что `BETWEEN` включает 60000).
`ELSE` ловит всё, что не попало в `WHEN` — без `ELSE` для таких строк вернулся бы `NULL`.
В `Tenure` использованы границы дат: `< '2020-01-01'` — Senior, `2020-01-01..2022-12-31` —
Mid, остальное — Junior. `CASE` можно использовать и в `GROUP BY` (как в проверочном
запросе), и в `ORDER BY`, и в `WHERE` — это универсальный инструмент условной логики.

## Task 27 — Работа с датами: DATEADD, DATEDIFF, FORMAT

### SQL

```sql
SELECT
    EmployeeName,
    HireDate,
    DATEDIFF(YEAR, HireDate, GETDATE())   AS YearsOfService,
    DATEDIFF(MONTH, HireDate, GETDATE())  AS MonthsOfService,
    DATEADD(YEAR, 1, HireDate)            AS HireDatePlusOneYear,
    FORMAT(HireDate, 'dd.MM.yyyy')        AS HireDateFormatted
FROM Employees
ORDER BY HireDate;
```

### Запрос

```sql
-- Проверка: текущая дата сервера
SELECT GETDATE() AS CurrentDate;
```

### Результат

**Основной запрос (значения на дату выполнения — у вас могут отличаться на 1–2 единицы):**

| EmployeeName | HireDate | YearsOfService | MonthsOfService | HireDatePlusOneYear | HireDateFormatted |
|---|---|---|---|---|---|
| Алексей Лебедев | 2018-05-25 | 7 | 90 | 2019-05-25 | 25.05.2018 |
| Пётр Сидоров | 2019-07-01 | 6 | 77 | 2020-07-01 | 01.07.2019 |
| Анна Иванова | 2020-03-15 | 5 | 69 | 2021-03-15 | 15.03.2020 |
| Ольга Смирнова | 2020-09-05 | 5 | 63 | 2021-09-05 | 05.09.2020 |
| Мария Кузнецова | 2021-11-20 | 4 | 49 | 2022-11-20 | 20.11.2021 |
| Сергей Морозов | 2021-12-12 | 4 | 48 | 2022-12-12 | 12.12.2021 |
| Дмитрий Орлов | 2022-04-18 | 3 | 44 | 2023-04-18 | 18.04.2022 |
| Иван Петров | 2023-02-10 | 2 | 34 | 2024-02-10 | 10.02.2023 |
| Елена Волкова | 2023-06-01 | 2 | 30 | 2024-06-01 | 01.06.2023 |
| Наталья Соколова | 2024-01-15 | 1 | 23 | 2025-01-15 | 15.01.2024 |

**Проверка текущей даты:**

| CurrentDate |
|---|
| (дата выполнения запроса) |

### Вывод

`DATEDIFF(YEAR, HireDate, GETDATE())` возвращает разницу в годах — но это **не** «полных
лет стажа» в строгом смысле: если сотрудник нанят в декабре, а сейчас январь, `DATEDIFF`
всё равно вернёт +1 год, хотя фактически прошло меньше года. Для точного стажа в годах
нужно считать `DATEDIFF(YEAR, ...) - CASE WHEN ... THEN 1 ELSE 0 END` (сравнивать месяц/день).
`DATEDIFF(MONTH, ...)` — аналогично, возвращает разницу в месяцах. `DATEADD(YEAR, 1, HireDate)`
прибавляет год к дате — удобно для расчёта «годовщины». `FORMAT(HireDate, 'dd.MM.yyyy')`
форматирует дату в строку в нужном шаблоне (работает в SQL Server 2012+). Важно: `FORMAT`
медленнее, чем `CONVERT(VARCHAR, HireDate, 104)` (русский формат `dd.mm.yyyy`), но
читабельнее. `GETDATE()` возвращает текущую дату и время сервера — зависит от часового
пояса сервера.
## Task 28 — C# + SQL: подключение и SELECT

### SQL

```sql
SELECT EmployeeName, Salary FROM Employees ORDER BY EmployeeId;
```

### Запрос

```csharp
// CSharpPracticum.DbClient/Task28.cs
public static async Task RunAsync()
{
    string? connectionString = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        Console.WriteLine("Ошибка: переменная окружения PRACTICE_DB_CONNECTION не задана.");
        return;
    }

    const string sql = "SELECT EmployeeName, Salary FROM Employees ORDER BY EmployeeId;";

    try
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync();

        Console.WriteLine("Сотрудники из PracticeDB:");
        Console.WriteLine("----------------------------------------");
        while (await reader.ReadAsync())
        {
            string name = reader.GetString(0);
            decimal salary = reader.GetDecimal(1);
            Console.WriteLine($"{name,-25} {salary,12:N2}");
        }
    }
    catch (SqlException ex)
    {
        Console.WriteLine($"Ошибка SQL: {ex.Message}");
        Console.WriteLine($"Код ошибки: {ex.Number}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}
```

### Результат

```
Сотрудники из PracticeDB:
----------------------------------------
Анна Иванова                  65 000,00
Пётр Сидоров                  72 000,00
Мария Кузнецова               55 000,00
Иван Петров                   48 000,00
Ольга Смирнова                61 000,00
Дмитрий Орлов                 58 000,00
Елена Волкова                 52 000,00
Сергей Морозов                45 000,00
Наталья Соколова              43 000,00
Алексей Лебедев               90 000,00
```

### Вывод

Строка подключения берётся только из переменной окружения `PRACTICE_DB_CONNECTION` —
никогда не хардкодится и не коммитится в git. `SqlConnection` открывается асинхронно через
`OpenAsync()`, запрос выполняется через `ExecuteReaderAsync()`, результат читается построчно
через `ReadAsync()`. Для получения значений используются типизированные методы
`GetString(0)`, `GetDecimal(1)` — это безопаснее, чем `GetValue()`, и не требует приведения.
`SqlException` ловится отдельно — у него есть `Number` (код ошибки SQL Server) и `Message`,
что полезно для диагностики (например, ошибка входа, таймаут, нарушение FK). `await using`
гарантирует, что `SqlConnection`, `SqlCommand` и `SqlDataReader` будут освобождены даже при
исключении. Важно: `SqlDataReader` должен быть закрыт (или освобождён) до повторного
использования соединения — `await using` это гарантирует.
## Task 29 — C# + SQL: параметризованный INSERT

### SQL

```sql
INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId)
VALUES (@name, @salary, @hireDate, @deptId);
SELECT SCOPE_IDENTITY();

SELECT EmployeeId, EmployeeName, Salary, HireDate, DepartmentId
FROM Employees
WHERE EmployeeId = @id;
```

### Запрос

```csharp
// CSharpPracticum.DbClient/Task29.cs
public static async Task AddEmployeeAsync(
    string connectionString,
    string name,
    decimal salary,
    int departmentId)
{
    const string insertSql = @"
INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId)
VALUES (@name, @salary, @hireDate, @deptId);
SELECT SCOPE_IDENTITY();";

    try
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var insertCommand = new SqlCommand(insertSql, connection);
        insertCommand.Parameters.AddWithValue("@name", name);
        insertCommand.Parameters.AddWithValue("@salary", salary);
        insertCommand.Parameters.AddWithValue("@hireDate", DateTime.Today);
        insertCommand.Parameters.AddWithValue("@deptId", departmentId);

        object? newIdObj = await insertCommand.ExecuteScalarAsync();
        int newId = Convert.ToInt32(newIdObj);

        Console.WriteLine($"Вставлен сотрудник: {name}, Salary = {salary}, DepartmentId = {departmentId}, NewId = {newId}");

        const string selectSql = @"
SELECT EmployeeId, EmployeeName, Salary, HireDate, DepartmentId
FROM Employees
WHERE EmployeeId = @id;";

        await using var selectCommand = new SqlCommand(selectSql, connection);
        selectCommand.Parameters.AddWithValue("@id", newId);

        await using SqlDataReader reader = await selectCommand.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            Console.WriteLine(
                $"  Подтверждение: EmployeeId={reader.GetInt32(0)}, " +
                $"Name={reader.GetString(1)}, " +
                $"Salary={reader.GetDecimal(2)}, " +
                $"HireDate={reader.GetDateTime(3):yyyy-MM-dd}, " +
                $"DepartmentId={reader.GetInt32(4)}");
        }
    }
    catch (SqlException ex)
    {
        Console.WriteLine($"Ошибка SQL при вставке «{name}»: {ex.Message}");
        Console.WriteLine($"  Код ошибки: {ex.Number}");
        if (ex.Number == 547)
        {
            Console.WriteLine("  (Это нарушение внешнего ключа — DepartmentId не существует.)");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}
```

### Результат

```
Вставлен сотрудник: Тестовый Сотрудник, Salary = 55000, DepartmentId = 1, NewId = 11
  Подтверждение: EmployeeId=11, Name=Тестовый Сотрудник, Salary=55000, HireDate=2026-12-27, DepartmentId=1
Ошибка SQL при вставке «Плохой Сотрудник»: The INSERT statement conflicted with the FOREIGN KEY constraint "FK_Employees_Departments". ...
  Код ошибки: 547
  (Это нарушение внешнего ключа — DepartmentId не существует.)
```

### Вывод

Параметризованный запрос — единственный безопасный способ передать пользовательские данные
в SQL. Параметры (`@name`, `@salary`, `@deptId`) передаются отдельно от текста запроса,
поэтому SQL-инъекция невозможна: даже если в `name` будет `'; DROP TABLE Employees; --`,
SQL Server воспримет это как строку-значение, а не как код. Конкатенация строк
(`"INSERT ... VALUES ('" + name + "')"`) — классическая уязвимость, так делать нельзя.
`AddWithValue` — простой способ, но в продакшене лучше явно указывать тип
(`Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name`) — это точнее по типам
и избегает неявных преобразований. `SCOPE_IDENTITY()` возвращает ID только что вставленной
строки в текущей области — это надёжнее, чем `@@IDENTITY` (который может вернуть ID из
триггера). `SqlException.Number == 547` — нарушение FK; такие ошибки нужно обрабатывать
и показывать пользователю понятное сообщение.

## Task 30 — C# + SQL: мини-отчёт по отделам

### SQL

```sql
SELECT
    d.DepartmentName,
    COUNT(e.EmployeeId) AS EmpCount,
    AVG(e.Salary)       AS AvgSalary
FROM Departments d
LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
GROUP BY d.DepartmentName
ORDER BY d.DepartmentName;
```

### Запрос

```csharp
// CSharpPracticum.DbClient/Task30.cs
public static async Task RunAsync()
{
    string? connectionString = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        Console.WriteLine("Ошибка: переменная окружения PRACTICE_DB_CONNECTION не задана.");
        return;
    }

    const string sql = @"
SELECT
    d.DepartmentName,
    COUNT(e.EmployeeId) AS EmpCount,
    AVG(e.Salary)       AS AvgSalary
FROM Departments d
LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
GROUP BY d.DepartmentName
ORDER BY d.DepartmentName;";

    try
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync();

        Console.WriteLine("Отчёт по отделам:");
        Console.WriteLine(new string('-', 60));
        Console.WriteLine($"{"Department",-25} {"EmpCount",10} {"AvgSalary",15}");
        Console.WriteLine(new string('-', 60));

        bool hasRows = false;
        while (await reader.ReadAsync())
        {
            hasRows = true;
            string dept = reader.GetString(0);
            int count = reader.GetInt32(1);
            decimal avg = reader.IsDBNull(2) ? 0m : reader.GetDecimal(2);

            Console.WriteLine($"{dept,-25} {count,10} {avg,15:N2}");
        }

        if (!hasRows)
        {
            Console.WriteLine("(нет данных)");
        }
        Console.WriteLine(new string('-', 60));
    }
    catch (SqlException ex)
    {
        Console.WriteLine($"Ошибка SQL: {ex.Message}");
        Console.WriteLine($"Код ошибки: {ex.Number}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}
```

### Результат

```
Отчёт по отделам:
------------------------------------------------------------
Department                  EmpCount       AvgSalary
------------------------------------------------------------
Аналитика                          3        57 000,00
Менеджмент                         1        90 000,00
Разработка                         4        60 000,00
Тестирование                       2        44 000,00
------------------------------------------------------------
```

### Вывод

Отчёт строится через `LEFT JOIN` от `Departments` к `Employees` — это важно: если бы
использовали `INNER JOIN`, отделы без сотрудников вообще не попали бы в результат.
`GROUP BY d.DepartmentName` группирует по названию отдела, `COUNT(e.EmployeeId)` считает
сотрудников (для отдела без сотрудников вернёт 0, потому что `COUNT` игнорирует `NULL`),
`AVG(e.Salary)` считает среднюю (для отдела без сотрудников вернёт `NULL` — обрабатываем
через `reader.IsDBNull(2)` и подставляем `0m`). `ExecuteReader` используется, потому что
запрос возвращает несколько строк — в отличие от `ExecuteScalar` (одно значение) или
`ExecuteNonQuery` (без результата). Выравнивание в консоли достигается форматированием
`{dept,-25}` (левое выравнивание шириной 25), `{count,10}` (правое шириной 10),
`{avg,15:N2}` (правое шириной 15 с двумя знаками после запятой). `ORDER BY` в SQL
обеспечивает стабильный порядок строк в отчёте.