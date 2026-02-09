// LISTA nomi
// Creare un'applicazione console che dichiara una lista di stringhe, aggiunge 3 nomi a scelta e stampa in console il secondo nome della lista.

List<string> nomi = new List<string> { "Paola", "Giovanni", "Matilde"};

Console.WriteLine(nomi[1]); // stampa il secondo nome della lista, che è "Giovanni"

nomi.Add("Luca"); // aggiunge un quarto nome alla lista

Console.WriteLine(nomi[3]); // stampa il quarto nome della lista, che è "Luca"