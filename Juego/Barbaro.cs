

namespace Juego
{
    internal class Barbaro : Personaje
    {
        private int furia; 

        public Barbaro(string nombre, int vida, int ataque, int furia)
            : base(nombre, vida, ataque)
        {
            this.furia = furia;
        }

        public override void atacar(Personaje objetivo)
        {
            int danio = getAtaque();

            if (furia >= 3)
            {
                Console.WriteLine($"{getNombre()} ataca furioso");
                furia -= 3;
                danio = (int)Math.Round(danio * 1.15);
            }
            else
            {
                Console.WriteLine($"{getNombre()} está cansado");
                danio = (int)Math.Round(danio * 0.5);
            }

            Console.WriteLine($"{getNombre()} ataca a {objetivo.getNombre()}");
            objetivo.recibirDanio(danio);
        }
    }
}
    