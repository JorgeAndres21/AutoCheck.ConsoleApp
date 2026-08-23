namespace autoCheck
{
    public abstract class Veiculo
    {
        public string? marca { get; set; }
        public string? modelo { get; set; }
        public int ano { get; set; }
        public int quilometragem { get; set; }
        public List<ItemVistoria> VistoriaRealizada = new List<ItemVistoria>();

        public void AdicionarItemVistoriado(string nome, string status) // Adiciona um novo item na lista VistoriaRealizada
        {
            VistoriaRealizada.Add(new ItemVistoria(nome, status));
        }
        public void VistoriarItens() // Lê todos os itens á vistoriar e chama o metodo AdicionarItemVistoriado
        {
            foreach (string itemObrigatorio in ObterCheckListObrigatorio())
            {
                string? statusReadLine = "";

                while (string.IsNullOrWhiteSpace(statusReadLine) || !ItemVistoria.ValidarStatus(statusReadLine))
                {
                    Console.Write($"[{itemObrigatorio}] Digite o status: ");
                    statusReadLine = Console.ReadLine();
                }
                AdicionarItemVistoriado(itemObrigatorio, statusReadLine);
            }
        }
        public virtual List<string> ObterCheckListObrigatorio() // Retorna todos os itens que por padrão todos os veiculos devem vistoriar
        {
            return ["Motor", "Transmissão", "Freios", "Rodas", "Lataria", "Farois", "Sistema elétrico"];
        }
        public virtual void ConstruirClasse(params string[] props) // Constroi a classe quando não tem argumentos
        {
            bool propIntBool;
            string? propString;

            foreach (string prop in props)
            {
                if (prop != "qntdEixos" && prop != "capacidadeCargaToneladas")
                {
                    Console.Write($"{prop}: ");
                }
                if (prop == "ano" || prop == "quilometragem")
                {

                    propIntBool = int.TryParse(Console.ReadLine(), out int propInt);
                    while (!propIntBool)
                    {
                        Console.Write($"{prop}: ");
                        propIntBool = int.TryParse(Console.ReadLine(), out propInt);
                    }
                    if (prop == "ano")
                    {
                        ano = propInt;
                    }
                    if (prop == "quilometragem")
                    {
                        quilometragem = propInt;
                    }
                }
                else if (prop == "marca" || prop == "modelo")
                {
                    propString = Console.ReadLine();
                    if (prop == "marca")
                    {
                        marca = propString;
                    }
                    if (prop == "modelo")
                    {
                        modelo = propString;
                    }
                }
            }
        }
    }
}