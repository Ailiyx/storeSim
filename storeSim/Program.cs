namespace storeSim
{
    internal class Program
    {
        class Produkt // alla produkter är ett objekt från denna classen
        {
            public string Namn;
            public float KopPris;

            public float SaljPris;

            public int Antal;

            public Produkt(string namn, float kopPris, float saljPris, int antal) // constructor för produkter
            {
                Namn = namn;
                KopPris = kopPris;
                SaljPris = saljPris;
                Antal = antal;
            }
        }

        static void Main(string[] args)
        {
            bool korProgram = true; // bool för att while loopen ska gälla

            float kassa = 1000.0f; // startpengar

            //initialisering av produkter
            Produkt apple = new Produkt("Äpple", 2.5f, 5.0f, 20);

            Produkt mjolk = new Produkt("Mjölk", 10.0f, 15.0f, 10);

            Produkt brod = new Produkt("Bröd", 15.0f, 25.0f, 5);

            List<Produkt> lager = new List<Produkt>(); //Lista för att spara produkter

            //tilläga produkter i listan
            lager.Add(apple);
            lager.Add(mjolk);
            lager.Add(brod);

            while (korProgram == true) //huvudprogrammet
            {
                Console.Clear(); //alla console.Clear är för att consolen ska vara snyggare
                huvudMeny();
                
            }

            void visaLager() //visar produkter och deras: index, namn, antal, salupris
            {
                foreach (Produkt p in lager)
                {
                    Console.WriteLine($"index/siffra: {lager.IndexOf(p)},produkt:{p.Namn}, antal:{p.Antal}, kostnad:{p.SaljPris}");
                }
            }

            void huvudMeny() // Metod för huvudmenyn
            {
                Console.WriteLine("--- BUTIKSSIMULATOR ---");
                Console.WriteLine($"Kassa: {kassa}kr");
                Console.WriteLine("1. Visa produkter i lager");
                Console.WriteLine("2. Sälj produkt till kund");
                Console.WriteLine("3. Köp in produkt till lager");
                Console.WriteLine("4. Avsluta \n");
                Console.WriteLine("Välj ett alternativ: ");

                int userInput = int.Parse(Console.ReadLine());

                switch (userInput) //switch statement som validerar anändarinput
                {
                    case 1:
                    {
                            Console.Clear();
                            Console.WriteLine("--- PRODUKTER I LAGER ---");
                            visaLager();
                            Console.ReadKey(); //Console.ReadKey används så att det finns en buffert tills huvudmenyn kommer tillbaka
                        break;
                    }
                    case 2:
                    {
                            Console.Clear();

                            Console.WriteLine("Vilken produkt vill du sälja? Ange siffra: ");
                            visaLager();

                            int produktIndex = int.Parse(Console.ReadLine()); //parsar använder input

                            if(produktIndex >=0 && produktIndex < lager.Count) //redogör om inputet är giltigt och genomför försäljningen
                            {
                                Produkt valdProdukt = lager[produktIndex];

                                Console.WriteLine($"Hur många {valdProdukt.Namn} vill du sälja?");
                                int antalAttSalja = int.Parse(Console.ReadLine());

                                if (antalAttSalja > 0 && antalAttSalja <= valdProdukt.Antal)
                                {
                                    float intakt = valdProdukt.SaljPris * antalAttSalja;
                                    valdProdukt.Antal -= antalAttSalja;
                                    kassa += intakt;
                                    Console.WriteLine($"Sålde {antalAttSalja}st {valdProdukt.Namn} för {intakt} kr.");
                                }
                                else
                                {
                                    Console.WriteLine("Det finns inte tillräckligt många i lager (eller ogiltigt antal).");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Felaktigt produktnummer.");
                            }

                            Console.ReadKey();

                            break;
                    }
                    case 3:
                    {
                            Console.Clear();

                            Console.WriteLine("Vilken produkt vill du köpa in? Ange siffra:");
                            visaLager();

                            Console.WriteLine("Inköps pris per produkt:");
                            foreach (Produkt p in lager)
                            {
                                Console.WriteLine($"{p.Namn}: {p.KopPris}");
                            }
                           
                            int produktIndex = int.Parse(Console.ReadLine());

                            if (produktIndex >= 0 && produktIndex < lager.Count) // som försäljningen men med inköp
                            {
                                Produkt valdProdukt = lager[produktIndex];

                                Console.WriteLine($"Hur många/mycket {valdProdukt.Namn} vill du köpa in?");
                                int antalAttKopa = int.Parse(Console.ReadLine());

                                if(antalAttKopa > 0)
                                {
                                    float kostnad = valdProdukt.KopPris * antalAttKopa;

                                    if(kostnad <= kassa)
                                    {
                                        kassa -= kostnad;
                                        valdProdukt.Antal += antalAttKopa;

                                        Console.WriteLine($"Köpte in {antalAttKopa}st {valdProdukt.Namn} för {kostnad}kr.");
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Du har inte råd! Det kostar {kostnad}kr men du har bara {kassa}kr.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Antalet måste vara mer än 1");
                                }
                            }
                            else
                            {
                                Console.WriteLine("felaktigt produktnummer.");
                            }

                            Console.ReadKey();
                                break;
                    }
                    case 4:
                    {
                        korProgram = false; // avslutar programmet
                        break;
                    }
                    default:
                    {
                        Console.WriteLine("Ogiltigt val, försök igen"); //sker vid ogiltigt användar input
                        break;
                    }

                }
             
            }
        }
    }
}
