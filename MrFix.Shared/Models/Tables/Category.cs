namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Models.Dto.Category;
using MrFix.Shared.Models.Tables.Base;

public class Category : BaseTable
{
    public int CategoryId { get; set; }
    public string NameRo { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string? DescriptionRo { get; set; }
    public string? DescriptionRu { get; set; }
    public string? Icon { get; set; } // react-icons name, ex: "FaWrench"
    public int SortOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<ProfessionalService> ProfessionalServices { get; set; } = new List<ProfessionalService>();
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }

    public Category(CategoryDto dto, int? categoryId, int? currentUserId)
    {
        if (categoryId.HasValue)
        {
            CategoryId = categoryId.Value;
        }
        NameRo = dto.NameRo;
        NameRu = dto.NameRu;
        DescriptionRo = dto.DescriptionRo;
        DescriptionRu = dto.DescriptionRu;
        Icon = dto.Icon;
        SortOrder = dto.SortOrder;
        IsActive = dto.IsActive;
        CreatedBy = currentUserId;
    }

    public Category()
    {
    }

    public static Category[] SeedData()
    {
        return new[]
        {
            // Main categories
            new Category
            {
                CategoryId = 1,
                NameRo = "Instalații sanitare",
                NameRu = "Сантехника",
                DescriptionRo = "Reparații țevi, eliminare scurgeri, instalare accesorii.",
                DescriptionRu = "Ремонт труб, устранение протечек, установка аксессуаров.",
                Icon = "FaWrench",
                SortOrder = 1,
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Category
            {
                CategoryId = 2,
                NameRo = "Electricitate",
                NameRu = "Электрика",
                DescriptionRo = "Cablare, iluminat și inspecții de siguranță electrică.",
                DescriptionRu = "Проводка, освещение и проверка электробезопасности.",
                Icon = "FaBolt",
                SortOrder = 2,
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Category
            {
                CategoryId = 3,
                NameRo = "Curățenie",
                NameRu = "Уборка",
                DescriptionRo = "Servicii de curățenie pentru casă și birou.",
                DescriptionRu = "Услуги уборки дома и офиса.",
                Icon = "FaBroom",
                SortOrder = 3,
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Category
            {
                CategoryId = 4,
                NameRo = "Reparații electrocasnice",
                NameRu = "Ремонт бытовой техники",
                DescriptionRo = "Diagnosticare și reparații pentru aparate de bucătărie.",
                DescriptionRu = "Диагностика и ремонт кухонной техники.",
                Icon = "FaTools",
                SortOrder = 4,
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Category
            {
                CategoryId = 5,
                NameRo = "Climatizare și ventilație",
                NameRu = "Кондиционирование и вентиляция",
                DescriptionRo = "Întreținere și reparații sisteme HVAC.",
                DescriptionRu = "Обслуживание и ремонт систем HVAC.",
                Icon = "FaFan",
                SortOrder = 5,
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Category
            {
                CategoryId = 6,
                NameRo = "Construcții și renovări",
                NameRu = "Строительство и ремонт",
                DescriptionRo = "Lucrări de construcție, renovare și finisare.",
                DescriptionRu = "Строительные, ремонтные и отделочные работы.",
                Icon = "FaHardHat",
                SortOrder = 6,
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Category
            {
                CategoryId = 7,
                NameRo = "Grădinărit",
                NameRu = "Садоводство",
                DescriptionRo = "Întreținere grădină, peisagistică, tăiere arbori.",
                DescriptionRu = "Уход за садом, ландшафтный дизайн, обрезка деревьев.",
                Icon = "FaLeaf",
                SortOrder = 7,
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Category
            {
                CategoryId = 8,
                NameRo = "Transport și mutări",
                NameRu = "Транспорт и переезды",
                DescriptionRo = "Servicii de transport marfă și mutări.",
                DescriptionRu = "Услуги грузоперевозок и переездов.",
                Icon = "FaTruck",
                SortOrder = 8,
                IsActive = true,
                CreatedAtUtc = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        };
    }
}
