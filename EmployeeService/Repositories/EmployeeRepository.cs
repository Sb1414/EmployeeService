using System.Text.Json;
using Dapper;
using EmployeeService.Models;
using Microsoft.Data.Sqlite;

namespace EmployeeService.Repositories;

/// <summary>
/// Репозиторий для работы с сотрудниками в базе данных SQLite
/// </summary>
public class EmployeeRepository : IEmployeeRepository
{
    private readonly string _connectionString;

    /// <summary>
    /// Инициализирует новый экземпляр репозитория сотрудников
    /// </summary>
    /// <param name="configuration">Конфигурация приложения для получения строки подключения</param>
    public EmployeeRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? "Data Source=employees.db";
        InitializeDatabase();
    }

    /// <summary>
    /// Инициализирует базу данных, создавая таблицу Employees если она не существует
    /// </summary>
    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        
        var createTableSql = @"
            CREATE TABLE IF NOT EXISTS Employees (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Surname TEXT NOT NULL,
                Phone TEXT,
                CompanyId INTEGER NOT NULL,
                Passport TEXT,
                Department TEXT
            )";
        
        using var command = new SqliteCommand(createTableSql, connection);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Получает всех сотрудников из базы данных
    /// </summary>
    /// <returns>Коллекция всех сотрудников</returns>
    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "SELECT * FROM Employees";
        var employees = await connection.QueryAsync<EmployeeDb>(sql);
        
        return employees.Select(e => new Employee
        {
            Id = e.Id,
            Name = e.Name,
            Surname = e.Surname,
            Phone = e.Phone,
            CompanyId = e.CompanyId,
            Passport = JsonSerializer.Deserialize<Passport>(e.Passport) ?? new Passport(),
            Department = JsonSerializer.Deserialize<Department>(e.Department) ?? new Department()
        });
    }

    /// <summary>
    /// Добавляет нового сотрудника в базу данных
    /// </summary>
    /// <param name="employee">Объект сотрудника для добавления</param>
    /// <returns>ID добавленного сотрудника</returns>
    public async Task<int> AddEmployeeAsync(Employee employee)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = @"
            INSERT INTO Employees (Name, Surname, Phone, CompanyId, Passport, Department)
            VALUES (@Name, @Surname, @Phone, @CompanyId, @PassportJson, @DepartmentJson);
            SELECT last_insert_rowid();";

        var parameters = new
        {
            employee.Name,
            employee.Surname,
            employee.Phone,
            employee.CompanyId,
            PassportJson = JsonSerializer.Serialize(employee.Passport),
            DepartmentJson = JsonSerializer.Serialize(employee.Department)
        };

        return await connection.ExecuteScalarAsync<int>(sql, parameters);
    }

    /// <summary>
    /// Удаляет сотрудника по указанному ID
    /// </summary>
    /// <param name="id">ID сотрудника для удаления</param>
    /// <returns>True если сотрудник был удален, иначе False</returns>
    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "DELETE FROM Employees WHERE Id = @Id";
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }

    /// <summary>
    /// Получает всех сотрудников указанной компании
    /// </summary>
    /// <param name="companyId">ID компании</param>
    /// <returns>Коллекция сотрудников компании</returns>
    public async Task<IEnumerable<Employee>> GetEmployeesByCompanyAsync(int companyId)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "SELECT * FROM Employees WHERE CompanyId = @CompanyId";
        var employees = await connection.QueryAsync<EmployeeDb>(sql, new { CompanyId = companyId });
        
        return employees.Select(e => new Employee
        {
            Id = e.Id,
            Name = e.Name,
            Surname = e.Surname,
            Phone = e.Phone,
            CompanyId = e.CompanyId,
            Passport = JsonSerializer.Deserialize<Passport>(e.Passport) ?? new Passport(),
            Department = JsonSerializer.Deserialize<Department>(e.Department) ?? new Department()
        });
    }

    /// <summary>
    /// Получает всех сотрудников указанного отдела
    /// </summary>
    /// <param name="departmentName">Название отдела</param>
    /// <returns>Коллекция сотрудников отдела</returns>
    public async Task<IEnumerable<Employee>> GetEmployeesByDepartmentAsync(string departmentName)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "SELECT * FROM Employees WHERE json_extract(Department, '$.Name') = @DepartmentName";
        var employees = await connection.QueryAsync<EmployeeDb>(sql, new { DepartmentName = departmentName });
        
        return employees.Select(e => new Employee
        {
            Id = e.Id,
            Name = e.Name,
            Surname = e.Surname,
            Phone = e.Phone,
            CompanyId = e.CompanyId,
            Passport = JsonSerializer.Deserialize<Passport>(e.Passport) ?? new Passport(),
            Department = JsonSerializer.Deserialize<Department>(e.Department) ?? new Department()
        });
    }

    /// <summary>
    /// Обновляет данные сотрудника по указанному ID
    /// </summary>
    /// <param name="id">ID сотрудника для обновления</param>
    /// <param name="employee">Объект с новыми данными сотрудника</param>
    /// <returns>True если сотрудник был обновлен, иначе False</returns>
    public async Task<bool> UpdateEmployeeAsync(int id, Employee employee)
    {
        using var connection = new SqliteConnection(_connectionString);
        
        var existingEmployee = await GetEmployeeByIdAsync(id);
        if (existingEmployee == null) return false;

        if (!string.IsNullOrEmpty(employee.Name)) existingEmployee.Name = employee.Name;
        if (!string.IsNullOrEmpty(employee.Surname)) existingEmployee.Surname = employee.Surname;
        if (!string.IsNullOrEmpty(employee.Phone)) existingEmployee.Phone = employee.Phone;
        if (employee.CompanyId != 0) existingEmployee.CompanyId = employee.CompanyId;
        if (employee.Passport != null && !string.IsNullOrEmpty(employee.Passport.Type)) 
            existingEmployee.Passport.Type = employee.Passport.Type;
        if (employee.Passport != null && !string.IsNullOrEmpty(employee.Passport.Number)) 
            existingEmployee.Passport.Number = employee.Passport.Number;
        if (employee.Department != null && !string.IsNullOrEmpty(employee.Department.Name)) 
            existingEmployee.Department.Name = employee.Department.Name;
        if (employee.Department != null && !string.IsNullOrEmpty(employee.Department.Phone)) 
            existingEmployee.Department.Phone = employee.Department.Phone;

        var sql = @"
            UPDATE Employees 
            SET Name = @Name, Surname = @Surname, Phone = @Phone, 
                CompanyId = @CompanyId, Passport = @PassportJson, Department = @DepartmentJson
            WHERE Id = @Id";

        var parameters = new
        {
            Id = id,
            existingEmployee.Name,
            existingEmployee.Surname,
            existingEmployee.Phone,
            existingEmployee.CompanyId,
            PassportJson = JsonSerializer.Serialize(existingEmployee.Passport),
            DepartmentJson = JsonSerializer.Serialize(existingEmployee.Department)
        };

        var affectedRows = await connection.ExecuteAsync(sql, parameters);
        return affectedRows > 0;
    }

    /// <summary>
    /// Получает сотрудника по указанному ID
    /// </summary>
    /// <param name="id">ID сотрудника</param>
    /// <returns>Объект сотрудника или null если не найден</returns>
    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "SELECT * FROM Employees WHERE Id = @Id";
        var employeeDb = await connection.QuerySingleOrDefaultAsync<EmployeeDb>(sql, new { Id = id });
        
        if (employeeDb == null) return null;

        return new Employee
        {
            Id = employeeDb.Id,
            Name = employeeDb.Name,
            Surname = employeeDb.Surname,
            Phone = employeeDb.Phone,
            CompanyId = employeeDb.CompanyId,
            Passport = JsonSerializer.Deserialize<Passport>(employeeDb.Passport) ?? new Passport(),
            Department = JsonSerializer.Deserialize<Department>(employeeDb.Department) ?? new Department()
        };
    }

    /// <summary>
    /// Внутренний класс для маппинга данных из базы данных
    /// </summary>
    private class EmployeeDb
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public string Passport { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }
}