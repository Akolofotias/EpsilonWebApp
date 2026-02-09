using EpsilonWebApp.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EpsilonWebApp.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = serviceProvider.GetRequiredService<EpsilonWebAppContext>();
        if (context == null) {
            throw new ArgumentNullException("Null EpsilonWebAppContext");
        }
        if (!context.Roles.Any()) {
            var adminRole = new Role { Name = "Admin" };
            var userRole = new Role { Name = "User" };

            context.Roles.AddRange(adminRole, userRole);
            context.SaveChanges();
        }

        if (!context.Users.Any()) {
            var adminRole = context.Roles.First(r => r.Name == "Admin");
            var userRole = context.Roles.First(r => r.Name == "User");
            var hasher = new PasswordHasher<User>();

            var adminUser = new User { Username = "admin", RoleId = adminRole.Id };
            adminUser.Password = hasher.HashPassword(adminUser, "admin123");

            var normalUser = new User { Username = "user", RoleId = userRole.Id };
            normalUser.Password = hasher.HashPassword(normalUser, "1234");

            context.Users.AddRange(adminUser, normalUser);
                
            context.SaveChanges();
        }

        if (!context.Customer.Any()) {
            context.Customer.AddRange(
            new Customer {
                CompanyName = "Papadopoulos Logistics",
                ContactName = "Nikos Papadopoulos",
                Address = "Leoforos Kifisou 120",
                City = "Athens",
                Region = "Attica",
                PostalCode = "10442",
                Country = "Greece",
                Phone = "2101234567"
            },
            new Customer {
                CompanyName = "Thessaloniki Foods SA",
                ContactName = "Maria Ioannidou",
                Address = "Egnatia 45",
                City = "Thessaloniki",
                Region = "Central Macedonia",
                PostalCode = "54624",
                Country = "Greece",
                Phone = "2310556677"
            },
            new Customer {
                CompanyName = "Aegean Supplies",
                ContactName = "Giorgos Marinakis",
                Address = "Dimokratias 18",
                City = "Heraklion",
                Region = "Crete",
                PostalCode = "71202",
                Country = "Greece",
                Phone = "2810223344"
            },
            new Customer {
                CompanyName = "Patras Marine Equipment",
                ContactName = "Kostas Dimitriou",
                Address = "Akti Dymaion 33",
                City = "Patras",
                Region = "Achaea",
                PostalCode = "26222",
                Country = "Greece",
                Phone = "2610445566"
            },
            new Customer {
                CompanyName = "Ioannina Textiles",
                ContactName = "Eleni Karagianni",
                Address = "Dodonis 75",
                City = "Ioannina",
                Region = "Epirus",
                PostalCode = "45221",
                Country = "Greece",
                Phone = "2651029384"
            },
            new Customer {
                CompanyName = "Volos Industrial Parts",
                ContactName = "Panagiotis Stamos",
                Address = "Larisis 101",
                City = "Volos",
                Region = "Thessaly",
                PostalCode = "38334",
                Country = "Greece",
                Phone = "2421034567"
            },
            new Customer {
                CompanyName = "Kalamata Olive Export",
                ContactName = "Spyros Lykos",
                Address = "Navarinou 12",
                City = "Kalamata",
                Region = "Messinia",
                PostalCode = "24100",
                Country = "Greece",
                Phone = "2721098765"
            },
            new Customer {
                CompanyName = "Rhodes Travel Services",
                ContactName = "Dimitra Sofianou",
                Address = "Ippokratous 9",
                City = "Rhodes",
                Region = "Dodecanese",
                PostalCode = "85100",
                Country = "Greece",
                Phone = "2241045678"
            },
            new Customer {
                CompanyName = "Larisa AgroFarm",
                ContactName = "Vasilis Georgiou",
                Address = "Farsalon 56",
                City = "Larisa",
                Region = "Thessaly",
                PostalCode = "41335",
                Country = "Greece",
                Phone = "2410678901"
            },
            new Customer {
                CompanyName = "Piraeus Ship Repairs",
                ContactName = "Antonis Petrou",
                Address = "Akti Miaouli 77",
                City = "Piraeus",
                Region = "Attica",
                PostalCode = "18538",
                Country = "Greece",
                Phone = "2109988776"
            });
            context.SaveChanges();
        }
    }
}
