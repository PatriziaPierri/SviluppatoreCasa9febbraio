// DIZIONARIO Stringhe e Interi
// Creare un'applicazione console che dichiara un dizionario con chiave stringa e valore intero, aggiunge 3 coppie chiave-valore a scelta e stampa in console il valore associato alla chiave "Due".

Dictionary<string, int> dizionario = new Dictionary<string, int>();

dizionario.Add("casa", 1);
dizionario.Add("tetto", 2);
dizionario.Add("porta", 3);   

Console.WriteLine(dizionario["tetto"]); // stampa il valore associato alla chiave "tetto" che è 2   

