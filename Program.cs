using System;

namespace Systems
{
    // Classe principal do programa
    // Responsável apenas por iniciar o sistema
    public class Programa
    {
        // Ponto de entrada da aplicação
        public static void Main(string[] args)
        {
            // Limpa qualquer conteúdo anterior do console
            Console.Clear();

            // Define a cor padrão do texto
            Console.ForegroundColor = ConsoleColor.Cyan;

            // Oculta o cursor para melhor aparência visual
            Console.CursorVisible = false;

            // Inicia o sistema chamando o controlador principal
            // Toda a lógica do menu e ações fica fora do Main
            Escolha.Operar();

            // Aguarda uma tecla antes de encerrar (segurança)
            Console.ReadKey();
        }
    }
}
