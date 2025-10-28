using EmployeeService.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Data;

/// <summary>
/// Контекст базы данных для работы с сотрудниками
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// Инициализирует новый экземпляр контекста базы данных
    /// </summary>
    public AppDbContext()
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр контекста базы данных с указанными опциями
    /// </summary>
    /// <param name="options">Опции для настройки контекста</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Набор данных сотрудников
    /// </summary>
    /// <value>DbSet для работы с таблицей Employees</value>
    public DbSet<Employee> Employees { get; set; }

    /// <summary>
    /// Настраивает подключение к базе данных SQLite
    /// </summary>
    /// <param name="optionsBuilder">Построитель опций для настройки подключения</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=employees.db");
        }
    }

    /// <summary>
    /// Настраивает модель данных при создании контекста
    /// </summary>
    /// <param name="modelBuilder">Построитель модели для настройки сущностей</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.Surname)
                .IsRequired()
                .HasMaxLength(100);
                
            entity.Property(e => e.Phone)
                .HasMaxLength(20);
                
            entity.Property(e => e.CompanyId)
                .IsRequired();
                
            entity.Property(e => e.Passport)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<Passport>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new Passport())
                .HasColumnType("TEXT");
                
            entity.Property(e => e.Department)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<Department>(v, (System.Text.Json.JsonSerializerOptions)null) ?? new Department())
                .HasColumnType("TEXT");
        });
    }
}