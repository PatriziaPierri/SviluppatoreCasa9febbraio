// ARRAYS 
// Creare un'applicazione console che dichiara un array di 5 numeri interi, li inizializza con valori a scelta e stampa in console il primo numero dell'array.

/*int[] numeri = { 10, 20, 30, 40, 50 };  
Console.WriteLine(numeri[0]); // Stampa il primo numero dell'array (10)
Console.WriteLine(numeri[4]); // Stampa il quinto numero dell'array (50)
Console.WriteLine(numeri[5]); // Qui otteniamo un'eccezione di tipo IndexOutOfRangeException*/


// ESERCITAZIONE DADO 4
/* Chiede all'utente di lanciare dado 5 volte ( premendo 1)
dopo ogni lancio chiede a utente se vuole tenere il risultato del lancio ( premendo 1 per tenere, 0 per scartare)
aggiunge ad una lista i risultati dei lanci tenuti
stampa la lista dei risultati tenuti e la somma dei valori dei dati*/

using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.Linq.Expressions;
using System.Net;
using System.Net.Mail;
using System.Net.Quic;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;

int volte = 0;
Random random=new Random();
List<int> listaNumeri = new List<int>();
while (true)
{
    Console.WriteLine("Lancia il dado: premi 1");
    int valore = int.Parse(Console.ReadLine());
    if (valore == 1)
    {
        int numeroRandom = random.Next(1,7);
        Console.WriteLine("Vuoi tenere il numero?");
        int risposta = int.Parse(Console.ReadLine());
        Console.WriteLine($"Il valore uscito è: {numeroRandom}");
        if(risposta == 1)
        {
            listaNumeri.Add(numeroRandom);
        }

        volte++;
        if (volte == 5)
        {
             break;
        }

    }
    else
    {
        Console.WriteLine("input non valido");
    }


}

foreach (var valore in listaNumeri)
{
    Console.WriteLine($"Stampo il numero {valore}");
}
