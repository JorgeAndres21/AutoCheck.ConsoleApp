namespace autoCheck
{
    public class Caminhao : Veiculo
    {
        public Caminhao(string marca, string modelo, int ano, int quilometragem,
         int qntdEixos, double capacidadeCargaToneladas)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.ano = ano;
            this.quilometragem = quilometragem;
            this.qntdEixos = qntdEixos;
            this.capacidadeCargaToneladas = capacidadeCargaToneladas;
            VistoriarItens();
        }
        public int qntdEixos { get; set; }
        public double capacidadeCargaToneladas { get; set; }
        public override List<string> ObterCheckListObrigatorio()
        {
            List<string> checkList = base.ObterCheckListObrigatorio();
            checkList.Add("Tacógrafo");
            checkList.Add("Trava e lona da caçamba");
            return checkList;
        }
    }
}