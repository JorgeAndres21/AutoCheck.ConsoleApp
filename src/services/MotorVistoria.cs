using autoCheck;

public class MotorVistoria
{
    List<Veiculo> ListaDeVistoriados = new List<Veiculo>();
    public int pontuacaoTotal { get; set; }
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
                    Console.Write("Qual é o tipo de Veiculo? (Carro, Moto ou Caminhão): ");
                    tipoVeiculo = Console.ReadLine();
                }
                if (VeiculoValido(tipoVeiculo))
                {
                    string textoFormatado = tipoVeiculo.ToLower();
                    if (textoFormatado == "carro")
                    {
                        ListaDeVistoriados.Add(new Carro());
                    }
                    else if (textoFormatado == "moto")
                    {
                        ListaDeVistoriados.Add(new Moto());
                    }
                    else if (textoFormatado == "caminhao")
                    {
                        ListaDeVistoriados.Add(new Caminhao());
                    }

                }
            }
            else if (opcaoInt == 2)
            {
                if (ListaDeVistoriados.Count < 1)
                {
                    Console.WriteLine("\nNENHUMA VISTORIA ENCONTRADA\n");
                }
                int index = 1;

                foreach (Veiculo veiculo in ListaDeVistoriados)
                {
                    Console.WriteLine($"\n[{index}/{ListaDeVistoriados.Count}] PROCESSANDO VISTORIA...");
                    Console.WriteLine("\n------------------------------------------\n");
                    Console.WriteLine("> DADOS DO VEÍCULO:\n");
                    Console.WriteLine($"- Marca: {veiculo.marca}\n");
                    Console.WriteLine($"- Modelo: {veiculo.modelo}\n");
                    Console.WriteLine($"- Ano: {veiculo.ano}\n");
                    Console.WriteLine($"- Quilometragem: {veiculo.quilometragem}\n");
                    switch (veiculo)
                    {
                        case Carro carro:
                            Console.WriteLine($"Quantidade de portas: {carro.qntdPortas}\n");
                            break;
                        case Moto moto:
                            Console.WriteLine($"Cilindradas: {moto.cilindradas}cc\n");
                            break;
                        case Caminhao caminhao:
                            Console.WriteLine($"Quantidade de Eixos: {caminhao.qntdEixos}\n");
                            Console.WriteLine($"Capacidade de carga (Toneladas): {caminhao.capacidadeCargaToneladas}tn\n");
                            break;
                    }
                    Console.WriteLine($"> AVALIAÇÃO DOS ITENS INSPECINADOS ({veiculo.VistoriaRealizada.Count} ITENS)\n");
                    foreach (ItemVistoria item in veiculo.VistoriaRealizada)
                    {
                        string pointer;
                        int pontos = 0;
                        if (item.status.ToLower() == "bom")
                        {
                            pontos = 10;
                            pointer = "OK";
                        }
                        else if (item.status.ToLower() == "regular")
                        {
                            pontos = 0;
                            pointer = "!";
                        }
                        else
                        {
                            pointer = "X";
                        }
                        pontuacaoTotal += pontos;
                        Console.WriteLine($"[{pointer}] {item.nome} ---> {item.status} ({pontos}Pts)\n");
                    }
                    index += 1;
                    int totalPontosPosiveis = veiculo.VistoriaRealizada.Count * 10;
                    double precentualAprovacao = (double)pontuacaoTotal / totalPontosPosiveis * 100;

                    Console.WriteLine("> RESUMO DA PONTUAÇÃO\n");
                    Console.WriteLine($"Pontuação atingida: {pontuacaoTotal}Pts de {totalPontosPosiveis}Pts\n");
                    Console.WriteLine($"Percentual de aprovação: {precentualAprovacao:F2}%\n");

                    Console.WriteLine("> RELATÓRIO DE MANUTENÇÃO E RECOMENDAÇÕES DA OFICINA\n");
                    if (precentualAprovacao <= 100 && precentualAprovacao >= 90)
                    {
                        //
                    }
                    else if (precentualAprovacao <= 89 && precentualAprovacao >= 60)
                    {
                        //
                    }
                    else
                    {
                        //
                    }
                }
                Console.WriteLine("=================================================================");
                Console.WriteLine("\tFIM DO PROCESSO DE VISTORIAS");
                Console.WriteLine("=================================================================");
            }
            else if (opcaoInt == 3)
            {
                Console.WriteLine("\nAté mais!\n");
                motorAtivo = false;
            }
        } while (motorAtivo);
    }
    private bool VeiculoValido(string tipoVeiculo)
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