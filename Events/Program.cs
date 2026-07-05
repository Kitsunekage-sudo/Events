using System;
using System.Collections.Generic;
using System.Linq;

namespace BankSystem
{
    
    public delegate void MonthStartHandler(DateTime monthDate);
    public delegate void InterestAccrualHandler(Client client, decimal accruedAmount);
    public delegate void ClientInfoUpdateHandler(List<Client> clients);

    
    public class Client
    {
        private decimal _balance;
        private bool _isSubscribedToInterest;

        public string FullName { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance
        {
            get => _balance;
            set
            {
                _balance = value;
                UpdateVipStatus();
            }
        }
        public DateTime AccountOpeningDate { get; set; }
        public decimal InterestRate { get; set; }
        public bool IsVip { get; private set; }

        
        public bool IsSubscribedToInterest => _isSubscribedToInterest;

        public Client(string fullName, string accountNumber, decimal initialBalance,
                     DateTime openingDate, decimal interestRate = 0.05m)
        {
            FullName = fullName;
            AccountNumber = accountNumber;
            Balance = initialBalance;
            AccountOpeningDate = openingDate;
            InterestRate = interestRate;
            UpdateVipStatus();
        }

        private void UpdateVipStatus()
        {
            IsVip = Balance > 50000m; 
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сума поповнення має бути додатньою");

            Balance += amount;
            Console.WriteLine($"Клієнт {FullName} поповнив рахунок на {amount:C}. Новий баланс: {Balance:C}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сума зняття має бути додатньою");

            if (amount > Balance)
                throw new InvalidOperationException($"Недостатньо коштів. Доступно: {Balance:C}");

            Balance -= amount;
            Console.WriteLine($"Клієнт {FullName} зняв {amount:C}. Новий баланс: {Balance:C}");
        }

        public decimal CalculateMonthlyInterest()
        {
            return Balance * (InterestRate / 12);
        }

        public void ApplyInterest(Client client, decimal accruedAmount)
        {
            
            Balance += accruedAmount;
            Console.WriteLine($"✅ Нараховано відсотки клієнту {FullName}: {accruedAmount:C}. Новий баланс: {Balance:C}");
        }

        public string GetClientInfo()
        {
            return $@"
╔══════════════════════════════════════════════════════════════╗
║                   ІНФОРМАЦІЯ ПРО КЛІЄНТА                       
╠══════════════════════════════════════════════════════════════╣
║ ПІБ:           {FullName,-45} ║
║ Номер рахунку: {AccountNumber,-45} ║
║ Баланс:        {Balance,45:C} ║
║ Дата відкриття:{AccountOpeningDate.ToShortDateString(),-45} ║
║ Ставка:        {InterestRate * 100,45:F2}% ║
║ VIP статус:    {IsVip,-45} ║
╚══════════════════════════════════════════════════════════════╝";
        }

        
        public void SubscribeToInterest(Bank bank)
        {
            if (!_isSubscribedToInterest)
            {
                bank.OnInterestAccrual += ApplyInterest;
                _isSubscribedToInterest = true;
                Console.WriteLine($"📌 Клієнт {FullName} підписався на нарахування відсотків");
            }
        }

        public void UnsubscribeFromInterest(Bank bank)
        {
            if (_isSubscribedToInterest)
            {
                bank.OnInterestAccrual -= ApplyInterest;
                _isSubscribedToInterest = false;
                Console.WriteLine($"❌ Клієнт {FullName} відписався від нарахування відсотків");
            }
        }
    }

   
    public class Bank
    {
        private List<Client> clients = new List<Client>();

        // Події
        public event MonthStartHandler OnMonthStart;
        public event InterestAccrualHandler OnInterestAccrual;
        public event ClientInfoUpdateHandler OnClientInfoUpdate;

        public List<Client> Clients => clients;

        public void AddClient(Client client)
        {
            if (clients.Any(c => c.AccountNumber == client.AccountNumber))
                throw new InvalidOperationException($"Клієнт з номером рахунку {client.AccountNumber} вже існує");

            clients.Add(client);
            Console.WriteLine($"➕ Додано клієнта: {client.FullName}");
        }

        public void RemoveClient(string accountNumber)
        {
            var client = clients.FirstOrDefault(c => c.AccountNumber == accountNumber);
            if (client == null)
                throw new ArgumentException($"Клієнта з номером рахунку {accountNumber} не знайдено");

            
            if (client.IsSubscribedToInterest)
                client.UnsubscribeFromInterest(this);

            clients.Remove(client);
            Console.WriteLine($"➖ Видалено клієнта: {client.FullName}");
        }

        public void SimulateYear()
        {
            DateTime currentDate = DateTime.Now;
            Console.WriteLine("\n" + new string('=', 80));
            Console.WriteLine($"🏦 РОЗПОЧИНАЄТЬСЯ СИМУЛЯЦІЯ РОБОТИ БАНКУ ЗА РІК ({(currentDate.Year)}-{(currentDate.Year + 1)})");
            Console.WriteLine(new string('=', 80) + "\n");

            for (int month = 1; month <= 12; month++)
            {
                DateTime monthDate = new DateTime(currentDate.Year + (month / 12), month % 12 + 1, 1);
                if (month == 12)
                    monthDate = new DateTime(currentDate.Year + 1, 1, 1);

                Console.WriteLine("\n" + new string('-', 80));
                Console.WriteLine($"📅 МІСЯЦЬ {month}/12: {monthDate:MMMM yyyy}");
                Console.WriteLine(new string('-', 80));

                
                OnMonthStart?.Invoke(monthDate);

                
                Console.WriteLine("\n📊 Процес нарахування відсотків:");

                
                foreach (var client in clients)
                {
                    
                    bool shouldSubscribe = client.Balance > 1000m;

                 
                    bool isAccountYoung = (DateTime.Now - client.AccountOpeningDate).TotalDays < 365 * 3;

                
                    bool shouldUnsubscribe = client.Balance <= 1000m || !isAccountYoung;

                    
                    if (shouldSubscribe && !client.IsSubscribedToInterest)
                    {
                        client.SubscribeToInterest(this);
                    }
                    else if (shouldUnsubscribe && client.IsSubscribedToInterest)
                    {
                        client.UnsubscribeFromInterest(this);
                    }
                }

      
                Console.WriteLine("\n💸 Нарахування відсотків:");
                foreach (var client in clients)
                {
                    if (client.IsSubscribedToInterest)
                    {
                        decimal interestAmount = client.CalculateMonthlyInterest();
                        if (interestAmount > 0)
                        {
                            OnInterestAccrual?.Invoke(client, interestAmount);
                        }
                    }
                }

            
                Console.WriteLine("\n📋 Інформація про всіх клієнтів:");
                OnClientInfoUpdate?.Invoke(clients);

                SimulateMonthlyTransactions(month);
            }

            Console.WriteLine("\n" + new string('=', 80));
            Console.WriteLine("🏁 СИМУЛЯЦІЯ РОБОТИ БАНКУ ЗА РІК ЗАВЕРШЕНА");
            Console.WriteLine(new string('=', 80));
        }

        private void SimulateMonthlyTransactions(int month)
        {
            
            if (clients.Count > 0 && month % 3 == 0)
            {
                var random = new Random();
                var client = clients[random.Next(clients.Count)];
                decimal amount = random.Next(100, 1000);

                if (random.Next(2) == 0)
                {
                    try { client.Deposit(amount); }
                    catch (Exception ex) { Console.WriteLine($"Помилка: {ex.Message}"); }
                }
                else
                {
                    try { client.Withdraw(amount); }
                    catch (Exception ex) { Console.WriteLine($"Помилка: {ex.Message}"); }
                }
            }
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Банківська система";

         
            Bank bank = new Bank();

           
            var clients = new List<Client>
            {
                new Client("Іван Петренко", "UA1234567890", 15000m, new DateTime(2020, 1, 15), 0.05m),
                new Client("Марія Коваленко", "UA0987654321", 800m, new DateTime(2021, 3, 20), 0.06m),
                new Client("Олександр Шевченко", "UA5678901234", 25000m, new DateTime(2022, 6, 10), 0.045m),
                new Client("Наталія Бондаренко", "UA4321098765", 1200m, new DateTime(2019, 8, 5), 0.055m),
                new Client("Петро Мельник", "UA7890123456", 3000m, new DateTime(2023, 2, 1), 0.05m)
            };

            
            Console.WriteLine("🏦 СТВОРЕННЯ КЛІЄНТІВ БАНКУ");
            Console.WriteLine(new string('=', 80));
            foreach (var client in clients)
            {
                bank.AddClient(client);
            }
            Console.WriteLine();

      
            bank.OnMonthStart += DisplayMonthInfo;
            bank.OnInterestAccrual += LogClientInterest;
            bank.OnClientInfoUpdate += DisplayAllClientInfo;

            bank.SimulateYear();

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }

        static void DisplayMonthInfo(DateTime monthDate)
        {
            Console.WriteLine($"\n📆 Початок місяця: {monthDate:dd.MM.yyyy}");
            Console.WriteLine($"📊 Статистика місяця: {monthDate:MMMM yyyy}");
            Console.WriteLine($"📈 Кількість днів у місяці: {DateTime.DaysInMonth(monthDate.Year, monthDate.Month)}");
        }

        
        static void LogClientInterest(Client client, decimal accruedAmount)
        {
            Console.WriteLine($"  📈 {client.FullName} (рах. {client.AccountNumber}): " +
                            $"нараховано {accruedAmount:C} (ставка: {client.InterestRate * 100:F2}%)");
        }

       
        static void DisplayAllClientInfo(List<Client> clients)
        {
            if (clients == null || clients.Count == 0)
            {
                Console.WriteLine("⚠️ Немає клієнтів у банку");
                return;
            }

            Console.WriteLine($"\n📊 ЗВІТ ПРО КЛІЄНТІВ БАНКУ (Всього: {clients.Count})");
            Console.WriteLine(new string('=', 80));

            decimal totalBalance = clients.Sum(c => c.Balance);
            int vipCount = clients.Count(c => c.IsVip);
            int subscribedCount = clients.Count(c => c.IsSubscribedToInterest);

            Console.WriteLine($"📊 Загальний баланс банку: {totalBalance,55:C}");
            Console.WriteLine($"👑 VIP клієнтів: {vipCount,56}");
            Console.WriteLine($"📌 Підписано на відсотки: {subscribedCount,51}");
            Console.WriteLine(new string('-', 80));

            
            foreach (var client in clients)
            {
                Console.WriteLine(client.GetClientInfo());
                Console.WriteLine();
            }

            Console.WriteLine(new string('=', 80));
        }
    }
}