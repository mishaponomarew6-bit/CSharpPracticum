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

ForeignKeyName	ParentTable	ReferencedTable
FK_Employees_Departments	Employees	Departments
FK_Employees_Manager	Employees	Employees
FK_EP_Employees	EmployeeProjects	Employees
FK_EP_Projects	EmployeeProjects	Projects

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
TableName	   RowCount
Departments	      4
Employees	     10
Projects	      5
EmployeeProjects     14
### Вывод
Данные вставлены во все 4 таблицы. ManagerId заполнен через UPDATE после вставки сотрудников (self-FK требует, чтобы руководитель уже существовал). EmployeeProjects — many-to-many с 14 назначениями. Количество строк совпадает с ожидаемым.