namespace MrFix.Shared.Utils.SeedData;

using MrFix.Shared.Models.Tables;

public static class DistrictSeedData
{
    private static readonly DateTime SeedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static District[] DefaultDistricts =>
    [
        new District { DistrictId = 1, Name = "Chișinău", Code = "CHI", CreatedAtUtc = SeedDate },
        new District { DistrictId = 2, Name = "Bălți", Code = "BAL", CreatedAtUtc = SeedDate },
        new District { DistrictId = 3, Name = "Anenii Noi", Code = "AN", CreatedAtUtc = SeedDate },
        new District { DistrictId = 4, Name = "Basarabeasca", Code = "BS", CreatedAtUtc = SeedDate },
        new District { DistrictId = 5, Name = "Briceni", Code = "BR", CreatedAtUtc = SeedDate },
        new District { DistrictId = 6, Name = "Cahul", Code = "CA", CreatedAtUtc = SeedDate },
        new District { DistrictId = 7, Name = "Cantemir", Code = "CT", CreatedAtUtc = SeedDate },
        new District { DistrictId = 8, Name = "Călărași", Code = "CL", CreatedAtUtc = SeedDate },
        new District { DistrictId = 9, Name = "Căușeni", Code = "CS", CreatedAtUtc = SeedDate },
        new District { DistrictId = 10, Name = "Cimișlia", Code = "CM", CreatedAtUtc = SeedDate },
        new District { DistrictId = 11, Name = "Criuleni", Code = "CR", CreatedAtUtc = SeedDate },
        new District { DistrictId = 12, Name = "Dondușeni", Code = "DO", CreatedAtUtc = SeedDate },
        new District { DistrictId = 13, Name = "Drochia", Code = "DR", CreatedAtUtc = SeedDate },
        new District { DistrictId = 14, Name = "Dubăsari", Code = "DU", CreatedAtUtc = SeedDate },
        new District { DistrictId = 15, Name = "Edineț", Code = "ED", CreatedAtUtc = SeedDate },
        new District { DistrictId = 16, Name = "Fălești", Code = "FA", CreatedAtUtc = SeedDate },
        new District { DistrictId = 17, Name = "Florești", Code = "FL", CreatedAtUtc = SeedDate },
        new District { DistrictId = 18, Name = "Glodeni", Code = "GL", CreatedAtUtc = SeedDate },
        new District { DistrictId = 19, Name = "Hîncești", Code = "HI", CreatedAtUtc = SeedDate },
        new District { DistrictId = 20, Name = "Ialoveni", Code = "IA", CreatedAtUtc = SeedDate },
        new District { DistrictId = 21, Name = "Leova", Code = "LE", CreatedAtUtc = SeedDate },
        new District { DistrictId = 22, Name = "Nisporeni", Code = "NI", CreatedAtUtc = SeedDate },
        new District { DistrictId = 23, Name = "Ocnița", Code = "OC", CreatedAtUtc = SeedDate },
        new District { DistrictId = 24, Name = "Orhei", Code = "OR", CreatedAtUtc = SeedDate },
        new District { DistrictId = 25, Name = "Rezina", Code = "RE", CreatedAtUtc = SeedDate },
        new District { DistrictId = 26, Name = "Rîșcani", Code = "RI", CreatedAtUtc = SeedDate },
        new District { DistrictId = 27, Name = "Sîngerei", Code = "SI", CreatedAtUtc = SeedDate },
        new District { DistrictId = 28, Name = "Soroca", Code = "SO", CreatedAtUtc = SeedDate },
        new District { DistrictId = 29, Name = "Strășeni", Code = "ST", CreatedAtUtc = SeedDate },
        new District { DistrictId = 30, Name = "Șoldănești", Code = "SD", CreatedAtUtc = SeedDate },
        new District { DistrictId = 31, Name = "Ștefan Vodă", Code = "SV", CreatedAtUtc = SeedDate },
        new District { DistrictId = 32, Name = "Taraclia", Code = "TA", CreatedAtUtc = SeedDate },
        new District { DistrictId = 33, Name = "Telenești", Code = "TE", CreatedAtUtc = SeedDate },
        new District { DistrictId = 34, Name = "Ungheni", Code = "UN", CreatedAtUtc = SeedDate },
        new District { DistrictId = 35, Name = "UTA Găgăuzia", Code = "GA", CreatedAtUtc = SeedDate },
    ];
}
