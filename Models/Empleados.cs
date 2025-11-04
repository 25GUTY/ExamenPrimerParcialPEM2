using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using TableAttribute = SQLite.TableAttribute;

namespace Examen1PEM2.Models
{
    [Table("Empleados")]
    public class Empleados
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [SQLite.MaxLength(100)]
        public string Nombre { get; set; }

        public DateTime FechaIngreso { get; set; }

        [SQLite.MaxLength(100)]
        public string Puesto { get; set; }

        [Unique]
        public string Correo { get; set; }

        public string Foto { get; set; }
    }
}
