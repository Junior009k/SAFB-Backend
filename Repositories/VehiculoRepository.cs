// Archivo: Repositories/IVehiculoRepository.cs
using Microsoft.EntityFrameworkCore;
using safb_api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IVehiculoRepository
{
    Task<IEnumerable<Vehiculo>> GetAllAsync();            // READ (Todos)
    Task<Vehiculo> GetByIdAsync(int id);                  // READ (Uno)
    Task<Vehiculo> AddAsync(Vehiculo vehiculo);           // CREATE
    Task<Vehiculo> UpdateAsync(Vehiculo vehiculo);        // UPDATE
    Task<bool> DeleteAsync(int id);                       // DELETE
}

// Archivo: Repositories/VehiculoRepository.cs
public class VehiculoRepository : IVehiculoRepository
{
    private readonly ApplicationDbContext _context;

    public VehiculoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // C - CREATE
    public async Task<Vehiculo> AddAsync(Vehiculo vehiculo)
    {
        _context.Vehiculos.Add(vehiculo);
        await _context.SaveChangesAsync();
        return vehiculo;
    }

    // R - READ (Todos)
    public async Task<IEnumerable<Vehiculo>> GetAllAsync()
    {
        return await _context.Vehiculos.ToListAsync();
    }

    // R - READ (Uno)
    public async Task<Vehiculo> GetByIdAsync(int id)
    {
        return await _context.Vehiculos.FindAsync(id);
    }

    // U - UPDATE
    public async Task<Vehiculo> UpdateAsync(Vehiculo updatedVehiculo)
    {
        _context.Entry(updatedVehiculo).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return updatedVehiculo;
    }

    // D - DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var vehiculo = await _context.Vehiculos.FindAsync(id);
        if (vehiculo == null)
        {
            return false;
        }

        _context.Vehiculos.Remove(vehiculo);
        await _context.SaveChangesAsync();
        return true;
    }
}