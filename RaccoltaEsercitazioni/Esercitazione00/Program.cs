// ESERCITAZIONE DI BENVENUTO

// Creare un'applicazione console che chiede all'utente il suo nome e il suo cognome, quindi stampa un messaggio di benvenuto che include queste informazioni.

using System.Runtime.InteropServices;

Console.Write("Inserisci qui il tuo nome: "); 
string nome = Console.ReadLine();

Console.Write("Inserisci qui il tuo cognome: ");
string cognome = Console.ReadLine();

Console.WriteLine($"Buon giorno {nome} {cognome}, benvenuta/o!"); // questa è una interpolazione di stringhe

// SECONDA PARTE DELL'ESERCITAZIONE CON AGGIUNTA USO DI PARSE E IF

Console.Write(" Ma dimmi... Quanti anni hai? ");

string input = Console.ReadLine();       
int eta = int.Parse(input);


if (eta>=18)
{
    Console.WriteLine("Ah, sei maggiorenne! Benvenuta!");
}
else
{
    Console.WriteLine("Ah, sei minorenne! Allora vattene!");
}
