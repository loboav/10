using System;
using System.Collections.Generic;
using System.Linq;

namespace ApartmentRental
{
    class Program
    {
        private static ApartmentManager? manager;
        
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            string xmlPath = "Apartments.xml";
            manager = new ApartmentManager(xmlPath);

            // Подписка на события с использованием делегатов
            manager.OnApartmentViewed += OnApartmentViewedHandler;
            manager.OnApartmentSaved += OnApartmentSavedHandler;
            manager.OnSearchPerformed += OnSearchPerformedHandler;

            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║   СИСТЕМА АРЕНДЫ КВАРТИР - Лабораторная работа №6     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            bool exit = false;
            while (!exit)
            {
                ShowMainMenu();
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        ClientMenu();
                        break;
                    case "2":
                        OwnerMenu();
                        break;
                    case "3":
                        ShowStatistics();
                        break;
                    case "4":
                        exit = true;
                        Console.WriteLine("\nСпасибо за использование программы!");
                        break;
                    default:
                        Console.WriteLine("\nНеверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }

        static void ShowMainMenu()
        {
            Console.WriteLine("\n" + new string('=', 56));
            Console.WriteLine("ГЛАВНОЕ МЕНЮ:");
            Console.WriteLine("1. Режим клиента");
            Console.WriteLine("2. Режим собственника");
            Console.WriteLine("3. Статистика");
            Console.WriteLine("4. Выход");
            Console.Write("\nВыберите пункт меню: ");
        }

        static void ClientMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n" + new string('-', 56));
                Console.WriteLine("МЕНЮ КЛИЕНТА:");
                Console.WriteLine("1. Просмотр квартир по регионам");
                Console.WriteLine("2. Поиск квартир с фильтрами");
                Console.WriteLine("3. Просмотр конкретной квартиры");
                Console.WriteLine("4. Сохранить квартиру в файл");
                Console.WriteLine("5. Просмотр топ популярных квартир");
                Console.WriteLine("6. Назад");
                Console.Write("\nВыберите пункт: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        BrowseByRegion();
                        break;
                    case "2":
                        SearchWithFilters();
                        break;
                    case "3":
                        ViewSpecificApartment();
                        break;
                    case "4":
                        SaveApartmentToFile();
                        break;
                    case "5":
                        ViewTopApartments();
                        break;
                    case "6":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("\nНеверный выбор.");
                        break;
                }
            }
        }

        static void OwnerMenu()
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine("\n" + new string('-', 56));
                Console.WriteLine("МЕНЮ СОБСТВЕННИКА:");
                Console.WriteLine("1. Добавить объявление о квартире");
                Console.WriteLine("2. Просмотр всех квартир с количеством просмотров");
                Console.WriteLine("3. Сгенерировать отчет о популярности");
                Console.WriteLine("4. Назад");
                Console.Write("\nВыберите пункт: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        AddNewApartment();
                        break;
                    case "2":
                        ViewAllApartmentsWithViews();
                        break;
                    case "3":
                        GenerateReport();
                        break;
                    case "4":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("\nНеверный выбор.");
                        break;
                }
            }
        }

        static void BrowseByRegion()
        {
            if (manager == null) return;

            Console.WriteLine("\n=== ВЫБОР РЕГИОНА ===");
            var regions = manager.GetUniqueRegions();
            
            for (int i = 0; i < regions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {regions[i]}");
            }

            Console.Write("\nВыберите регион (номер): ");
            if (int.TryParse(Console.ReadLine(), out int regionIndex) && 
                regionIndex > 0 && regionIndex <= regions.Count)
            {
                string selectedRegion = regions[regionIndex - 1];
                var apartments = manager.SearchByRegion(selectedRegion);

                if (apartments.Count == 0)
                {
                    Console.WriteLine("\nВ этом регионе нет доступных квартир.");
                    return;
                }

                Console.WriteLine($"\n=== КВАРТИРЫ В РЕГИОНЕ: {selectedRegion.ToUpper()} ===");
                DisplayApartmentList(apartments);
            }
            else
            {
                Console.WriteLine("\nНеверный номер региона.");
            }
        }

        static void SearchWithFilters()
        {
            if (manager == null) return;

            Console.WriteLine("\n=== ПОИСК С ФИЛЬТРАМИ ===");
            
            Console.Write("Регион (Enter для пропуска): ");
            string region = Console.ReadLine() ?? "";
            
            Console.Write("Минимум комнат (Enter для пропуска): ");
            int? minRooms = int.TryParse(Console.ReadLine(), out int mr) ? mr : null;
            
            Console.Write("Максимум комнат (Enter для пропуска): ");
            int? maxRooms = int.TryParse(Console.ReadLine(), out int maxr) ? maxr : null;
            
            Console.Write("Максимальная цена (Enter для пропуска): ");
            decimal? maxPrice = decimal.TryParse(Console.ReadLine(), out decimal mp) ? mp : null;

            var results = manager.FilterApartments(
                string.IsNullOrWhiteSpace(region) ? null : region,
                minRooms, maxRooms, maxPrice, true);

            if (results.Count == 0)
            {
                Console.WriteLine("\nПо заданным критериям квартиры не найдены.");
                return;
            }

            Console.WriteLine($"\n=== НАЙДЕНО КВАРТИР: {results.Count} ===");
            DisplayApartmentList(results);
        }

        static void ViewSpecificApartment()
        {
            if (manager == null) return;

            Console.Write("\nВведите ID квартиры: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var apartment = manager.GetApartmentById(id);
                if (apartment != null)
                {
                    manager.ViewApartment(id);
                    Console.WriteLine("\n" + new string('=', 56));
                    apartment.DisplayInfo();
                    
                    Console.WriteLine("\n=== РАСЧЕТ СТОИМОСТИ АРЕНДЫ ===");
                    Console.WriteLine($"3 дня: {apartment.CalculateRentalCost(3).ToFormattedPrice()}");
                    Console.WriteLine($"7 дней: {apartment.CalculateRentalCost(7).ToFormattedPrice()} (скидка 5%)");
                    Console.WriteLine($"14 дней: {apartment.CalculateRentalCost(14).ToFormattedPrice()} (скидка 5%)");
                    Console.WriteLine($"30 дней: {apartment.CalculateRentalCost(30).ToFormattedPrice()} (скидка 10%)");
                }
                else
                {
                    Console.WriteLine("\nКвартира с таким ID не найдена.");
                }
            }
            else
            {
                Console.WriteLine("\nНеверный формат ID.");
            }
        }

        static void SaveApartmentToFile()
        {
            if (manager == null) return;

            Console.Write("\nВведите ID квартиры для сохранения: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var apartment = manager.GetApartmentById(id);
                if (apartment != null)
                {
                    Console.Write("Введите имя файла (без расширения): ");
                    string fileName = Console.ReadLine() ?? "apartment";
                    
                    if (string.IsNullOrWhiteSpace(fileName))
                        fileName = $"apartment_{id}";

                    manager.SaveApartmentToFile(apartment, fileName);
                }
                else
                {
                    Console.WriteLine("\nКвартира с таким ID не найдена.");
                }
            }
            else
            {
                Console.WriteLine("\nНеверный формат ID.");
            }
        }

        static void ViewTopApartments()
        {
            if (manager == null) return;

            Console.WriteLine("\n=== ТОП-5 ПОПУЛЯРНЫХ КВАРТИР ===");
            var topApartments = manager.GetAllApartments()
                .GetMostViewed(5)
                .ToList();

            if (topApartments.Count == 0)
            {
                Console.WriteLine("Нет данных о просмотрах.");
                return;
            }

            int position = 1;
            foreach (var apt in topApartments)
            {
                Console.WriteLine($"\n{position}. {apt.GetShortInfo()}");
                Console.WriteLine($"   Просмотров: {apt.Views}");
                position++;
            }
        }

        static void AddNewApartment()
        {
            if (manager == null) return;

            Console.WriteLine("\n=== ДОБАВЛЕНИЕ НОВОЙ КВАРТИРЫ ===");
            
            try
            {
                Apartment newApt = new Apartment();

                Console.Write("Регион: ");
                newApt.Region = Console.ReadLine() ?? "";

                Console.Write("Адрес: ");
                newApt.Address = Console.ReadLine() ?? "";

                Console.Write("Количество комнат: ");
                newApt.Rooms = int.Parse(Console.ReadLine() ?? "1");

                Console.Write("Площадь (м²): ");
                newApt.Area = double.Parse(Console.ReadLine() ?? "0");

                Console.Write("Этаж: ");
                newApt.Floor = int.Parse(Console.ReadLine() ?? "1");

                Console.Write("Цена за сутки (BYN): ");
                newApt.PricePerDay = decimal.Parse(Console.ReadLine() ?? "0");

                Console.Write("Описание: ");
                newApt.Description = Console.ReadLine() ?? "";

                newApt.Views = 0;
                newApt.IsAvailable = true;

                manager.AddApartment(newApt);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка при добавлении квартиры: {ex.Message}");
            }
        }

        static void ViewAllApartmentsWithViews()
        {
            if (manager == null) return;

            var apartments = manager.GetAllApartments()
                .OrderByDescending(a => a.Views)
                .ToList();

            Console.WriteLine("\n=== ВСЕ КВАРТИРЫ С ПРОСМОТРАМИ ===");
            
            foreach (var apt in apartments)
            {
                Console.WriteLine($"\n{apt.GetShortInfo()}");
                Console.WriteLine($"Просмотров: {apt.Views} | Статус: {apt.GetAvailabilityStatus()}");
            }
        }

        static void GenerateReport()
        {
            if (manager == null) return;

            Console.Write("\nВведите имя файла для отчета (без расширения): ");
            string fileName = Console.ReadLine() ?? "report";
            
            if (string.IsNullOrWhiteSpace(fileName))
                fileName = "popularity_report";

            if (!fileName.EndsWith(".txt"))
                fileName += ".txt";

            manager.GeneratePopularityReport(fileName);
        }

        static void ShowStatistics()
        {
            if (manager == null) return;
            manager.DisplayStatistics();
        }

        static void DisplayApartmentList(List<Apartment> apartments)
        {
            for (int i = 0; i < apartments.Count; i++)
            {
                Console.WriteLine($"\n{i + 1}. {apartments[i].GetShortInfo()}");
                Console.WriteLine($"   {apartments[i].GetAvailabilityStatus()} | Просмотров: {apartments[i].Views}");
            }
        }

        // Обработчики событий (делегаты)
        static void OnApartmentViewedHandler(Apartment apartment)
        {
            Console.WriteLine($"\n[Событие] Квартира ID:{apartment.Id} просмотрена. Всего просмотров: {apartment.Views}");
        }

        static void OnApartmentSavedHandler(Apartment apartment)
        {
            Console.WriteLine($"[Событие] Информация о квартире ID:{apartment.Id} сохранена в файл.");
        }

        static void OnSearchPerformedHandler(string criteria, int count)
        {
            Console.WriteLine($"[Событие] Выполнен поиск. Критерии: {criteria}. Найдено: {count}");
        }
    }
}
