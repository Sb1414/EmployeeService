using EmployeeService.Models;
using EmployeeService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeService.Controllers;

/// <summary>
/// Контроллер для управления сотрудниками
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeRepository _employeeRepository;

    /// <summary>
    /// Инициализирует новый экземпляр контроллера сотрудников
    /// </summary>
    /// <param name="employeeRepository">Репозиторий для работы с данными сотрудников</param>
    public EmployeesController(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    /// <summary>
    /// Получает список всех сотрудников
    /// </summary>
    /// <returns>Коллекция всех сотрудников</returns>
    /// <response code="200">Успешное получение списка сотрудников</response>
    /// <response code="400">Ошибка при получении данных</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<Employee>>> GetAllEmployees()
    {
        try
        {
            var employees = await _employeeRepository.GetAllEmployeesAsync();
            return Ok(employees);
        }
        catch (Exception ex)
        {
            return BadRequest($"Error retrieving employees: {ex.Message}");
        }
    }

    /// <summary>
    /// Добавляет нового сотрудника
    /// </summary>
    /// <param name="employee">Данные сотрудника для добавления</param>
    /// <returns>ID добавленного сотрудника</returns>
    /// <response code="200">Сотрудник успешно добавлен</response>
    /// <response code="400">Ошибка при добавлении сотрудника</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<int>> AddEmployee([FromBody] Employee employee)
    {
        try
        {
            var id = await _employeeRepository.AddEmployeeAsync(employee);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest($"Error adding employee: {ex.Message}");
        }
    }

    /// <summary>
    /// Удаляет сотрудника по указанному ID
    /// </summary>
    /// <param name="id">ID сотрудника для удаления</param>
    /// <returns>Результат операции удаления</returns>
    /// <response code="200">Сотрудник успешно удален</response>
    /// <response code="404">Сотрудник не найден</response>
    /// <response code="400">Ошибка при удалении сотрудника</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> DeleteEmployee(int id)
    {
        try
        {
            var result = await _employeeRepository.DeleteEmployeeAsync(id);
            if (result)
                return Ok("Employee deleted successfully");
            else
                return NotFound("Employee not found");
        }
        catch (Exception ex)
        {
            return BadRequest($"Error deleting employee: {ex.Message}");
        }
    }

    /// <summary>
    /// Получает сотрудников по ID компании
    /// </summary>
    /// <param name="companyId">ID компании</param>
    /// <returns>Коллекция сотрудников указанной компании</returns>
    /// <response code="200">Успешное получение списка сотрудников</response>
    /// <response code="400">Ошибка при получении данных</response>
    [HttpGet("company/{companyId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesByCompany(int companyId)
    {
        try
        {
            var employees = await _employeeRepository.GetEmployeesByCompanyAsync(companyId);
            return Ok(employees);
        }
        catch (Exception ex)
        {
            return BadRequest($"Error retrieving employees: {ex.Message}");
        }
    }

    /// <summary>
    /// Получает сотрудников по названию отдела
    /// </summary>
    /// <param name="departmentName">Название отдела</param>
    /// <returns>Коллекция сотрудников указанного отдела</returns>
    /// <response code="200">Успешное получение списка сотрудников</response>
    /// <response code="400">Ошибка при получении данных</response>
    [HttpGet("department/{departmentName}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<Employee>>> GetEmployeesByDepartment(string departmentName)
    {
        try
        {
            var employees = await _employeeRepository.GetEmployeesByDepartmentAsync(departmentName);
            return Ok(employees);
        }
        catch (Exception ex)
        {
            return BadRequest($"Error retrieving employees: {ex.Message}");
        }
    }

    /// <summary>
    /// Обновляет данные сотрудника по ID
    /// </summary>
    /// <param name="id">ID сотрудника для обновления</param>
    /// <param name="employee">Новые данные сотрудника</param>
    /// <returns>Результат операции обновления</returns>
    /// <remarks>Обновляются только те поля, которые указаны в запросе</remarks>
    /// <response code="200">Сотрудник успешно обновлен</response>
    /// <response code="404">Сотрудник не найден</response>
    /// <response code="400">Ошибка при обновлении сотрудника</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
    {
        try
        {
            var result = await _employeeRepository.UpdateEmployeeAsync(id, employee);
            if (result)
                return Ok("Employee updated successfully");
            else
                return NotFound("Employee not found");
        }
        catch (Exception ex)
        {
            return BadRequest($"Error updating employee: {ex.Message}");
        }
    }

    /// <summary>
    /// Получает сотрудника по ID
    /// </summary>
    /// <param name="id">ID сотрудника</param>
    /// <returns>Данные сотрудника</returns>
    /// <response code="200">Сотрудник успешно найден</response>
    /// <response code="404">Сотрудник не найден</response>
    /// <response code="400">Ошибка при получении данных</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Employee>> GetEmployeeById(int id)
    {
        try
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
            if (employee == null)
                return NotFound("Employee not found");
            
            return Ok(employee);
        }
        catch (Exception ex)
        {
            return BadRequest($"Error retrieving employee: {ex.Message}");
        }
    }
}