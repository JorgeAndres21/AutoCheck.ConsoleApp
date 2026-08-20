namespace autoCheck
{
    public class Carro : Veiculo
    {
        public int qntdPortas { get; set; }

        public Carro(string marca, string modelo, int ano, int quilometragem, int qntdPortas)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.ano = ano;
            this.quilometragem = quilometragem;
            this.qntdPortas = qntdPortas;
            VistoriarItens();
        }

        public override List<string> ObterCheckListObrigatorio()
        {
            List<string> checklist = base.ObterCheckListObrigatorio();
            checklist.Add("Triângulo de sinalização");
            checklist.Add("Estepe e macaco");
            return checklist;
        }
    }
}