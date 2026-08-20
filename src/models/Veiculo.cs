namespace autoCheck
{
    public abstract class Veiculo
    {
        public string? marca { get; set; }
        public string? modelo { get; set; }
        public int ano { get; set; }
        public int quilometragem { get; set; }
        public List<ItemVistoria> VistoriaRealizada = new List<ItemVistoria>();

        public void AdicionarItemVistoriado(string nome, string status)
        {
            VistoriaRealizada.Add(new ItemVistoria(nome, status));
        }
        public void VistoriarItens()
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
        public virtual List<string> ObterCheckListObrigatorio()
        {
            return ["Motor", "Transmissão", "Freios", "Rodas", "Lataria", "Farois", "Sistema elétrico"];
        }
    }
}