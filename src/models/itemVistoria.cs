namespace autoCheck
{
    public class ItemVistoria
    {
        public ItemVistoria(string nome, string status)
        {
            Nome = nome;
            Status = status;
        }
        public string Nome { get; set; }
        public string Status { get; set; }

        public static bool ValidarStatus(string status)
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