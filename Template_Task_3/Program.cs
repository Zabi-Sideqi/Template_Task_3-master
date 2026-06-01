using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera 
        SeedProducts();

        bool running = true;

       do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while(running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        // Exempel på hur du lägger till en produkt i dictionaryn:
        // products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        //
        // TODO:
        // Lägg till minst 10 produkter i products-dictionaryn.
        // Välj egna koder, namn, priser och lagersaldon.
        products["KAF"] = new Product("KAF", "Kaffa", 15m, 50);
        products["TE"] = new Product("TE", "Te", 12m, 30);
        products["BUL"] = new Product("BUL", "Bulldeg",18m, 20);
        products["MCK"] = new Product("MCK", "Macka", 35m, 15);
        products["KAK"] = new Product("KAK", "Kaka", 25m, 10);
        products["SMR"] = new Product("SMR", "Smörgås", 30m, 25);
        products["YOG"] = new Product("YOG", "Yoghurt", 10m, 40);
        products["SOP"] = new Product("SOP", "Soppa", 20m, 35);
        products["JUC"] = new Product("JUC", "Juice", 18m, 45);
        products["GLS"] = new Product("GLS", "Glas", 5m, 100);

    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");

        // TODO:
        // Loopa igenom dictionaryn products.
        // Skriv ut varje produkt.
        // Räkna även ut totalt lagervärde.
        // Lagervärde för en produkt:
        // product.Price * product.Stock
        decimal totalStockValue = 0;
        foreach (var product in products) 
        {
            Console.WriteLine(product.Value);
            totalStockValue += product.Value.Price * product.Value.Stock;
        }
        Console.WriteLine();
        Console.WriteLine($"Totalt lagervärde: {totalStockValue} kr");


        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        Console.WriteLine("Svar: Dictionary passar bra eftersom man snabbt kan hitta en produkt via dess produktkod");
    }

    static void FindProduct()
    {
        Console.Write("Ange produktkod: ");
        string code = ReadLine.ToUpper();

        if(products.TryGetValue(code, out Product product))

        {
            Console.WriteLine(product);
        }
        else
        {
            Console.WriteLine("Produkten finns inte");
        }

        // TODO:
        // Hämta produktens code
        // Gör koden till stora bokstäver med .ToUpper()
        // Slå upp produkten med TryGetValue
        // Om produkten finns, skriv ut den.
        // Om produkten saknas, skriv ett felmeddelande.

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        Console.WriteLine("Svar: TryGetValue är bättre eftersom programmet inte krascher om nycklen saknas");
    }

    static void AddProduct()
    {
       string code = InputHelpers.ReadString("Ange producktkod: ").ToUpper();

        if (products.ContainsKey(code))
        {
            Console.WriteLine("Fel: En produckt med den koden finns redan");
            return;
        }
        string name = InputHelpers.ReadString("Producktnamn: ");
        decimal price = InputHelpers.ReadDecimal("Pris: ");
        int stock = InputHelpers.ReadInt("Lagersaldo: ");

        Product product = new Product(code, name, price, stock);
        products.Add(code, product);

        logMessages.Add($"Produkt tillagd : {product}");
        Console.WriteLine("Produkt skapades.");

        // TODO:
        // Läs in produktkod.
        // Gör produktkoden till stora bokstäver med .ToUpper().
        // Kontrollera om koden redan finns i products — skriv felmeddelande om den gör det.
        // Läs in namn.
        // Läs in pris (använd InputHelpers.ReadDecimal).
        // Läs in lagersaldo (använd InputHelpers.ReadInt).
        // Skapa ett Product-objekt.
        // Lägg till produkten i products-dictionaryn.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine("Svar: Nycklen är produktkoden och värdet är Product-objektet.");
    }

    static void ChangeStock()
    {
        string code = InputHelpers.ReadString("Ange producktkod: ").ToUpper();

        if (!products.TryGetValue(code, out Product product))
        {
            Console.WriteLine("Fel: Produkten finns inte. ");
            return;
        }
        int newStock = InputHelpers.ReadInt("Nytt lagersaldo:");

        if (newStock < 0)
        {
            Console.WriteLine("Lagarsaldo kan inte vara negativt. ");
            return;
        }
        product.Stock = newStock;
        logMessages.Add($"Lagarsaldo ändrat: {product.Code} - {product.Name}, nytt saldo: {product.Stock}");
        Console.WriteLine("Lagarsaldo uppdaterat.");

        // TODO:
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Läs in nytt lagersaldo från användaren.
        // Validera
        // Ändra produktens Stock. Validera även i product
        // 
        // Logga ändringen.

    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
        Dictionary<string, decimal> prices = new()
        {
            {"KAF", 15m},
            {"TE", 12m},
            {"BUL", 18m},
            {"MCK", 35m}
        };
        if (Prices.TryGetValue(code, out decimal price))
        {
            return price;
        }
        else
        {
            return -1;
        }
        // TODO:
        // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
        // Samma fyra produkter och priser som i GetPriceBad ska finnas.
        // Använd TryGetValue för att slå upp priset.
        // Returnera priset om koden finns, annars -1.
        //
        // Jämför sedan de två metoderna — vad händer om du behöver lägga till
        // en femte produkt? Vilken metod är enklare att utöka?

        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        //Console.WriteLine("Svar: Dictionary är bättre eftersom uppslagning blir enklare och koden blir lättare att underhålla.");

        
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        string name = InputHelpers.ReadString("Kundnamn:  ");

        Customer customer = new Customer(name);

        customerQueue.Enqueue(customer);
        Console.WriteLine($"{customer.Name} lades till i kön");
        Console.WriteLine($"Plats i kön: {customerQueue.Count}");

        logMessages.Add($"Kund tillagd i kö: {customer.Name}, plats i kön: {customerQueue.Count}");

        // TODO:
        // Läs in kundens namn (använd InputHelpers.ReadString).
        // Skapa ett Customer-objekt med namnet.
        // Lägg kunden i customerQueue med Enqueue.
        // Skriv ut att kunden lagts till och vilken plats i kön de har.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine("Svar: FIFO betyder First IN First out. ");
    }

    static void ServeNextCustomer()
    {
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kön är tom");
            return;
        }

        Customer customer = customerQueue.Dequeue();

        Console.WriteLine($"BetJände : {customer.Name}");

        logMessages.Add($"Kund betjänad: {customer.Name}, kölängd efter betjäning: {customerQueue.Count}");

        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Dequeue för att ta bort och hämta den första kunden.
        // Skriv ut vilken kund som blev betjänad.
        // Lägg till ett loggmeddelande i logMessages.

        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine("Svar: Queue passar bättre än Stack eftersom kunder ska betjänas i samma ordning som de kom");
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");

        // TODO:
        // Om customerQueue är tom, skriv att kön är tom.
        // Annars: loopa igenom customerQueue med en räknare.
        // Skriv ut platsnummer, namn och tidsstämpel för varje kund.
        //
        // Exempel:
        // 1. Kalle (2026-05-26 10:01)
        // 2. Greta (2026-05-26 10:02)
        // 3. Stina (2026-05-26 10:03)
        //
        // Tips: foreach fungerar på Queue utan att ta bort elementen.
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kön är tom");
            return;
        }
        int position = 1;
        foreach (Customer customer in customerQueue)
        {
            Console.WriteLine($"{position}. {customer.Name} ({customer.JoinedAt:yyyy-MM-dd HH:mm})");
            position++;
        }

    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Kontrollera att produkten finns i lager (Stock > 0).
        // Minska produktens Stock med 1.
        // Skapa ett Sale-objekt med produktinfo och kundens namn.
        // Lägg Sale-objektet på saleHistory med Push.
        // Lägg till ett loggmeddelande i logMessages.
        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kön är tom, ingen kund att sälja till.");
            return;
        };

        Customer customer = customerQueue.Peek();
        Console.Write($"Ange produktkod för {customer.Name}: ");

        string code = ReadLine.ToUpper();
        if(!products.TryGetValue(code, out Product product))
        {
            Console.WriteLine("Fel: Produkten finns inte.");
            return;
        };
        if (product.Stock <= 0)
        {
            Console.WriteLine(" produkten är slut i lager.");
            return;
        }
        product.Stock--;
        Sale sale = new Sale
            (
            product.Code,
            product.Name,
            product.Price,
            customer.Name
            );
        saleHistory.Push(sale);

        customerQueue.Dequeue();

        logMessages.Add($"{customer.Name} köpte {product.Name} för {product.Price} kr");
        Console.WriteLine("Försäljning genomförd. ");



        // Fråga:
        // Varför sparar vi försäljningar i en Stack?
        Console.WriteLine("Svar: Stack används eftersom senaste försäljningen lätt kan ångras.");
    }

    static void UndoLastSale()
    {
       if (saleHistory.Count == 0)
        {
            Console.WriteLine("Ingen försäljning att ångra");
            return;
        }
       Sale sale = saleHistory.Pop();
        if (products.TryGetValue(sale.ProductCode, out Product product))
        {
            product.Stock++;
        }

        logMessages.Add($"Ångrade försäljning: {sale.CustomerName} köpte {sale.ProductName} för {sale.Price} kr");
        Console.WriteLine($"Ångrade försäljning: {sale.CustomerName} köpte {sale.ProductName} för {sale.Price} kr");

        
        // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Pop för att hämta och ta bort senaste försäljningen.
        // Slå upp produkten i products med försäljningens ProductCode.
        // Öka produktens Stock med 1.
        // Logga vad som ångrades i logMessages.

        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine("Svar: LIFO betyder Last In First Out. Det innebär att det senaste som lades på stacken är det första som tas bort");
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");
        
        string text = InputHelpers.ReadString("Text: ");

        Stack<char> stack = new Stack<char>();

        foreach (char c in text)
        {
            stack.Push(c);
        }

        while (stack.Count > 0)
        {
            Console.Write(stack.Pop());
        }

        Console.WriteLine();



        // Läs in en text från användaren.
        // Skriv ut texten bakofram använd en lämplig collektion.
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");


        // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
        // Annars: loopa igenom logMessages och skriv ut varje meddelande.

        if (logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
            return;
        }

        foreach (string log in logMessages)
        {
            Console.WriteLine(log);
        }

        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        Console.WriteLine("Svar:List passar bra eftersom loggen växer dynamiskt");
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");


        // Lägg till minst 4 egna varor med en loop.
        // Skriv ut hela listan.
        string[] moreItems =
        {
            "Äpplen",
            "Bananer",
            "Kaffe",
            "Te"
        };

        foreach (string item in moreItems)
        {
            shoppingList.Add(item);
            PrintListInfo(shoppingList, $"Efter {item}");
        }

        Console.WriteLine();
        Console.WriteLine("Innehåll i listan:");

        foreach (string item in shoppingList)
        {
            Console.WriteLine(item);
        }


        // Fråga 1:
        // Vad betyder Count?
        Console.WriteLine("Svar 1: Count visar hur många element som finns i listan just nu.");

        // Fråga 2:
        // Vad betyder Capacity?
        Console.WriteLine("Svar 2: Capacity visar hur många element listan kan lagra innan den måste utöka sitt minne.");

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        Console.WriteLine("Svar 3: Capacity ökar med flera platser åt gången för att undvika att minne behöver allokeras varje gång ett nytt element läggs till.");

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        Console.WriteLine("Svar 4: Nej, Capacity minskar inte automatiskt när element tas bort från listan.");
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays =
        {
        "Måndag",
        "Tisdag",
        "Onsdag",
        "Torsdag",
        "Fredag"
    };

        Console.WriteLine("For-loop:");

        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }

        Console.WriteLine();

        Console.WriteLine("Foreach:");

        foreach (string day in weekdays)
        {
            Console.WriteLine(day);
        }

        // Fråga 1:
        // När passar en array bättre än en List?
        Console.WriteLine("Svar 1: En array passar bra när antalet element är bestämt från början och inte ska ändras.");

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        Console.WriteLine("Svar 2: Programmet kastar ett IndexOutOfRangeException eftersom index 5 inte finns i arrayen.");

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        Console.WriteLine("Svar 3: En array har en fast storlek och kan inte växa automatiskt som en List.");
    }
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?

        Console.WriteLine("Svar: Dictionary passar bra eftersom varje ord kan användas som en nyckel och antalet förekomster lagras som ett värde.");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        string[] words = text.Split(
            new char[] { ' ', '.', '!', '?', ':', ';' },
            StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            string lowerWord = word.ToLower();

            if (wordCounts.ContainsKey(lowerWord))
            {
                wordCounts[lowerWord]++;
            }
            else
            {
                wordCounts.Add(lowerWord, 1);
            }
        }

        return wordCounts;
    }

      
        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.

    // Fråga:
    // Vad är nyckeln och vad är värdet i wordCounts?
       Console.WriteLine("Svar: Nyckeln är ordet och värdet är antalet gånger ordet förekommer.");

        
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);
    {
        Stack<char> stack = new Stack<char>();

        foreach (char c in input)
        {
            // Öppnande parenteser
            if (c == '(' || c == '[' || c == '{')
            {
                stack.Push(c);
            }

            // Stängande parenteser
            else if (c == ')' || c == ']' || c == '}')
            {
                if (stack.Count == 0)
                {
                    return false;
                }

                char top = stack.Pop();

                if ((c == ')' && top != '(') ||
                    (c == ']' && top != '[') ||
                    (c == '}' && top != '{'))
                {
                    return false;
                }
            }
        }

        return stack.Count == 0;
    }

    static bool CheckParentheses(string text)
    {
        
            Stack<char> stack = new Stack<char>();

            Dictionary<char, char> brackets = new Dictionary<char, char>()
    {
        { ')', '(' },
        { ']', '[' },
        { '}', '{' }
    };

            foreach (char c in text)
            {
                // Öppnande parenteser
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }

                // Stängande parenteser
                else if (brackets.ContainsKey(c))
                {
                    if (stack.Count == 0)
                    {
                        return false;
                    }

                    char top = stack.Pop();

                    if (top != brackets[c])
                    {
                        r
                    }
                }


            // Alla öppnade parenteser måste vara st

            // Använd en Stack<char> och en Dictionary<char, char>.
            //
            // Tips Dictionary:
            // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
            // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
            //
            // Tips Stack:
            // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
            // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
            //
            // Fråga:
            // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
            Console.WriteLine("Svar: Dictionary används för snabb uppslagning av matchande parenteser och Stack används för att hålla reda på öppnade parenteser. Lösningen blir enklare än många if/else-satser.");

            return false;
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

            // Fråga 1:
            // Varför ändras inte number1 när number2 ändras?
            Console.WriteLine("Svar 1: int är en value type. Värdet kopieras.");

            // Fråga 2:
            // Varför ändras inte score1.Points när score2.Points ändras?
            Console.WriteLine("Svar 2: Struct är en value type. Värdet kopieras.");

            // Fråga 3:
            // Varför ändras product1.Stock när product2.Stock ändras?
            Console.WriteLine("Svar 3: Product är en class. Båda variablerna pekar på samma objekt.");

            // Fråga 4:
            // Är Product en value type eller reference type?
            Console.WriteLine("Svar 4: Product är en reference type.");

            // Fråga 5:
            // Vad ligger på heapen i Product-exemplet?
            Console.WriteLine("Svar 5: Product-objektet ligger på heapen.");

            // Fråga 6:
            // Vad innebär det att två variabler kan peka på samma objekt?
            Console.WriteLine("Svar 6: Två variabler använder samma objekt i minnet.");

            // Fråga 7:
            // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
            Console.WriteLine("Svar 7: Stacken i minnet lagrar data. Stack<T> är en datastruktur.");
        }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: Ett basfall är när rekursionen ska sluta.");

       // Fråga 2:
       //arför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: Utan basfall fortsätter metoden för alltid och programmet kraschar.");

       // Fråga 3:
       // Vad händer på stacken när en metod anropar sig själv?
       Console.WriteLine("Svar 3: Varje anrop läggs på stacken tills basfallet nås.");

       // Fråga 4:
       // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
       Console.WriteLine("Svar 4: Iteration är mer minnesvänlig eftersom den inte skapar många metodanrop på stacken.");
        }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
