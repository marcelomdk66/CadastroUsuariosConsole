using System;

namespace Systems
{
    public static class System_Interface
    {
        public static int largura = Console.WindowWidth;
        public static int altura = Console.WindowHeight;
        public static void Desenhar_Quadro_Externo()
        {

            Console.SetCursorPosition(0, 0);
            Console.Write("╔" + new string('═', largura - 2) + "╗");

            for (int i = 1; i < altura - 1; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write("║");

                Console.SetCursorPosition(largura - 1, i);
                Console.Write("║");
            }
            Parte_De_Quadro_Interno();
        }
        public static void Parte_De_Quadro_Interno()
        {
            Console.SetCursorPosition(0, altura - 1);
            Console.Write("╚" + new string('═', largura - 2) + "╝");
            ////////////////Parte_De_Quadro_Interno//////////////////
            Console.SetCursorPosition(10, 4);
            Console.Write("╔" + new string('═', largura - 21) + "╗");

            for (int i = 5; i < 25; i++)
            {
                Console.SetCursorPosition(largura - 110, i); Console.Write("║");
                Console.SetCursorPosition(largura - 10, i); Console.Write("║");
            }

            Console.SetCursorPosition(10, 25);
            Console.Write("╚" + new string('═', largura - 21) + "╝");
        }
    }
}
