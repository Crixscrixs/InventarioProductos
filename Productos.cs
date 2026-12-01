using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventarioProductos
{
    public class Productos
    {
        public int Id { get; set; } 

        public string Producto
        { get; set; }

        public decimal Precio { get; set; }

        public int Stock { get; set; }
    }
}
