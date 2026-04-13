using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juego
{
    internal class Personaje
    {
        private string nombre;
        private int vida;
        private int ataque;
        private Equipo? equipo;

        public Personaje(string nombre, int vida, int ataque)
        {
            this.nombre = nombre;
            this.vida = vida;
            this.ataque = ataque;
            this.equipo = null;
        }

        public string getNombre()
        {
            return nombre;
        }

        public int getVida()
        {
            return vida;
        }

        public int getAtaque()
        {
            int extra = (equipo != null) ? equipo.getModificadorAtaque() : 0;
            return ataque + extra;
        }

        public int getArmadura()
        {
            return (equipo != null) ? equipo.getModificadorArmadura() : 0;
        }

        public virtual void atacar(Personaje objetivo)
        {
            Console.WriteLine($"{nombre} ataca a {objetivo.getNombre()}");
            objetivo.recibirDanio(getAtaque());
        }

        public virtual void recibirDanio(int danio)
        {
            int armadura = getArmadura();
            int danioFinal = danio - armadura;

            if (danioFinal < 1) danioFinal = 1;

            vida -= danioFinal;

            if (vida < 0) vida = 0;

            if (vida == 0)
                Console.WriteLine($"{nombre} recibe {danioFinal} puntos de daño. Ha muerto :(");
            else
                Console.WriteLine($"{nombre} recibe {danioFinal} puntos de daño");
        }

        public void Equipar(Equipo equipo)
        {
            this.equipo = equipo;
        }
    }
}

