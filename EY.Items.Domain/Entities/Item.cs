using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EY.Items.Domain.Entities
{
    public class Item
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public string? ImagenUrl { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
