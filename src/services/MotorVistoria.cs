using autoCheck;

public class MotorVistoria
{
    List<Veiculo> ListaDeVistoriados = new List<Veiculo>();
    public int pontuacaoTotal { get; set; }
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

                    ImprimirRelatorio(precentualAprovacao);

                    Console.WriteLine("> RELATÓRIO DE PENDÊNCIAS E APONTAMENTOS\n");
                    foreach (ItemVistoria item in veiculo.VistoriaRealizada)
                    {
                        Console.WriteLine("# ITENS CRÍTICOS / REPROVADOS");
                        if (item.status == "ruim")
                        {
                            Console.WriteLine($"- {item.status}: ");
                        }
                        else if (item.status == "regular")
                        {
                            Console.WriteLine($"- {item.status}: ");
                        }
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
    private void ImprimirRelatorio(double percentual)
    {
        if (percentual <= 100 && percentual >= 90)
        {
            Console.WriteLine($"Percentual atingido: {percentual}%.");
            Console.WriteLine($"Clasificação final: Aprovado com excêlencia.");
            Console.WriteLine($"Ação corporativa: Liberado para compra/venda.\n");
        }
        else if (percentual <= 89 && percentual >= 60)
        {
            Console.WriteLine($"Percentual atingido: {percentual}%.");
            Console.WriteLine($"Clasificação final: Aprovado com Apontamentos.");
            Console.WriteLine($"Ação corporativa: Exige desconto na compra para reparos na oficina\n");
        }
        else
        {
            Console.WriteLine($"Percentual atingido: {percentual}%.");
            Console.WriteLine($"Clasificação final: Reprovado na vistoria.");
            Console.WriteLine($"Ação corporativa: Veiculo recusado pela concessionária.\n");
        }
    }
    private void TipoCorrecaoVeiculo(params ItemVistoria[] itens)
    {
        Console.WriteLine("# ITENS CRÍTICOS / REPROVADOS");
        foreach (ItemVistoria item in itens)
        {
            string nomeDoItem = item.nome;
            if (item.status == "ruim")
            {
                switch (nomeDoItem)
                {
                    // Itens padrão
                    case "Motor":
                        Console.WriteLine($"- {nomeDoItem}: Retífica do bloco.");
                        break;
                    case "Transmissão":
                        Console.WriteLine($"- {nomeDoItem}: Troca do kit de engrenagens.");
                        break;
                    case "Freios":
                        Console.WriteLine($"- {nomeDoItem}: Troca imediata dos discos e pinças.");
                        break;
                    case "Rodas":
                        Console.WriteLine($"- {nomeDoItem}: Substituição do aro trincado e substituição de pneus.");
                        break;
                    case "Lataria":
                        Console.WriteLine($"- {nomeDoItem}: Reparo estrutural da coluna ou chassi.");
                        break;
                    case "Farois":
                        Console.WriteLine($"- {nomeDoItem}: Substituição completa do conjunto óptico.");
                        break;
                    case "Sistema elétrico":
                        Console.WriteLine($"- {nomeDoItem}: Substituição do alternador queimado.");
                        break;
                    // Carro
                    case "Triângulo de sinalização":
                        Console.WriteLine($"- {nomeDoItem}: Substituição imediata do triângulo quebrado.");
                        break;
                    case "Estepe e macaco":
                        Console.WriteLine($"- {nomeDoItem}: Troca do macaco empenado e substituição do estepe ou desgastado.");
                        break;
                    // Moto
                    case "Pezinho lateral":
                        Console.WriteLine($"- {nomeDoItem}: Troca da mola quebrada.");
                        break;
                    case "Manetes freio/embreagem":
                        Console.WriteLine($"- {nomeDoItem}: Substituição urgente do manete quebrado.");
                        break;
                    // Caminhão
                    case "Tacógrafo":
                        Console.WriteLine($"- {nomeDoItem}: Reparo imediato por travamento do mecanismo.");
                        break;
                    case "Trava e lona da caçamba":
                        Console.WriteLine($"- {nomeDoItem}: Troca do mecanismo de trava quebrado.");
                        break;
                }
            }
            else if (item.status == "regular")
            {
                switch (nomeDoItem)
                {
                    // Itens padrão
                    case "Motor":
                        Console.WriteLine($"- {nomeDoItem}: Troca do óleo e dos filtros de ar e combustível.");
                        break;
                    case "Transmissão":
                        Console.WriteLine($"- {nomeDoItem}: Substituição do fluido de câmbio e regulagem da embreagem.");
                        break;
                    case "Freios":
                        Console.WriteLine($"- {nomeDoItem}: Inspeção do nível do fluido e substituição das pastilhas.");
                        break;
                    case "Rodas":
                        Console.WriteLine($"- {nomeDoItem}: Alinhamento da suspensão, balanceamento e rodízio dos pneus.");
                        break;
                    case "Lataria":
                        Console.WriteLine($"- {nomeDoItem}: Aplicação de proteção anticorrosiva");
                        break;
                    case "Farois":
                        Console.WriteLine($"- {nomeDoItem}: Regulagem do foco de luz e limpeza das lentes amareladas.");
                        break;
                    case "Sistema elétrico":
                        Console.WriteLine($"- {nomeDoItem}: Teste de carga da bateria e verificação dos cabos e aterramento.");
                        break;
                    // Carro
                    case "Triângulo de sinalização":
                        Console.WriteLine($"- {nomeDoItem}: Troca do kit de engrenagens.");
                        break;
                    case "Estepe e macaco":
                        Console.WriteLine($"- {nomeDoItem}: Troca imediata dos discos e pinças.");
                        break;
                    // Moto
                    case "Pezinho lateral":
                        Console.WriteLine($"- {nomeDoItem}: Substituição do aro trincado e substituição de pneus.");
                        break;
                    case "Manetes freio/embreagem":
                        Console.WriteLine($"- {nomeDoItem}: Reparo estrutural da coluna ou chassi.");
                        break;
                    // Caminhão
                    case "Tacógrafo":
                        Console.WriteLine($"- {nomeDoItem}: Substituição completa do conjunto óptico.");
                        break;
                    case "Trava e lona da caçamba":
                        Console.WriteLine($"- {nomeDoItem}: Substituição do alternador queimado.");
                        break;
                }
            }
        }
    }
}