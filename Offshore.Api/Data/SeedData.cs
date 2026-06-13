using Microsoft.EntityFrameworkCore;
using Offshore.Api.Models;

namespace Offshore.Api.Data;

public static class SeedData
{
    public static async Task SeedSpotsAsync(AppDbContext context)
    {
        // Supprime le spot Hossegor créé manuellement (id:1) s'il existe
        var legacy = await context.Spots.FindAsync(1);
        if (legacy is not null && legacy.Name == "Hossegor")
        {
            context.Spots.Remove(legacy);
            await context.SaveChangesAsync();
        }

        if (await context.Spots.AnyAsync()) return;

        var nwW  = new[] { "NW", "W" };

        var spots = new List<Spot>
        {
            // Bidart
            new() { Name = "Pavillon de Bidart",  City = "Bidart",           Latitude = 43.4397, Longitude = -1.5647, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "Erretegia",            City = "Bidart",           Latitude = 43.4431, Longitude = -1.5611, BreakType = BreakType.Beach, IdealOrientations = nwW },

            // Saint-Jean-de-Luz
            new() { Name = "Lafitenia",            City = "Saint-Jean-de-Luz", Latitude = 43.4198, Longitude = -1.6089, BreakType = BreakType.Point, IdealOrientations = ["SW", "S", "W"] },

            // Guéthary
            new() { Name = "Parlementia",          City = "Guéthary",         Latitude = 43.4461, Longitude = -1.5986, BreakType = BreakType.Reef, IdealOrientations = ["NW", "N"] },
            new() { Name = "Haitza",               City = "Guéthary",         Latitude = 43.4489, Longitude = -1.5923, BreakType = BreakType.Reef, IdealOrientations = nwW },

            // Biarritz
            new() { Name = "La Grande Plage",      City = "Biarritz",         Latitude = 43.4832, Longitude = -1.5586, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "La Côte des Basques",  City = "Biarritz",         Latitude = 43.4751, Longitude = -1.5664, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "Marbella",             City = "Biarritz",         Latitude = 43.4803, Longitude = -1.5618, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "Le Port Vieux",        City = "Biarritz",         Latitude = 43.4812, Longitude = -1.5598, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "Ilbarritz",            City = "Biarritz",         Latitude = 43.4631, Longitude = -1.5531, BreakType = BreakType.Beach, IdealOrientations = nwW },

            // Anglet
            new() { Name = "Les Cavaliers",        City = "Anglet",           Latitude = 43.5147, Longitude = -1.5497, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "La Barre",             City = "Anglet",           Latitude = 43.5231, Longitude = -1.5364, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "Les Sables d'Or",      City = "Anglet",           Latitude = 43.5089, Longitude = -1.5431, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "VVF",                  City = "Anglet",           Latitude = 43.5198, Longitude = -1.5412, BreakType = BreakType.Beach, IdealOrientations = nwW },

            // Hossegor
            new() { Name = "La Gravière",          City = "Hossegor",         Latitude = 43.6647, Longitude = -1.4282, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "La Nord",              City = "Hossegor",         Latitude = 43.6731, Longitude = -1.4198, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "Les Culs Nuls",        City = "Hossegor",         Latitude = 43.6589, Longitude = -1.4331, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "Estagnots",            City = "Hossegor",         Latitude = 43.6812, Longitude = -1.4147, BreakType = BreakType.Beach, IdealOrientations = nwW },

            // Capbreton
            new() { Name = "La Piste",             City = "Capbreton",        Latitude = 43.6431, Longitude = -1.4389, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "Le Santocha",          City = "Capbreton",        Latitude = 43.6398, Longitude = -1.4412, BreakType = BreakType.Beach, IdealOrientations = nwW },

            // Seignosse
            new() { Name = "Les Bourdaines",       City = "Seignosse",        Latitude = 43.6931, Longitude = -1.4098, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "Le Penon",             City = "Seignosse",        Latitude = 43.7089, Longitude = -1.4012, BreakType = BreakType.Beach, IdealOrientations = nwW },
            new() { Name = "Les Estagnots Nord",   City = "Seignosse",        Latitude = 43.7012, Longitude = -1.4056, BreakType = BreakType.Beach, IdealOrientations = nwW },
        };

        context.Spots.AddRange(spots);
        await context.SaveChangesAsync();
    }
}
