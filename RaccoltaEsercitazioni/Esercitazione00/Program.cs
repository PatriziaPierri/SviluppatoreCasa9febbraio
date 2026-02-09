
// Creare un'applicazione console che chiede all'utente il suo nome e il suo cognome, quindi stampa un messaggio di benvenuto che include queste informazioni.

Console.Write("Inserisci qui il tuo nome: ");
string nome = Console.ReadLine();

Console.Write("Inserisci qui il tuo cognome: ");
string cognome = Console.ReadLine();

Console.WriteLine($"Buon giorno {nome} {cognome}, benvenuta/o!");