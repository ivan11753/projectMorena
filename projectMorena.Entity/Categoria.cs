using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projectMorena.Entity
{
    public partial class Categoria
    {
        public int CategoriaId { get; set; }
        public string? Description { get; set; }
        public int IsActive { get; set; }

        public virtual ICollection<Producto> Productos { get; set; }
    }
}