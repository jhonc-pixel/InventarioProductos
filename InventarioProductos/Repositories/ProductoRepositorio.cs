using System;
using System.Collections.Generic;
using System.Linq;
using InventarioProductos.Data;
using InventarioProductos.Models;

namespace InventarioProductos.Repositories
{
    /// <summary>
    /// Implementación del CRUD con Entity Framework.
    /// Cada operación abre su propio contexto (unidad de trabajo corta).
    /// </summary>
    public class ProductoRepositorio : IProductoRepositorio
    {
        // CREATE
        public Productos Crear(Productos producto)
        {
            Validar(producto.Producto, producto.Precio, producto.Stock);

            using (var db = new InventarioContext())
            {
                db.Productos.Add(producto);
                db.SaveChanges();          // INSERT
                return producto;           // El Id ya viene asignado por la BD
            }
        }

        // READ (todos)
        public List<Productos> ListarTodos()
        {
            using (var db = new InventarioContext())
            {
                return db.Productos.OrderBy(p => p.Id).ToList();   // SELECT
            }
        }

        // READ (por Id)
        public Productos BuscarPorId(int id)
        {
            using (var db = new InventarioContext())
            {
                return db.Productos.Find(id);                      // SELECT ... WHERE Id = @id
            }
        }

        // UPDATE (precio y/o stock)
        public bool Actualizar(int id, decimal? nuevoPrecio, int? nuevoStock)
        {
            using (var db = new InventarioContext())
            {
                var producto = db.Productos.Find(id);
                if (producto == null) return false;

                decimal precio = nuevoPrecio ?? producto.Precio;
                int stock = nuevoStock ?? producto.Stock;
                Validar(producto.Producto, precio, stock);

                producto.Precio = precio;
                producto.Stock = stock;
                db.SaveChanges();          // UPDATE
                return true;
            }
        }

        // DELETE
        public bool Eliminar(int id)
        {
            using (var db = new InventarioContext())
            {
                var producto = db.Productos.Find(id);
                if (producto == null) return false;

                db.Productos.Remove(producto);
                db.SaveChanges();          // DELETE
                return true;
            }
        }

        private static void Validar(string nombre, decimal precio, int stock)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del producto es obligatorio.");
            if (precio < 0)
                throw new ArgumentException("El precio no puede ser negativo.");
            if (stock < 0)
                throw new ArgumentException("El stock no puede ser negativo.");
        }
    }
}
