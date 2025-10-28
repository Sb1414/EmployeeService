using EmployeeService.Models;

namespace EmployeeService.Repositories;

/// <summary>
/// Интерфейс репозитория для работы с сотрудниками
/// </summary>
public interface IEmployeeRepository
{
    /// <summary>
    /// Добавляет нового сотрудника
    /// </summary>
    Task<int> AddEmployeeAsync(Employee employee);
    
    /// <summary>
    /// Удаляет сотрудника по ID
    /// </summary>
    Task<bool> DeleteEmployeeAsync(int id);
    
    /// <summary>
    /// Получает всех сотрудников
    /// </summary>
    Task<IEnumerable<Employee>> GetAllEmployeesAsync();
    
    /// <summary>
    /// Получает сотрудников по компании
    /// </summary>
    Task<IEnumerable<Employee>> GetEmployeesByCompanyAsync(int companyId);
    
    /// <summary>
    /// Получает сотрудников по отделу
    /// </summary>
    Task<IEnumerable<Employee>> GetEmployeesByDepartmentAsync(string departmentName);
    
    /// <summary>
    /// Обновляет данные сотрудника
    /// </summary>
    Task<bool> UpdateEmployeeAsync(int id, Employee employee);
    
    /// <summary>
    /// Получает сотрудника по ID
    /// </summary>
    Task<Employee?> GetEmployeeByIdAsync(int id);
}