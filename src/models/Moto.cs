namespace autoCheck
{
    public class Moto : Veiculo
    {
        public Moto()
        {
            ConstruirClasse("marca", "modelo", "ano", "quilometragem", "cilindradas");
            VistoriarItens();
        }
        public Moto(string marca, string modelo, int ano, int quilometragem, int cilindradas)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.ano = ano;
            this.quilometragem = quilometragem;
            this.cilindradas = cilindradas;
            VistoriarItens();
        }
        public int cilindradas { get; set; }
        public override List<string> ObterCheckListObrigatorio() // Adiciona novos itens unicos na lista ObterCheckListObrigatorio
        {
            List<string> checkList = base.ObterCheckListObrigatorio();
            checkList.Add("Pezinho lateral");
            checkList.Add("Manetes freio/embreagem");
            return checkList;
        }
        public override void ConstruirClasse(params string[] props)
        {
            base.ConstruirClasse(props);

            foreach (string prop in props)
            {
                if (prop == "cilindradas")
                {
                    bool propIntBool = int.TryParse(Console.ReadLine(), out int propInt);
                    while (!propIntBool)
                    {
                        Console.Write($"{prop}: ");
                        propIntBool = int.TryParse(Console.ReadLine(), out propInt);
                    }
                    cilindradas = propInt;
                }
            }
        }
    }
}