using System;
using System.IO;

namespace Systems
{
    public static class Listar
    {
        public static void ListarUsuarios()
        {
            Cadastro.GarantirArquivo();

            int linhaBase = Console.WindowHeight / 2 - 3;
            Campo_de_Usuario.EscreverCentralizado("==== USUÁRIOS CADASTRADOS ====", linhaBase);

            string[] usuarios = File.ReadAllLines(Cadastro.CaminhoArquivo);

            if (usuarios.Length == 0)
            {
                Campo_de_Usuario.EscreverCentralizado(
                    "Nenhum usuário cadastrado!",
                    linhaBase + 2
                );
                return;
            }

            for (int i = 0; i < usuarios.Length; i++)
            {
                Campo_de_Usuario.EscreverCentralizado(
                    $"{i + 1}. {usuarios[i]}",
                    linhaBase + 2 + i
                );
            }
        }
    }
}
