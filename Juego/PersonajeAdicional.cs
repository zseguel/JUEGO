using System;

namespace Juego
{
    internal class PersonajeAdicional : Personaje
    {
        private static Random rnd = new Random();

        public PersonajeAdicional(string nombre, int vida, int ataque)
            : base(nombre, vida, ataque)
        {
        }

        public override void atacar(Personaje objetivo)
        {
            int danio = getAtaque();

            double variacion = rnd.NextDouble() * 0.4 - 0.2;
            danio = (int)Math.Round(danio * (1 + variacion));

            Console.WriteLine($"{getNombre()} usa un ataque impredecible");
            Console.WriteLine($"{getNombre()} ataca a {objetivo.getNombre()}");

            objetivo.recibirDanio(danio);
        }
    }
}