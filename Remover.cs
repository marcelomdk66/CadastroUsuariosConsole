using System;
using System.IO;
using System.Collections.Generic;

namespace Systems
{
    public static class Remover
    {
        public static void RemoverUsuario()
        {
            Cadastro.GarantirArquivo();

            string caminho = Cadastro.CaminhoArquivo;
            string[] usuarios = File.ReadAllLines(caminho);

            int linhaBase = Console.WindowHeight / 2 - 4;

            Campo_de_Usuario.EscreverCentralizado(
                    "==== REMOVER USUÁRIO ====",
                    linhaBase
                );

            if (usuarios.Length == 0)
            {
                Campo_de_Usuario.EscreverCentralizado(
                    "Nenhum usuário cadastrado.",
                    linhaBase + 2
                );
                return;
            }

            // Exibe usuários numerados
            for (int i = 0; i < usuarios.Length; i++)
            {
                Campo_de_Usuario.EscreverCentralizado(
                    $"{i + 1} - {usuarios[i]}",
                    linhaBase + 2 + i
                );
            }

            Campo_de_Usuario.EscreverCentralizado(
                "Digite o número do usuário a remover:",
                linhaBase + 3 + usuarios.Length
            );

            Console.SetCursorPosition(
                (Console.WindowWidth / 2) - 2,
                linhaBase + 4 + usuarios.Length
            );

            if (!int.TryParse(Console.ReadLine(), out int opcao) ||
                opcao < 1 || opcao > usuarios.Length)
            {
                Campo_de_Usuario.EscreverCentralizado(
                    "Opção inválida!",
                    linhaBase + 6 + usuarios.Length
                );
                return;
            }

            var listaAtualizada = new List<string>(usuarios);
            string removido = listaAtualizada[opcao - 1];
            listaAtualizada.RemoveAt(opcao - 1);

            File.WriteAllLines(caminho, listaAtualizada);

            Campo_de_Usuario.EscreverCentralizado(
                $"Usuário '{removido}' removido com sucesso!",
                linhaBase + 6 + usuarios.Length
            );
        }
    }
}
