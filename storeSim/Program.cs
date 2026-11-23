namespace storeSim
{
    internal class Program
    {
        class Produkt
        {
            public string Namn;
            public float KopPris;

            public float SaljPris;

            public int Antal;

            public Produkt(string namn, float kopPris, float saljPris, int antal)
            {
                Namn = namn;
                KopPris = kopPris;
                SaljPris = saljPris;
                Antal = antal;
            }
        }

        static void Main(string[] args)
        {
            bool korProgram = true;

            float kassa = 1000.0f;

            Produkt apple = new Produkt("Äpple", 2.5f, 5.0f, 20);

            Produkt mjolk = new Produkt("Mjölk", 10.0f, 15.0f, 10);

            Produkt brod = new Produkt("Bröd", 15.0f, 25.0f, 5);

            List<Produkt> lager = new List<Produkt>();

            lager.Add(apple);
            lager.Add(mjolk);
            lager.Add(brod);

            while (korProgram == true)
            {
                Console.Clear();
                huvudMeny();
                
            }

            void visaLager()
            {
                foreach (Produkt p in lager)
                {
                    Console.WriteLine($"index/siffra: {lager.IndexOf(p)},produkt:{p.Namn}, antal:{p.Antal}, kostnad:{p.SaljPris}");
                }
            }

            void huvudMeny()
            {
                Console.WriteLine("--- BUTIKSSIMULATOR ---");
                Console.WriteLine($"Kassa: {kassa}kr");
                Console.WriteLine("1. Visa produkter i lager");
                Console.WriteLine("2. Sälj produkt till kund");
                Console.WriteLine("3. Köp in produkt till lager");
                Console.WriteLine("4. Avsluta \n");
                Console.WriteLine("Välj ett alternativ: ");

                int userInput = int.Parse(Console.ReadLine());

                switch (userInput)
                {
                    case 1:
                    {
                            Console.Clear();
                            Console.WriteLine("--- PRODUKTER I LAGER ---");
                            visaLager();
                            Console.ReadKey();
                        break;
                    }
                    case 2:
                    {
                            Console.Clear();

                            Console.WriteLine("Vilken produkt vill du sälja? Ange siffra: ");
                            visaLager();

                            int produktIndex = int.Parse(Console.ReadLine());

                            if(produktIndex >=0 && produktIndex < lager.Count)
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
                            int produktIndex = int.Parse(Console.ReadLine());

                            if (produktIndex >= 0 && produktIndex < lager.Count)
                            {
                                Produkt valdProdukt = lager[produktIndex];

                                Console.WriteLine($"Hur många {valdProdukt.Namn} vill du köpa in?");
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
                        korProgram = false;
                        break;
                    }
                    default:
                    {
                        Console.WriteLine("Ogiltigt val, försök igen");
                        break;
                    }

                }
             
            }
        }
    }
}
