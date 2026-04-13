using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juego
{
    internal class Arma : Equipo
    {
        public Arma(int modificadorAtaque) : base(modificadorAtaque, 0)
        {
        }
    }
}
