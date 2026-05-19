using cw7_entityframework.Models;
using Microsoft.EntityFrameworkCore;

namespace cw7_entityframework.Infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
{
    public DbSet<Pc> Pcs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<PcComponent> PcComponents { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<ComponentType>().HasData([
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Procesor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Karta graficzna" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Pamięć operacyjna" }
        ]);

        modelBuilder.Entity<ComponentManufacturer>().HasData([
            new ComponentManufacturer 
            { 
                Id = 1, 
                Abbreviation = "INTEL", 
                FullName = "Intel Corporation", 
                FoundationDate = new DateTime(1968, 7, 18) 
            },
            new ComponentManufacturer 
            { 
                Id = 2, 
                Abbreviation = "NVIDIA", 
                FullName = "NVIDIA Corporation", 
                FoundationDate = new DateTime(1993, 4, 5) 
            },
            new ComponentManufacturer 
            { 
                Id = 3, 
                Abbreviation = "CORSAIR", 
                FullName = "Corsair Gaming, Inc.", 
                FoundationDate = new DateTime(1994, 1, 1) 
            }
        ]);
        
        modelBuilder.Entity<Component>().HasData([
            new Component
            {
                Code = "CPU-I9-001",
                Name = "Intel Core i9-14900K",
                Description = "Wydajny procesor do gier",
                ComponentManufacturersId = 1, // Intel
                ComponentTypesId = 1          // CPU
            },
            new Component
            {
                Code = "GPU-RTX409",
                Name = "GeForce RTX 4090",
                Description = "Najszybsza karta graficzna na rynku",
                ComponentManufacturersId = 2, // Nvidia
                ComponentTypesId = 2          // GPU
            },
            new Component
            {
                Code = "RAM-32GB-C",
                Name = "Corsair Vengeance 32GB DDR5",
                Description = "Szybka pamięć operacyjna",
                ComponentManufacturersId = 3, // Corsair
                ComponentTypesId = 3          // RAM
            }
        ]);
        
        modelBuilder.Entity<Pc>().HasData([
            new Pc
            {
                Id = 1,
                Name = "Gaming Beast Ultra",
                Weight = 15.5f,
                Warranty = 24,
                CreatedAt = new DateTime(2024, 1, 15),
                Stock = 5
            },
            new Pc
            {
                Id = 2,
                Name = "Office Standard PC",
                Weight = 6.2f,
                Warranty = 12,
                CreatedAt = new DateTime(2024, 2, 10),
                Stock = 50
            },
            new Pc
            {
                Id = 3,
                Name = "Home Media Server",
                Weight = 8.0f,
                Warranty = 36,
                CreatedAt = new DateTime(2024, 3, 5),
                Stock = 2
            }
        ]);
        
        modelBuilder.Entity<PcComponent>().HasData([
            new PcComponent { PcId = 1, ComponentCode = "CPU-I9-001", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "GPU-RTX409", Amount = 1 },
            new PcComponent { PcId = 1, ComponentCode = "RAM-32GB-C", Amount = 2 },
            
            new PcComponent { PcId = 2, ComponentCode = "CPU-I9-001", Amount = 1 },
            new PcComponent { PcId = 2, ComponentCode = "RAM-32GB-C", Amount = 1 },
            
            new PcComponent { PcId = 3, ComponentCode = "CPU-I9-001", Amount = 1 }
        ]);
    }
}