using DesafioHotel.Models;

Suite s1 = new("A", 5, 150.00M);
Suite s2 = new("B", 2, 80.45M);
Suite s3 = new("C", 12, 450.52M);

Pessoa p1 = new("Carlos", "José");
Pessoa p2 = new("Jeanne", "D'Arc");
Pessoa p3 = new("Elazul", "Lapis Lazuli");

Reserva r1 = new(3);
Reserva r2 = new(7);
Reserva r3 = new(30);

r1.CadastrarSuite(s1);
r1.CadastrarHospedes(new List<Pessoa>([p1]));
Console.WriteLine("A quantidade de hóspedes na reserva 1 é: " + r1.ObterQuantidadeHospedes());
Console.WriteLine($"O valor total da reserva 1 é: {r1.CalcularValorDiaria():C2}. ({r1.DiasReservados} dias * {r1.Suite.ValorDiaria:C2})");
Console.WriteLine();

r3.CadastrarSuite(s3);
r3.CadastrarHospedes(new List<Pessoa>([p1, p2]));
Console.WriteLine("A quantidade de hóspedes na reserva 3 é: " + r3.ObterQuantidadeHospedes());
Console.WriteLine($"O valor total da reserva 3 é: {r3.CalcularValorDiaria():C2}. ({r3.DiasReservados} dias * {r3.Suite.ValorDiaria:C2})");
Console.WriteLine();

r2.CadastrarSuite(s2);
r2.CadastrarHospedes(new List<Pessoa>([p1, p2, p3]));
Console.WriteLine($"A quantidade de hóspedes na reserva 2 é: {r2.ObterQuantidadeHospedes()}.");
Console.WriteLine($"O valor total da reserva 2 é: {r2.CalcularValorDiaria():C2}. ({r2.DiasReservados} dias * {r2.Suite.ValorDiaria:C2})");
Console.WriteLine();