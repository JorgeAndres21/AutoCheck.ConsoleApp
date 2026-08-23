namespace autoCheck
{
    public class Caminhao : Veiculo
    {
        public Caminhao()
        {
            ConstruirClasse("marca", "modelo", "ano", "quilometragem", "qntdEixos", "capacidadeCargaToneladas");
            VistoriarItens();
        }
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
            List<string> checkList = base.ObterCheckListObrigatorio(); // Adiciona novos itens unicos na lista ObterCheckListObrigatorio
            checkList.Add("Tacógrafo");
            checkList.Add("Trava e lona da caçamba");
            return checkList;
        }
        public override void ConstruirClasse(params string[] props)
        {
            base.ConstruirClasse(props);

            foreach (string prop in props)
            {
                if (prop == "qntdEixos" || prop == "capacidadeCargaToneladas")
                {
                    Console.Write($"{prop}: ");
                }
                if (prop == "qntdEixos")
                {
                    bool propBool = int.TryParse(Console.ReadLine(), out int propInt);
                    while (!propBool)
                    {
                        Console.Write($"{prop}: ");
                        propBool = int.TryParse(Console.ReadLine(), out propInt);
                    }
                    qntdEixos = propInt;
                }
                else if (prop == "capacidadeCargaToneladas")
                {
                    bool propBool = double.TryParse(Console.ReadLine(), out double propDouble);
                    while (!propBool)
                    {
                        Console.Write($"{prop}: ");
                        propBool = double.TryParse(Console.ReadLine(), out propDouble);
                    }
                    capacidadeCargaToneladas = propDouble;
                }
            }
        }
    }
}