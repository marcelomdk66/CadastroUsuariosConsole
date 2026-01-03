using System;

namespace Systems
{
    public static class Campo_de_Usuario
    {
        public static int MostraMenu()
        {
            int linhaBase = Console.WindowHeight / 2 - 4;
            int opcao;

            EscreverCentralizado("==== SISTEMA DE CADASTRO ====", linhaBase);
            EscreverCentralizado("1 -> Cadastrar usuário", linhaBase + 1);
            EscreverCentralizado("2 -> Listar usuários", linhaBase + 2);
            EscreverCentralizado("3 -> Remover usuário", linhaBase + 3);
            EscreverCentralizado("4 -> Sair", linhaBase + 4);
            EscreverCentralizado("Escolha uma opção (1-4):", linhaBase + 6);

            Console.SetCursorPosition(
                (Console.WindowWidth - 2) / 2,
                linhaBase + 7
            );

            while (!int.TryParse(Console.ReadLine(), out opcao) || opcao < 1 || opcao > 4)
            {
                EscreverCentralizado("Opção inválida. Digite entre 1 e 4.", linhaBase + 9);
                Console.SetCursorPosition(
                    (Console.WindowWidth - 2) / 2,
                    linhaBase + 7
                );
            }

            return opcao;
        }

        public static void EscreverCentralizado(string texto, int linha)
        {
            int coluna = (Console.WindowWidth - texto.Length) / 2;
            if (coluna < 0) coluna = 0;

            Console.SetCursorPosition(coluna, linha);
            Console.Write(texto);
        }
    }
}
