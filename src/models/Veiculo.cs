namespace autoCheck
{
    public abstract class Veiculo
    {
        public Veiculo(string marca, string modelo, int ano, int km)
        {
            Marca = marca;
            Modelo = modelo;
            Ano = ano;
            Quilometragem = km;
            VistoriarItens();
        }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Ano { get; set; }
        public int Quilometragem { get; set; }
        public List<ItemVistoria> VistoriaRealizada { get; set; } = [];

        public void AdicionarItemVistoriado(string nome, string status)
        {
            VistoriaRealizada.Append(new ItemVistoria(nome, status));
        }
        public void VistoriarItens()
        {
            foreach (string itemObrigatorio in ObterCheckListObrigatorio())
            {
                string? statusReadLine = "";

                while (string.IsNullOrWhiteSpace(statusReadLine) || ItemVistoria.ValidarStatus(statusReadLine))
                {
                    Console.WriteLine($"[{itemObrigatorio}] Digite o status");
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