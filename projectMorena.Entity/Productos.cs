using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projectMorena.Entity
{
    public partial class Productos
    {
        public int ProductId { get; set; }
        public string? FullName { get; set; }
        public string? Description { get; set; }
        public string? UrlImage { get; set; }
        public decimal? Price { get; set; }
        public int IsActive { get; set; }

        public virtual Categoria? CategoriaIdNavigation { get; set; }


    }
}