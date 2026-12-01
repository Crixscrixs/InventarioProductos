using InventarioProductos;
using System.Data.Entity;

public class InventarioContext : DbContext
{
    public InventarioContext()
        : base(@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventarioProductosDB;Integrated Security=True")
    {
    }

    public DbSet<Productos> Productos { get; set; }
}