using System;

namespace Systems
{
    public static class Escolha
    {
        public static void Operar()
        {
            int opcao = 0;

            while (opcao != 4)
            {
                Console.Clear();
                System_Interface.Desenhar_Quadro_Externo();

                opcao = Campo_de_Usuario.MostraMenu();

                Console.Clear();
                System_Interface.Desenhar_Quadro_Externo();

                switch (opcao)
                {
                    case 1:
                        Cadastro.CadastrarUsuario();
                        break;

                    case 2:
                        Listar.ListarUsuarios();
                        break;

                    case 3:
                        Remover.RemoverUsuario();
                        break;

                    case 4:
                        Campo_de_Usuario.EscreverCentralizado(
                            "Encerrando o sistema...",
                            Console.WindowHeight / 2
                        );
                        break;

                    default:
                        Campo_de_Usuario.EscreverCentralizado(
                            "Opção inválida!",
                            Console.WindowHeight / 2
                        );
                        break;
                }

                Console.ReadKey();
            }
        }
    }
}
