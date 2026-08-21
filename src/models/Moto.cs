namespace autoCheck
{
    public class Moto : Veiculo
    {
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
        public override List<string> ObterCheckListObrigatorio()
        {
            List<string> checkList = base.ObterCheckListObrigatorio();
            checkList.Add("Pezinho lateral");
            checkList.Add("Manetes freio/embreagem");
            return checkList;
        }
    }
}