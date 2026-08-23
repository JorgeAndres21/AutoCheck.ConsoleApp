# Autocheck - Vistoria

> Esta aplicação tem como objetivo receber de forma técnica (por via consola) todos os itens de um veiculo para comprovar se esta apto para compra/venda

# Como funciona:

    Ao rodar, o sistema imprimirá no terminal as opções a seguir,
    esperando a entrada de um número enteiro (1, 2 ou 3) para a escolha do menu

    exemplo:
        1 - Realizar nova vistoria.
        2 - Exibir relatório das vistorias.
        3 - Sair.

    - Se for [ 1 ], o sistema perguntará ao usuário qual é o tipo de veiculo a vistoriar (Carro, Moto ou Caminhão),
    após o usuário inserir a informação, virão uma série de perguntas para registrar a vistoria,
    entre elas Marca, Modelo, ano, etc.
    Depois do registro, será preciso responder sobre o estado de algumas partes do veiculo
    (Dependendo de qual seja, terá diferentes perguntas)

    - Se for [ 2 ], o programa imprimirá as informações sobre todos os veiculos vistoriados.
    Caso não tenha sido feito nenhuma vistoria, o sistema imprimirá uma mensagem avisando ao usuário.

    - Se for [ 3 ], a aplicação encerrará.

# Como executar:

    - Pré-requisitos: Antes de começar é necessário ter instalado na sua maquina o
    [SDK .Net] já que, todo o codigo foi esctrito em C# também é recomendado ter instalado
    um bom editor de codigo, como por exemplo Visual Studio Code.

    1. Clone esse repósitorio: https://github.com/JorgeAndres21/AutoCheck.ConsoleApp.git
    2. Basta só digitar na consola (No caso de estar usando o Vs Code): dotnet run
    e pronto, o programa estará rodando
