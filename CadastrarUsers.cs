using System;
using System.IO;

namespace Systems
{
    public static class Cadastro
    {
        public static readonly string CaminhoArquivo = "usuarios.txt";

        public static void CadastrarUsuario()
        {
            GarantirArquivo();

            int linhaBase = Console.WindowHeight / 2 - 3;

            Campo_de_Usuario.EscreverCentralizado(
                "==== SISTEMA DE CADASTRO ====",
                linhaBase
            );

            Campo_de_Usuario.EscreverCentralizado(
                "Digite o nome do usuário:",
                linhaBase + 1
            );

            Console.SetCursorPosition(
                (Console.WindowWidth / 2) - 10,
                linhaBase + 2
            );

            string nome = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome))
            {
                Campo_de_Usuario.EscreverCentralizado(
                    "Nome inválido!",
                    linhaBase + 4
                );
                return;
            }

            File.AppendAllText(
                CaminhoArquivo,
                nome + Environment.NewLine
            );

            Campo_de_Usuario.EscreverCentralizado(
                $"Usuário '{nome}' salvo com sucesso!",
                linhaBase + 4
            );
        }

        public static void GarantirArquivo()
        {
            if (!File.Exists(CaminhoArquivo))
            {
                File.Create(CaminhoArquivo).Close();
            }
        }
    }
}
