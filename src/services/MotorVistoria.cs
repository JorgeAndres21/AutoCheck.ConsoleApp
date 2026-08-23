using autoCheck;

public class MotorVistoria
{
    List<Veiculo> ListaDeVistoriados = new List<Veiculo>();
    // public int totalPontos { get; set; }
    public void ExecutarPrograma()
    {
        bool motorAtivo = true;
        Console.WriteLine("=================================================================");
        Console.WriteLine("\tAUTOCHECK.NET - MOTOR VISTORIA");
        Console.WriteLine("=================================================================");

        do
        {
            Console.WriteLine("1 - Realizar nova vistoria.");
            Console.WriteLine("2 - Exibir relatório das vistorias.");
            Console.WriteLine("3 - Sair.");
            Console.Write("Escolha uma opção: ");
            bool opcaoBool = int.TryParse(Console.ReadLine(), out int opcaoInt);

            if (opcaoInt == 1)
            {
                string? tipoVeiculo = "";

                while (string.IsNullOrWhiteSpace(tipoVeiculo) || !VeiculoValido(tipoVeiculo))
                {
                    Console.WriteLine("Qual é o tipo de Veiculo? (Carro, Moto ou Caminhão): ");
                    tipoVeiculo = Console.ReadLine();
                }
                if (VeiculoValido(tipoVeiculo))
                {
                    string textoFormatado = tipoVeiculo.ToLower();
                    if (textoFormatado == "carro")
                    {
                        ListaDeVistoriados.Add(new Carro());
                    }
                }
            }
            else if (opcaoInt == 2)
            {
                foreach (Veiculo veiculo in ListaDeVistoriados)
                {
                    Console.WriteLine($"\nMarca: {veiculo.marca}");
                    Console.WriteLine($"Modelo: {veiculo.modelo}");
                    Console.WriteLine($"Ano: {veiculo.ano}");
                    Console.WriteLine($"Quilometragem: {veiculo.quilometragem}");
                    switch (veiculo)
                    {
                        case Carro carro:
                            Console.WriteLine($"Quantidade de portas: {carro.qntdPortas}\n");
                            break;
                        case Moto:
                            break;
                        case Caminhao:
                            break;
                    }
                }
            }
        } while (motorAtivo);
    }
    private static bool VeiculoValido(string tipoVeiculo)
    {
        bool validacao;
        string textoFormatado = tipoVeiculo.ToLower();

        if (textoFormatado == "carro")
        {
            validacao = true;
        }
        else
            if (textoFormatado == "moto")
            {
                validacao = true;
            }
            else
                if (textoFormatado == "caminhao" || textoFormatado == "caminhão")
                {
                    validacao = true;
                }
                else
                {
                    validacao = false;
                }
        return validacao;
    }
}