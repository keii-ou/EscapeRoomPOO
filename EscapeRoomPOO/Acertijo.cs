using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomPOO
{
    abstract class Acertijo
    {
        public string Pregunta { get; set; }
        public int Intentos { get; set; }
        public abstract bool ValidarRespuesta(string respuesta);
    }
    interface IResoluble
    {
        bool Resolver(string respuesta);

    }
}
