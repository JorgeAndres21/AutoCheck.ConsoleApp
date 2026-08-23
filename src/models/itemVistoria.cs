namespace autoCheck
{
    public class ItemVistoria
    {
        public ItemVistoria(string nome, string status)
        {
            this.nome = nome;
            this.status = status;
        }
        public string nome { get; set; }
        public string status { get; set; }

        public static bool ValidarStatus(string status) // Valida que entrada do usuario seja só [bom, regular, ruim]
        {
            bool validacao;
            if (status.ToLower() == "bom" || status.ToLower() == "regular" || status.ToLower() == "ruim")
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
}