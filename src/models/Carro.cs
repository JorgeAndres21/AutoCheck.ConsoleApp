namespace autoCheck
{
    public class Carro : Veiculo
    {
        public Carro()
        {
            ConstruirClasse("marca", "modelo", "ano", "quilometragem", "qntdportas");
        }
        public Carro(string marca, string modelo, int ano, int quilometragem, int qntdPortas)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.ano = ano;
            this.quilometragem = quilometragem;
            this.qntdPortas = qntdPortas;
            VistoriarItens();
        }
        public int qntdPortas { get; set; }
        public int GetQntdPortas()
        {
            return qntdPortas;
        }
        public override List<string> ObterCheckListObrigatorio()
        {
            List<string> checklist = base.ObterCheckListObrigatorio();
            checklist.Add("Triângulo de sinalização");
            checklist.Add("Estepe e macaco");
            return checklist;
        }
        public override void ConstruirClasse(params string[] props)
        {
            base.ConstruirClasse(props);

            foreach (string prop in props)
            {
                bool propIntBool;
                if (prop == "qntdPortas")
                {
                    propIntBool = int.TryParse(Console.ReadLine(), out int propInt);
                    qntdPortas = propInt;
                }
            }
        }
    }
}