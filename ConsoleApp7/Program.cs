using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp6
{
    public class Transaction
    {
        private string operationType1;
        private decimal amount1;
        private DateTime date1;

        public string OperationType
        {
            get
            {
                return operationType1;
            }
            set
            {
                if (string.IsNullOrEmpty(value?.Trim()))
                {
                    throw new Exception("Operation type error.!");
                }
                operationType1 = value;
            }
        }

        public decimal Amount
        {
            get
            {
                return amount1;
            }
            set
            {
                if (value <= 0)
                {
                    throw new Exception("Amount error.!");
                }
                amount1 = value;
            }
        }

        public DateTime Date
        {
            get
            {
                return date1;
            }
            set
            {
                if (value > DateTime.Now)
                {
                    throw new Exception("Date error.!");
                }
                date1 = value;
            }
        }

        public Transaction(string operationType, decimal amount)
        {
            OperationType = operationType;
            Amount = amount;
            Date = DateTime.Now;
        }
    }

    public class BankCard
    {
        private string bankName1;
        private string username1;
        private string pan1;
        private string pin1;
        private string cvc1;
        private string expireDate1;
        private decimal balance1;

        public string BankName
        {
            get
            {
                return bankName1;
            }
            set
            {
                if (string.IsNullOrEmpty(value?.Trim()))
                {
                    throw new Exception("Bank name error.!");
                }
                bankName1 = value;
            }
        }

        public string Username
        {
            get
            {
                return username1;
            }
            set
            {
                if (string.IsNullOrEmpty(value?.Trim()))
                {
                    throw new Exception("Username error.!");
                }
                username1 = value;
            }
        }

        public string PAN
        {
            get
            {
                return pan1;
            }
            set
            {
                if (string.IsNullOrEmpty(value) || value.Length != 16)
                {
                    throw new Exception("PAN error.!");
                }
                pan1 = value;
            }
        }

        public string PIN
        {
            get
            {
                return pin1;
            }
            set
            {
                if (string.IsNullOrEmpty(value) || value.Length != 4)
                {
                    throw new Exception("PIN error.!");
                }
                pin1 = value;
            }
        }

        public string CVC
        {
            get
            {
                return cvc1;
            }
            set
            {
                if (string.IsNullOrEmpty(value) || value.Length != 3)
                {
                    throw new Exception("CVC error.!");
                }
                cvc1 = value;
            }
        }

        public string ExpireDate
        {
            get
            {
                return expireDate1;
            }
            set
            {
                if (string.IsNullOrEmpty(value?.Trim()))
                {
                    throw new Exception("Expire date error.!");
                }
                expireDate1 = value;
            }
        }

        public decimal Balance
        {
            get
            {
                return balance1;
            }
            set
            {
                if (value < 0)
                {
                    throw new Exception("Balance error.!");
                }
                balance1 = value;
            }
        }

        public BankCard(string bankName, string username, string pan, string pin)
        {
            BankName = bankName;
            Username = username;
            PAN = pan;
            PIN = pin;
            Random rand = new Random();
            CVC = rand.Next(100, 1000).ToString();
            Balance = (decimal)(rand.NextDouble() * 1000 + 50);
            ExpireDate = "06/2030";
        }
    }

    public class Client
    {
        private int id1;
        private string name1;
        private string surname1;
        private int age1;
        private decimal salary1;
        private BankCard card1;
        private List<Transaction> history1;

        public int Id
        {
            get
            {
                return id1;
            }
            private set
            {
                if (value <= 0)
                {
                    throw new Exception("Id error.!");
                }
                id1 = value;
            }
        }

        public int Age
        {
            get
            {
                return age1;
            }
            set
            {
                if (value < 18 || value > 150)
                {
                    throw new Exception("Age error.!");
                }
                age1 = value;
            }
        }

        public decimal Salary
        {
            get
            {
                return salary1;
            }
            set
            {
                if (value < 0)
                {
                    throw new Exception("Salary error.!");
                }
                salary1 = value;
            }
        }

        public BankCard Card
        {
            get
            {
                return card1;
            }
            set
            {
                if (value == null)
                {
                    throw new Exception("Card null error.!");
                }
                card1 = value;
            }
        }

        public List<Transaction> History
        {
            get
            {
                return history1;
            }
            set
            {
                if (value == null)
                {
                    throw new Exception("History null error.!");
                }
                history1 = value;
            }
        }

        public Client(int id, string name, string surname, int age, decimal salary, BankCard card)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Age = age;
            Salary = salary;
            Card = card;
            History = new List<Transaction>();
        }

        public string Name
        {
            get
            {
                return name1;
            }
            set
            {
                if (string.IsNullOrEmpty(value?.Trim()) || value.Contains(" "))
                {
                    throw new Exception("Name error.!");
                }
                name1 = value;
            }
        }

        public string Surname
        {
            get
            {
                return surname1;
            }
            set
            {
                if (string.IsNullOrEmpty(value?.Trim()) || value.Contains(" "))
                {
                    throw new Exception("Surname error.!");
                }
                surname1 = value;
            }
        }
    }

    public class Bank
    {
        private List<Client> clients1;

        public List<Client> Clients
        {
            get
            {
                return clients1;
            }
            set
            {
                if (value == null)
                {
                    throw new Exception("Clients list error.!");
                }
                clients1 = value;
            }
        }

        public Bank()
        {
            Clients = new List<Client>();
        }

        public Client CheckPin(string pin)
        {
            foreach (var client in Clients)
            {
                if (client.Card.PIN == pin)
                {
                    return client;
                }
            }
            return null;
        }

        public Client CheckPan(string pan)
        {
            foreach (var client in Clients)
            {
                if (client.Card.PAN == pan)
                {
                    return client;
                }
            }
            return null;
        }
    }

    class Program
    {
        static void ShowCashMenu(Client client)
        {
            Console.Clear();
            Console.WriteLine("=== NAĞD PUL ===");
            Console.WriteLine("1. 10 AZN");
            Console.WriteLine("2. 20 AZN");
            Console.WriteLine("3. 50 AZN");
            Console.WriteLine("4. 100 AZN");
            Console.WriteLine("5. Digər (İstədiyiniz məbləğ)");
            Console.Write("\nMəbləğ seçin: ");

            string cashChoice = Console.ReadLine();
            decimal amountToWithdraw = 0;

            switch (cashChoice)
            {
                case "1": amountToWithdraw = 10; break;
                case "2": amountToWithdraw = 20; break;
                case "3": amountToWithdraw = 50; break;
                case "4": amountToWithdraw = 100; break;
                case "5":
                    Console.Write("Məbləği daxil edin: ");
                    if (!decimal.TryParse(Console.ReadLine(), out amountToWithdraw) || amountToWithdraw <= 0)
                    {
                        Console.WriteLine("Yanlış məbləğ daxil edilib!");
                        System.Threading.Thread.Sleep(2000);
                        return;
                    }
                    break;
                default:
                    Console.WriteLine("Yanlış seçim!");
                    System.Threading.Thread.Sleep(1500);
                    return;
            }

            if (amountToWithdraw > client.Card.Balance)
            {
                throw new Exception("Balansda yeterli qeder mebleg yoxdur.");
            }

            client.Card.Balance -= amountToWithdraw;
            client.History.Add(new Transaction("Nağd pul çıxarılması", amountToWithdraw));
            Console.WriteLine($"\nUğurlu əməliyyat! {amountToWithdraw} AZN çıxarıldı. Yeni balans: {client.Card.Balance} AZN");

            Console.WriteLine("\nDavam etmək üçün hər hansı bir düyməyə basın...");
            Console.ReadKey();
        }

        static void ShowHistoryMenu(Client client)
        {
            Console.Clear();
            Console.WriteLine("=== ƏMƏLİYYAT TARİXÇƏSİ ===");
            Console.WriteLine("1. Son 1 gün");
            Console.WriteLine("2. Son 5 gün");
            Console.WriteLine("3. Son 10 gün");
            Console.Write("\nSeçiminiz: ");

            string dayChoice = Console.ReadLine();
            int days = 0;

            if (dayChoice == "1") days = 1;
            else if (dayChoice == "2") days = 5;
            else if (dayChoice == "3") days = 10;
            else
            {
                Console.WriteLine("Yanlış seçim!");
                System.Threading.Thread.Sleep(1500);
                return;
            }

            Console.Clear();
            Console.WriteLine($"=== Son {days} günün əməliyyatları ===");
            bool hasTransactions = false;

            foreach (var tx in client.History)
            {
                if ((DateTime.Now - tx.Date).TotalDays <= days)
                {
                    Console.WriteLine($"Tarix: {tx.Date} | Növ: {tx.OperationType} | Məbləğ: {tx.Amount} AZN");
                    hasTransactions = true;
                }
            }

            if (!hasTransactions)
            {
                Console.WriteLine("Bu zaman aralığında heç bir əməliyyat tapılmadı.");
            }

            Console.WriteLine("\nDavam etmək üçün hər hansı bir düyməyə basın...");
            Console.ReadKey();
        }

        static void TransferMoneyMenu(Client client, Bank bank)
        {
            Console.Clear();
            Console.WriteLine("=== KARTDAN KARTA KÖÇÜRMƏ ===");
            Console.Write("Köçürmə etmək istədiyiniz kartın 16 rəqəmli kodunu (PAN) daxil edin: ");
            string targetPan = Console.ReadLine();

            Client targetClient = bank.CheckPan(targetPan);

            if (targetClient == null)
            {
                Console.WriteLine("\nBu PAN koda sahib kart tapılmadı!");
                System.Threading.Thread.Sleep(2000);
                return;
            }
            if (targetClient.Card.PAN == client.Card.PAN)
            {
                Console.WriteLine("\nÖz kartınıza köçürmə edə bilməzsiniz!");
                System.Threading.Thread.Sleep(2000);
                return;
            }

            Console.WriteLine($"Alıcı: {targetClient.Name} {targetClient.Surname}");
            Console.Write("Köçürmək istədiyiniz məbləğ: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal transferAmount) && transferAmount > 0)
            {
                if (transferAmount > client.Card.Balance)
                {
                    throw new Exception("Balansda yeterli qeder mebleg yoxdur.");
                }

                client.Card.Balance -= transferAmount;
                targetClient.Card.Balance += transferAmount;

                client.History.Add(new Transaction($"Kartdan karta köçürmə ({targetClient.Card.PAN}-ə)", transferAmount));
                targetClient.History.Add(new Transaction($"Kartdan karta mədaxil ({client.Card.PAN}-dən)", transferAmount));

                Console.WriteLine($"\nUğurlu əməliyyat! {transferAmount} AZN {targetClient.Name} {targetClient.Surname} adlı şəxsə göndərildi.");
            }
            else
            {
                Console.WriteLine("\nYanlış məbləğ daxil edilib!");
            }

            Console.WriteLine("\nDavam etmək üçün hər hansı bir düyməyə basın...");
            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            try
            {
                Bank bank = new Bank();
                bank.Clients.Add(new Client(1, "Ali", "Aliyev", 25, 1500, new BankCard("Kapital Bank", "ali_aliyev", "1111222233334444", "1234")));
                bank.Clients.Add(new Client(2, "Veli", "Veliyev", 30, 2000, new BankCard("ABB", "veli_veliyev", "5555666677778888", "5678")));
                bank.Clients.Add(new Client(3, "Aysel", "Mammadova", 22, 1200, new BankCard("Pasha Bank", "aysel_m", "9999888877776666", "4321")));

                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== ATM-ə Xoş Gəlmisiniz ===");
                    Console.Write("Zəhmət olmasa PIN kodunuzu daxil edin: ");
                    string enteredPin = Console.ReadLine();

                    Client currentClient = bank.CheckPin(enteredPin);

                    if (currentClient == null)
                    {
                        Console.WriteLine("\nBu PIN koda aid kart tapılmadı! Yenidən cəhd edin...");
                        System.Threading.Thread.Sleep(2000);
                        continue;
                    }

                    bool sessionActive = true;
                    while (sessionActive)
                    {
                        Console.Clear();
                        Console.WriteLine($"{currentClient.Name} {currentClient.Surname} xoş gəlmisiniz, zəhmət olmasa aşağıdakılardan birini seçərdiniz:\n");
                        Console.WriteLine("1. Balans");
                        Console.WriteLine("2. Nağd pul");
                        Console.WriteLine("3. Edilən əməliyyatların siyahısı");
                        Console.WriteLine("4. Kartdan karta köçürmə");
                        Console.WriteLine("5. Çıxış");
                        Console.Write("\nSeçiminiz: ");
                        string choice = Console.ReadLine();

                        switch (choice)
                        {
                            case "1":
                                Console.WriteLine($"\nCari Balansınız: {currentClient.Card.Balance} AZN");
                                Console.WriteLine("Davam etmək üçün hər hansı bir düyməyə basın...");
                                Console.ReadKey();
                                break;

                            case "2":
                                ShowCashMenu(currentClient);
                                break;

                            case "3":
                                ShowHistoryMenu(currentClient);
                                break;

                            case "4":
                                TransferMoneyMenu(currentClient, bank);
                                break;

                            case "5":
                                sessionActive = false;
                                break;

                            default:
                                Console.WriteLine("Yanlış seçim etdiniz!");
                                System.Threading.Thread.Sleep(1500);
                                break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}