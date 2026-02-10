// METODI di STRINGA
/* I dati stringa si possono manipolare.

LENGHT
Lengh prende la lunghezza della stringa: 
può essere utile per vedere la lunghezza di un codice fiscale o un iban

string nome = "Nome1";
int lunghezza = nome.Length;
Console.WriteLine(lunghezza); //output 5 */


/* isNullOrWhiteSpace 
verifica se una stringa è nulla o vuota 

Console.WriteLine(string.isNullOrWhiteSpace(nome)); */


//IsNullOrEmpty
//Console.WriteLine(string.IsNullOrEmpty(nome));



//ToLower e ToUpper
//Console.WriteLine(nome.ToLower());


// TRIM
// rimuove gli spazi bianchi
//Console.WriteLine(nome.Trim()); //output Nome1


//SPLIT
// divide con un separatore

/* string nomi = "Nome1, Nome2, Nome3, Nome4, Nome5";
string[] nomiArray = nomi.Split(", ");
foreach (string n in nomiArray)
{
    Console.WriteLine(n);
}   */


//JOIN
/* string nomiArray = "Nome1, Nome2, Nome3, Nome4, Nome5";
string nomiUniti = string.Join(",", nomiArray);
Console.WriteLine(nomiUniti); */


// REPLACE
/* utile per motori di ricerca
da sottostringa a sottostringa  */

//string sostituzione = nome.Replace("Nome","Cognome"); 
//Console.WriteLine(sostituzione);
//oppure: Console.WriteLine(nome.Replace("Nome1","Nome2"));


//SUBSTRING

// string sottostringa = nome.Substring(o, 4);
// Console.WriteLine(sottostringa); 


//CONTAINS
// verifica se una stringa contiene una sottostringa

//string nomeDaCercare = "nom";
// Console.WriteLine(nome.Contains(nomeDaCercare)); // output: true


// STARTSWITH
// string inizioDaCercare = "nom";
// Console.WriteLine(nome.StartWith(inizioDaCercare));


//ENDSWITH
// string fineDaCercare = "ome1";
// Console.WriteLine(nome.EndSwith(fineDaCercare));


// ESERCITAZIONE
/* usa un array string con 5 nomi ed una variabile stringa per il contenuto da cercare
 chiede all'utente di inserire una parte del nome da cercare
 verifica se il nome inserito è presente nell'array e stampa messaggio di errore se non è presente
 se il nome è presente, stampa un messaggio di conferma e il nome completo */



using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Text;

string[] nomi = { "Clara", "Pina", "Cristina", "Patrizia", "Gaia"};
Console.WriteLine("Scrivi una parte del nome: ");
string nomeDaCercare = Console.ReadLine();

bool trovato = false;
foreach (var nome in nomi)
{
    if (nome.Contains(nomeDaCercare))
    {
        Console.WriteLine($"Trovato nel nome {nome}");
        trovato = true;
    }
    
}

if (trovato == false)
{
    Console.WriteLine("Nome non trovato");
}


 