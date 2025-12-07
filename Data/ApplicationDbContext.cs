// Archivo: Data/ApplicationDbContext.cs
using Microsoft.EntityFrameworkCore;
using safb_api.Models;
using System.Collections.Generic;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSet representa la colección (tabla) de Vehiculos en la base de datos
    public DbSet<Vehiculo> Vehiculos { get; set; }
}