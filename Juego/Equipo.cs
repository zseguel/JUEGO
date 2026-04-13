using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juego
{
    internal class Equipo
    {

        private int modificadorAtaque;
        private int modificadorArmadura;

        public Equipo(int modificadorAtaque, int modificadorArmadura)
        {
            this.modificadorAtaque = modificadorAtaque;
            this.modificadorArmadura = modificadorArmadura;
        }

        public int getModificadorAtaque()
        {
            return modificadorAtaque;
        }

        public int getModificadorArmadura()
        {
            return modificadorArmadura;
        }
    }
}

