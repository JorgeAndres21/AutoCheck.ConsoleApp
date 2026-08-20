using autoCheck;

Carro corsa = new Carro("Chevrolet", "Corsa", 2005, 13000, 4);
var checklist = corsa.VistoriaRealizada;
foreach (ItemVistoria item in checklist)
{
    Console.WriteLine($"{item.nome}: {item.status}");
}