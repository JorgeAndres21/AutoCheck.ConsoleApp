using autoCheck;

public class MotorVistoria
{
    List<Veiculo> ListaDeVistoriados = new List<Veiculo>();
    public int pontuacaoTotal { get; set; }
    public void ExecutarPrograma() // Roda todo o Motor de vistoria
    {
        bool motorAtivo = true;
        Console.WriteLine("=================================================================");
        Console.WriteLine("\tAUTOCHECK.NET - MOTOR VISTORIA");
        Console.WriteLine("=================================================================");

        do
        {
            Console.WriteLine("\n1 - Realizar nova vistoria.");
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
                    else if (textoFormatado == "caminhao" || textoFormatado == "caminhão")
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
                            Console.WriteLine($"- Quantidade de portas: {carro.qntdPortas}\n");
                            break;
                        case Moto moto:
                            Console.WriteLine($"- Cilindradas: {moto.cilindradas}cc\n");
                            break;
                        case Caminhao caminhao:
                            Console.WriteLine($"- Quantidade de Eixos: {caminhao.qntdEixos}\n");
                            Console.WriteLine($"- Capacidade de carga (Toneladas): {caminhao.capacidadeCargaToneladas}tn\n");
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
                            pontos = 5;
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
                    TipoCorrecaoVeiculo(veiculo.VistoriaRealizada);
                    pontuacaoTotal = 0;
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
    private bool VeiculoValido(string tipoVeiculo) // Valida que a entrada do usuario seja só [carro, moto, caminhao]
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
    private void ImprimirRelatorio(double percentual) // Imprime no terminal se o veiculo esta apto para a compra/venda
    {
        if (percentual <= 100 && percentual >= 90)
        {
            Console.WriteLine($"Percentual atingido: {percentual:F2}%.");
            Console.WriteLine($"Clasificação final: Aprovado com excêlencia.");
            Console.WriteLine($"Ação corporativa: Liberado para compra/venda.\n");
        }
        else if (percentual <= 89 && percentual >= 60)
        {
            Console.WriteLine($"Percentual atingido: {percentual:F2}%.");
            Console.WriteLine($"Clasificação final: Aprovado com Apontamentos.");
            Console.WriteLine($"Ação corporativa: Exige desconto na compra para reparos na oficina\n");
        }
        else
        {
            Console.WriteLine($"Percentual atingido: {percentual:F2}%.");
            Console.WriteLine($"Clasificação final: Reprovado na vistoria.");
            Console.WriteLine($"Ação corporativa: Veiculo recusado pela concessionária.\n");
        }
    }
    private void TipoCorrecaoVeiculo(List<ItemVistoria> itens) // Imprime no terminal o tipo de manutenção que se deve de fazer debendendo do status
    {
        var acoesManutencao = new Dictionary<(string Item, string Status), string>
    {
    //  STATUS: RUIM 
        { ("Motor", "ruim"), "Retífica do bloco." },
        { ("Transmissão", "ruim"), "Troca do kit de engrenagens." },
        { ("Freios", "ruim"), "Troca imediata dos discos e pinças." },
        { ("Rodas", "ruim"), "Substituição do aro trincado e substituição de pneus." },
        { ("Lataria", "ruim"), "Reparo estrutural da coluna ou chassi." },
        { ("Farois", "ruim"), "Substituição completa do conjunto óptico." },
        { ("Sistema elétrico", "ruim"), "Substituição do alternador queimado." },
        { ("Triângulo de sinalização", "ruim"), "Substituição imediata do triângulo quebrado." },
        { ("Estepe e macaco", "ruim"), "Troca do macaco empenado e substituição do estepe ou desgastado." },
        { ("Pezinho lateral", "ruim"), "Troca da mola quebrada." },
        { ("Manetes freio/embreagem", "ruim"), "Substituição urgente do manete quebrado." },
        { ("Tacógrafo", "ruim"), "Reparo imediato por travamento do mecanismo." },
        { ("Trava e lona da caçamba", "ruim"), "Troca do mecanismo de trava quebrado." },

    //  STATUS: REGULAR 
        { ("Motor", "regular"), "Troca do óleo e dos filtros de ar e combustível." },
        { ("Transmissão", "regular"), "Substituição do fluido de câmbio e regulagem da embreagem." },
        { ("Freios", "regular"), "Inspeção do nível do fluido e substituição das pastilhas." },
        { ("Rodas", "regular"), "Alinhamento da suspensão, balanceamento e rodízio dos pneus." },
        { ("Lataria", "regular"), "Aplicação de proteção anticorrosiva." },
        { ("Farois", "regular"), "Regulagem do foco de luz e limpeza das lentes amareladas." },
        { ("Sistema elétrico", "regular"), "Teste de carga da bateria e verificação dos cabos e aterramento." },
        { ("Triângulo de sinalização", "regular"), "Verificação das travas de fixação e limpeza da superfície refletiva." },
        { ("Estepe e macaco", "regular"), "Calibragem da pressão do estepe e lubrificação do fuso do macaco." },
        { ("Pezinho lateral", "regular"), "Lubrificação da articulação e verificação da tensão da mola de retorno." },
        { ("Manetes freio/embreagem", "regular"), "Regulagem do curso livre e lubrificação dos cabos de acionamento." },
        { ("Tacógrafo", "regular"), "Calibração do equipamento e selagem anual do disco/sensor." },
        { ("Trava e lona da caçamba", "regular"), "Inspeção visual contra rasgos na lona e lubrificação dos ganchos e trincos." }
    };

        Console.WriteLine("\n# ITENS CRÍTICOS / REPROVADOS\n");

        foreach (ItemVistoria item in itens)
        {
            bool acaoBool = acoesManutencao.TryGetValue((item.nome, item.status), out string? acao);
            if (item.status == "ruim")
            {
                Console.WriteLine($"- {item.nome}: {acao}");
            }
        }
        Console.WriteLine("\n# ITENS DE ATENÇÃO\n");
        foreach (ItemVistoria item in itens)
        {
            bool acaoBool = acoesManutencao.TryGetValue((item.nome, item.status), out string? acao);
            if (item.status == "regular")
            {
                Console.WriteLine($"- {item.nome}: {acao}");
            }
        }
    }
}