using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class PractTasks
    {
        public void Run()
        {
            Console.WriteLine("Виконання завдань 1-7");
            Console.WriteLine("Завдання 1");

            DrawSquare(4, '#');

            Console.WriteLine("Завдання 2");
            Console.WriteLine($"Число 1221 є паліндромом: {IsPalindrome(1221)}");
            Console.WriteLine($"Число 7854 є паліндромом: {IsPalindrome(7854)}");

            Console.WriteLine("Завдання 3");
            int[] original = { 1, 2, 6, -1, 88, 7, 6 };
            int[] filter = { 6, 88, 7 };
            int[] result = FilterArray(original, filter);

            Console.Write("Результат фільтрації: ");
            foreach (var item in result)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();

            Console.WriteLine("Завдання 4");
            Website site = new Website("Google", "https://www.google.com", "Пошукова система", "142.250.190.46");
            site.OutputData();

            Console.WriteLine("Завдання 5");
            Magazine mag = new Magazine("Forbes", 1917, "Діловий журнал", "+380441234567", "info@forbes.ua");
            mag.OutputData();

            Console.WriteLine("Завдання 6");
            Store store = new Store("АТБ", "вул. Хрещатик, 1", "Супермаркет", "+380800500500", "support@atbmarket.com");
            store.OutputData();

            Console.WriteLine("Завдання 7");
            try
            {
                Reservoir tank = new Reservoir(100.0, "Сталь");
                tank.Fill(40.0);
                tank.Fill(70.0); 
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"OverflowException: {ex.Message}");
            }
        }

        public void DrawSquare(int sideLength, char symbol)
        {
            if (sideLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sideLength),
                    $"Argument '{nameof(sideLength)}' must be positive");
            }

            for (int i = 0; i < sideLength; i++)
            {
                for (int j = 0; j < sideLength; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
        }

        public bool IsPalindrome(int number)
        {
            string s = number.ToString();
            int len = s.Length;
            for (int i = 0; i < len / 2; i++)
            {
                if (s[i] != s[len - 1 - i])
                {
                    return false;
                }
            }
            return true;
        }

        public int[] FilterArray(int[] originalArray, int[] filterArray)
        {
            if (originalArray == null)
            {
                throw new ArgumentNullException(nameof(originalArray));
            }
            if (filterArray == null)
            {
                return originalArray;
            }

            List<int> result = new List<int>();
            for (int i = 0; i < originalArray.Length; i++)
            {
                bool found = false;
                for (int j = 0; j < filterArray.Length; j++)
                {
                    if (originalArray[i] == filterArray[j])
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    result.Add(originalArray[i]);
                }
            }
            return result.ToArray();
        }
    }

    internal class Website
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string Description { get; set; }
        public string IpAddress { get; set; }

        public Website(string name, string url, string description, string ipAddress)
        {
            Name = name;
            Url = url;
            Description = description;
            IpAddress = ipAddress;
        }

        public void OutputData()
        {
            Console.WriteLine($"Сайт: {Name}, URL: {Url}, IP: {IpAddress}");
        }
    }

    internal class Magazine
    {
        public string Title { get; set; }
        public int FoundationYear { get; set; }
        public string Description { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public Magazine(string title, int foundationYear, string description, string phone, string email)
        {
            Title = title;
            FoundationYear = foundationYear;
            Description = description;
            Phone = phone;
            Email = email;
        }

        public void OutputData()
        {
            Console.WriteLine($"Журнал: {Title}, Рік: {FoundationYear}, Email: {Email}");
        }
    }

    internal class Store
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string ProfileDescription { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public Store(string name, string address, string profileDescription, string phone, string email)
        {
            Name = name;
            Address = address;
            ProfileDescription = profileDescription;
            Phone = phone;
            Email = email;
        }

        public void OutputData()
        {
            Console.WriteLine($"Магазин: {Name}, Адреса: {Address}, Телефон: {Phone}");
        }
    }

    internal class Reservoir
    {
        private double totalVolume;
        private double currentVolume;
        private string material;
        private bool isFull;

        public double TotalVolume => totalVolume;
        public double CurrentVolume => currentVolume;
        public string Material => material;
        public bool IsFull => isFull;

        public Reservoir(double volume)
        {
            totalVolume = volume;
            currentVolume = 0;
            material = "Не вказано";
            isFull = false;
        }

        public Reservoir(double volume, string material)
        {
            totalVolume = volume;
            currentVolume = 0;
            this.material = material;
            isFull = false;
        }

        public Reservoir(double volume, string material, bool isFull)
        {
            totalVolume = volume;
            this.material = material;
            this.isFull = isFull;
            currentVolume = isFull ? volume : 0;
        }

        public void Fill(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive");
            }

            if (currentVolume + amount > totalVolume)
            {
                throw new OverflowException("Спроба переповнення резервуара");
            }

            currentVolume += amount;
            if (currentVolume >= totalVolume)
            {
                isFull = true;
            }
        }

        public void Empty()
        {
            currentVolume = 0;
            isFull = false;
        }
    }
}