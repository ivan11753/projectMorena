using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projectMorena.Entity
{
    public partial class Usuarios
    {
        public int  UsuarioId { get; set; }
        public string? FullName  { get; set; }
        public string? Mail { get; set; }
        public string? Password { get; set; }
        public int IsActive { get; set; }

    }
}