// Archivo: Controllers/VehiculosController.cs
using Microsoft.AspNetCore.Mvc;
using safb_api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")] // La ruta será /api/Vehiculos
public class VehiculosController : ControllerBase
{
    private readonly IVehiculoRepository _repository;

    public VehiculosController(IVehiculoRepository repository)
    {
        _repository = repository;
    }

    // READ (Todos) - GET /api/Vehiculos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Vehiculo>>> GetVehiculos()
    {
        return Ok(await _repository.GetAllAsync());
    }

    // READ (Uno) - GET /api/Vehiculos/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Vehiculo>> GetVehiculo(int id)
    {
        var vehiculo = await _repository.GetByIdAsync(id);
        if (vehiculo == null)
        {
            return NotFound();
        }
        return Ok(vehiculo);
    }

    // CREATE - POST /api/Vehiculos
    [HttpPost]
    public async Task<ActionResult<Vehiculo>> PostVehiculo(Vehiculo vehiculo)
    {
        var newVehiculo = await _repository.AddAsync(vehiculo);
        // Devuelve el estado 201 Created y la ruta para obtener el nuevo recurso
        return CreatedAtAction(nameof(GetVehiculo), new { id = newVehiculo.Id }, newVehiculo);
    }

    // UPDATE - PUT /api/Vehiculos/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutVehiculo(int id, Vehiculo vehiculo)
    {
        if (id != vehiculo.Id)
        {
            return BadRequest("El ID de la ruta no coincide con el ID del vehículo.");
        }

        var existingVehiculo = await _repository.GetByIdAsync(id);
        if (existingVehiculo == null)
        {
            return NotFound();
        }

        // Se puede añadir lógica para copiar solo las propiedades actualizadas.
        // En este ejemplo simple, se pasa el objeto completo al repositorio.
        await _repository.UpdateAsync(vehiculo);
        return NoContent(); // Devuelve 204 No Content (Actualización exitosa sin cuerpo)
    }

    // DELETE - DELETE /api/Vehiculos/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteVehiculo(int id)
    {
        var result = await _repository.DeleteAsync(id);
        if (!result)
        {
            return NotFound();
        }
        return NoContent(); // Devuelve 204 No Content
    }
}