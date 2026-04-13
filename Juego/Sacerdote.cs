using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juego
{
    internal class Sacerdote: Personaje 
        {
           
            private static Random rnd = new Random();

            public Sacerdote(string nombre, int vida, int ataque)
                : base(nombre, vida, ataque)
            {
            }

            public override void recibirDanio(int danio)
            {
                if (rnd.Next(1, 5) == 1)
                {
                    Console.WriteLine($"Las plegarias de {getNombre()} han sido escuchadas");
                    danio = (int)Math.Round(danio / 2.0);
                }

                base.recibirDanio(danio);
            }
        }
    }