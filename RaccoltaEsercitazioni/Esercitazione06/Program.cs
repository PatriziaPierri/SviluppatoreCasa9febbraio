// LISTA CON INPUT UTENTE

// L'applicazione chiede all'utente di inserire tre nomi, li aggiunge alla lista e stampa in console il secondo nome della lista.

List<string> nomi = new List<string>();

Console.WriteLine("Inserisci il primo nome: ");
string primoNome = Console.ReadLine();
nomi.Add(primoNome);

Console.WriteLine("Inserisci il secondo nome: ");
string secondoNome = Console.ReadLine();            
nomi.Add(secondoNome);

Console.WriteLine("Inserisci il terzo nome: ");
string terzoNome = Console.ReadLine();      
nomi.Add(terzoNome);

Console.Write($" Il secondo nome è: {nomi[1]}");