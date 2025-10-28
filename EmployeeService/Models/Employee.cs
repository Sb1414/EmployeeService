namespace EmployeeService.Models;

/// <summary>
/// Модель сотрудника
/// </summary>
public class Employee
{
    /// <summary>
    /// Уникальный идентификатор сотрудника
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Имя сотрудника
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Фамилия сотрудника
    /// </summary>
    public string Surname { get; set; } = string.Empty;
    
    /// <summary>
    /// Телефон сотрудника
    /// </summary>
    public string Phone { get; set; } = string.Empty;
    
    /// <summary>
    /// Идентификатор компании
    /// </summary>
    public int CompanyId { get; set; }
    
    /// <summary>
    /// Паспортные данные сотрудника
    /// </summary>
    public Passport Passport { get; set; } = new Passport();
    
    /// <summary>
    /// Данные отдела сотрудника
    /// </summary>
    public Department Department { get; set; } = new Department();
}

/// <summary>
/// Модель паспортных данных
/// </summary>
public class Passport
{
    /// <summary>
    /// Тип паспорта
    /// </summary>
    public string Type { get; set; } = string.Empty;
    
    /// <summary>
    /// Номер паспорта
    /// </summary>
    public string Number { get; set; } = string.Empty;
}

/// <summary>
/// Модель отдела
/// </summary>
public class Department
{
    /// <summary>
    /// Название отдела
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Телефон отдела
    /// </summary>
    public string Phone { get; set; } = string.Empty;
}