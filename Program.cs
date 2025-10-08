// See https://aka.ms/new-console-template for more information


class brusAutomat
{
    static void Main()
    {   /* denne koden printer ut liste på varene og priser */
        string[] produkter = {
            "Fanta", "Cola", "Cola Zero", "Solo", "Urge",
            "Kjeks", "Lunsj", "Valnøtter", "Hasselnøtter", "Melk"
        };
        int[] priser = {

            25, 25, 25, 25, 25,  // Drikke

            20, 30 , 40, 30, 25, // Snacks
        };

        Console.WriteLine("Velkommen til brusautomaten!");
        Console.WriteLine("Hva ønsker du å kjøpe?");
        Console.WriteLine("Her er menyen:");
        /* denne koden handler om produkter og produkt valg */
        for (int i = 0; i < produkter.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {produkter[i]} - {priser[i]} kr");
        }

        Console.Write("\nSkriv inn nummeret på varen du vil ha: ");
        string input = Console.ReadLine()!;
        Console.WriteLine(input);
        bool success = int.TryParse(input, out int produktvalg);
        Console.WriteLine(success);
        Console.WriteLine(produktvalg);

        /* denne koden gjør sånn at man setter inn penger 
         den starter på 0 og teller hvor mye penger man setter inn  */
        if (success)
        {
            var produkt = produkter[produktvalg - 1];
            Console.WriteLine(produkt);

            int pris = priser[produktvalg - 1];
            int innbetaling = 0;

            /* denne koden gjør sånn at jeg kan betale kr til maskinen 
            og vis jeg ikke har betalt nok den komemer til å spørre meg og mer kr og hva som mangler */
            while (innbetaling < pris)
            {
                Console.Write($"\nSett inn penger (du har betalt {innbetaling} kr): ");
                string betalingInput = Console.ReadLine()!;
                bool betalingOk = int.TryParse(betalingInput, out int beløp);

                if (betalingOk && beløp > 0)
                {
                    innbetaling += beløp;
                    if (innbetaling < pris)
                    {

                        Console.WriteLine($"Du mangler {pris - innbetaling} kr.");

                    }

                }
                else
                {
                    Console.WriteLine("Ugyldig beløp, prøv igjen.");
                }


            }
            /* denne funksjonen handler om innbetaling den regner hvor mye du har betalt vis du 
            har betalt for 50 og ikke 25 kr så får du tilbake veklsepenger. */
            int vekslepenger = innbetaling - pris;
            Console.WriteLine($"\nTakk for kjøpet! Du får {produkt}.");
            if (vekslepenger > 0)
            {
                Console.WriteLine($"Vennligst ta med deg vekslepengene dine: {vekslepenger} kr.");
            }
        }









    }
}