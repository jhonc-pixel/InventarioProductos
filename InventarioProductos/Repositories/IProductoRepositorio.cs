using System.Collections.Generic;
using InventarioProductos.Models;

namespace InventarioProductos.Repositories
{
    /// <summary>
    /// Abstracción de las operaciones CRUD: el formulario no conoce Entity Framework.
    /// </summary>
    public interface IProductoRepositorio
    {
        Productos Crear(Productos producto);                          // Create
        List<Productos> ListarTodos();                                // Read
        Productos BuscarPorId(int id);                                // Read
        bool Actualizar(int id, decimal? nuevoPrecio, int? nuevoStock); // Update
        bool Eliminar(int id);                                        // Delete
    }
}
