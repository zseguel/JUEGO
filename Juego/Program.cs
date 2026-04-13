using System;

namespace Juego
{
    class Juego
    {
        public static void Main()
        {
            // No modificar desde aquí ...
            Personaje sacerdote = new Sacerdote("Samson", 30, 5);
            Personaje barbaro = new Barbaro("Dave", 30, 7, 10);
            Equipo tunica = new Armadura(5);
            Equipo hacha = new Arma(6);

            sacerdote.Equipar(tunica);
            barbaro.Equipar(hacha);

            Personaje? ganador = Batalla(barbaro, sacerdote);
            // ... hasta aquí

            if (ganador != null)
            {
                Console.WriteLine($"Ganador: {ganador.getNombre()}");
            }
            else
            {
                Console.WriteLine("Nadie ha ganado");
            }

            if (ganador != null)
            {
                Console.WriteLine("\nCrea tu personaje:");

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("Vida: ");
                int vida = int.Parse(Console.ReadLine());

                Console.Write("Ataque: ");
                int ataque = int.Parse(Console.ReadLine());

                PersonajeAdicional nuevo = new PersonajeAdicional(nombre, vida, ataque);

                Equipo eq = new Equipo(5, 2);
                nuevo.Equipar(eq);

                Console.WriteLine("\nSegunda batalla:");

                Personaje? ganadorFinal = Batalla(ganador, nuevo);

                if (ganadorFinal != null)
                    Console.WriteLine($"Ganador final: {ganadorFinal.getNombre()}");
                else
                    Console.WriteLine("No hubo ganador en la segunda batalla");
            }
        }

        public static Personaje? Batalla(Personaje p1, Personaje p2)
        {
            while (p1.getVida() > 0 && p2.getVida() > 0)
            {
                Console.WriteLine();

                p1.atacar(p2);

                
                if (p2.getVida() <= 0) break;

                p2.atacar(p1);

                
                if (p1.getVida() <= 0) break;
            }

            if (p1.getVida() > 0) return p1;
            if (p2.getVida() > 0) return p2;

            return null;
        }
    }
}