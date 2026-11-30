using System.Data.Entity;
using InventarioProductos.Models;

namespace InventarioProductos.Data
{
    /// <summary>
    /// DbContext: gestiona la conexión con la base de datos y expone las tablas.
    /// La cadena de conexión "InventarioContext" está en App.config.
    /// </summary>
    public class InventarioContext : DbContext
    {
        static InventarioContext()
        {
            // Code First: crea la base de datos y la tabla a partir de las clases
            // la primera vez que se usa el contexto.
            Database.SetInitializer(new CreateDatabaseIfNotExists<InventarioContext>());
        }

        public InventarioContext() : base("name=InventarioContext")
        {
        }

        public DbSet<Productos> Productos { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Precio como decimal(10,2) en SQL Server
            modelBuilder.Entity<Productos>()
                .Property(p => p.Precio)
                .HasPrecision(10, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
