// DIZIONARIO
// Creare un'applicazione console che dichiara un dizionario con chiave intera e valore stringa e stampa in console il valore associato alla chiave 2.

Dictionary<int, string> dizionario = new Dictionary<int, string>{{1, "cane"}, {2, "gatto"}, {3, "pollo"}};

Console.WriteLine(dizionario[2]); // stampa il valore associato alla chiave 2, che è "gatto"
