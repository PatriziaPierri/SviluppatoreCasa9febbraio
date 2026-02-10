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
             volte++; // in questo modo si otterranno 5 risultati premendo 1 e non verranno segnati i risultati ottenuti con altri numeri
        }

       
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
