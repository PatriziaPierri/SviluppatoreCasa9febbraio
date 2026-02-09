/* PARSE e CONVERSIONI
Conversioni tipiche:    -Parse ( stringa in dato), 
                        -Casting ( dato in dato),
                        -TryParse (stringa in dato, con gestione errori)

Per verificare il tipo di dato: Console.WriteLine($"Il tipo di dato è: {numero.GetType()}");   ???????????????????

ESEMPIO COVERSIONE DA STRINGA A NUMERO INTERO CON PARSE
Console.Write("Inserisci un numero intero: ");
string input = Console.ReadLine();
int numero = int.Parse(input);
Console.WriteLine($"Il numero inserito è: {numero}");

ESEMPIO CONVERSIONE DA STRINGA A NUMERO DECIMALE CON PARSE
Console.Write("Inserisci un numero decimale: ");
string input = Console.ReadLine();
double numeroDecimale = double.Parse(input);
Console.WriteLine($"Il numero inserito è: {numeroDecimale}");

ESEMPIO CONVERSIONE DA STRINGA A BOOLEANO CON PARSE
Console.WriteLine("Inserisci true o false:");
string input = Console.ReadLine();
bool valoreBooleano = bool.Parse(input); 
Console.WriteLine($"Il valore booleano inserito è: {valoreBooleano}");

ESEMPIO CASTING da double a int
double numeroDecimale = 9.99;
int numeroIntero = (int)numeroDecimale; // Casting da double a int
Console.WriteLine($"Il numero intero è: {numeroIntero}"); 

ESEMPIO CASTING da int a double
int numeroIntero = 10;
double numeroDecimale = (double)numeroIntero; // Casting da int a double
Console.WriteLine($"Il numero decimale è: {numeroDecimale}"); */

// ESERCITAZIONE PARSE E CASTING
// L'utente deve inserire tre nomi, che vengono aggiunti a una lista di stringhe. Successivamente, l'utente può scegliere quale nome premere in base alla posizione (1, 2 o 3).

List<string> nomi = new List<string>();

Console.WriteLine("Inserisci il primo nome: ");
nomi.Add(Console.ReadLine());                              /*  oppure: string primoNome = Console.ReadLine();
                                                                nomi.Add(primoNome); ????????????? */
Console.WriteLine("Inserisci il secondo nome: ");
nomi.Add(Console.ReadLine());
Console.WriteLine("Inserisci il terzo nome: ");
nomi.Add(Console.ReadLine());

Console.WriteLine("Quale nome vuoi stampare? (1, 2 o 3)");
int indice = int.Parse(Console.ReadLine());

Console.WriteLine($"Il nome scelto è: {nomi[indice - 1]}");