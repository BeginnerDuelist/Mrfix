namespace MrFix.Shared.Utils.SeedData;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public static class LocalitySeedData
{
    private static readonly DateTime SeedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static Locality[] DefaultLocalities =>
    [
        // Chișinău (DistrictId = 1)
        new Locality { LocalityId = 1, DistrictId = 1, Name = "Chișinău", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 2, DistrictId = 1, Name = "Codru", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 3, DistrictId = 1, Name = "Durlești", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 4, DistrictId = 1, Name = "Cricova", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 5, DistrictId = 1, Name = "Vadul lui Vodă", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 6, DistrictId = 1, Name = "Singera", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 7, DistrictId = 1, Name = "Stăuceni", Type = LocalityType.Sat, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 8, DistrictId = 1, Name = "Băcioi", Type = LocalityType.Sat, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 9, DistrictId = 1, Name = "Budești", Type = LocalityType.Sat, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 10, DistrictId = 1, Name = "Colonița", Type = LocalityType.Sat, CreatedAtUtc = SeedDate },

        // Bălți (DistrictId = 2)
        new Locality { LocalityId = 11, DistrictId = 2, Name = "Bălți", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },

        // Anenii Noi (DistrictId = 3)
        new Locality { LocalityId = 12, DistrictId = 3, Name = "Anenii Noi", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 13, DistrictId = 3, Name = "Varnița", Type = LocalityType.Sat, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 14, DistrictId = 3, Name = "Bulboaca", Type = LocalityType.Sat, CreatedAtUtc = SeedDate },

        // Cahul (DistrictId = 6)
        new Locality { LocalityId = 15, DistrictId = 6, Name = "Cahul", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 16, DistrictId = 6, Name = "Giurgiulești", Type = LocalityType.Sat, CreatedAtUtc = SeedDate },

        // Orhei (DistrictId = 24)
        new Locality { LocalityId = 17, DistrictId = 24, Name = "Orhei", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 18, DistrictId = 24, Name = "Peresecina", Type = LocalityType.Sat, CreatedAtUtc = SeedDate },

        // Ungheni (DistrictId = 34)
        new Locality { LocalityId = 19, DistrictId = 34, Name = "Ungheni", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 20, DistrictId = 34, Name = "Cornești", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },

        // Ialoveni (DistrictId = 20)
        new Locality { LocalityId = 21, DistrictId = 20, Name = "Ialoveni", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 22, DistrictId = 20, Name = "Costești", Type = LocalityType.Sat, CreatedAtUtc = SeedDate },

        // Strășeni (DistrictId = 29)
        new Locality { LocalityId = 23, DistrictId = 29, Name = "Strășeni", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 24, DistrictId = 29, Name = "Bucovăț", Type = LocalityType.Sat, CreatedAtUtc = SeedDate },

        // Hîncești (DistrictId = 19)
        new Locality { LocalityId = 25, DistrictId = 19, Name = "Hîncești", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },

        // Soroca (DistrictId = 28)
        new Locality { LocalityId = 26, DistrictId = 28, Name = "Soroca", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },

        // Edineț (DistrictId = 15)
        new Locality { LocalityId = 27, DistrictId = 15, Name = "Edineț", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },

        // UTA Găgăuzia (DistrictId = 35)
        new Locality { LocalityId = 28, DistrictId = 35, Name = "Comrat", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 29, DistrictId = 35, Name = "Ceadîr-Lunga", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
        new Locality { LocalityId = 30, DistrictId = 35, Name = "Vulcănești", Type = LocalityType.Oras, CreatedAtUtc = SeedDate },
    ];
}
