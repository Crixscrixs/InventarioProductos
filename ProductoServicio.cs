using InventarioProductos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class ProductoServicio
{
    private readonly InventarioContext _db = new InventarioContext();

    public void Crear(Productos p)
    {
        _db.Productos.Add(p);
        _db.SaveChanges();
    }

    public List<Productos> ListarTodos()
    {
        return _db.Productos.ToList();
    }

    public Productos BuscarPorId(int id)
    {
        return _db.Productos.Find(id);
    }

    public bool Actualizar(int id, decimal precio, int stock)
    {
        var producto = _db.Productos.Find(id);
        if (producto == null) return false;

        producto.Precio = precio;
        producto.Stock = stock;
        _db.SaveChanges();
        return true;
    }

    public bool Eliminar(int id)
    {
        var producto = _db.Productos.Find(id);
        if (producto == null) return false;

        _db.Productos.Remove(producto);
        _db.SaveChanges();
        return true;
    }
}