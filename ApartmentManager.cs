using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace ApartmentRental
{
    /// <summary>
    /// Делегаты для обработки событий
    /// </summary>
    public delegate void ApartmentEventHandler(Apartment apartment);
    public delegate void SearchEventHandler(string searchCriteria, int resultsCount);

    /// <summary>
    /// Класс для управления квартирами
    /// </summary>
    public class ApartmentManager
    {
        private List<Apartment> apartments;
        private string xmlFilePath;

        // События с использованием делегатов
        public event ApartmentEventHandler? OnApartmentViewed;
        public event ApartmentEventHandler? OnApartmentSaved;
        public event SearchEventHandler? OnSearchPerformed;

        public ApartmentManager(string xmlPath)
        {
            xmlFilePath = xmlPath;
            apartments = new List<Apartment>();
            LoadApartmentsFromXml();
        }

        /// <summary>
        /// Загрузка квартир из XML с использованием LINQ to XML
        /// </summary>
        public void LoadApartmentsFromXml()
        {
            try
            {
                if (!File.Exists(xmlFilePath))
                {
                    Console.WriteLine($"Файл {xmlFilePath} не найден!");
                    return;
                }

                XDocument doc = XDocument.Load(xmlFilePath);

                // LINQ to XML для чтения данных
                apartments = (from apt in doc.Descendants("Apartment")
                             select new Apartment
                             {
                                 Id = (int)apt.Element("Id")!,
                                 Region = (string)apt.Element("Region")!,
                                 Address = (string)apt.Element("Address")!,
                                 Rooms = (int)apt.Element("Rooms")!,
                                 Area = (double)apt.Element("Area")!,
                                 Floor = (int)apt.Element("Floor")!,
                                 PricePerDay = (decimal)apt.Element("PricePerDay")!,
                                 Description = (string)apt.Element("Description")!,
                                 Views = (int)apt.Element("Views")!,
                                 IsAvailable = (bool)apt.Element("IsAvailable")!
                             }).ToList();

                Console.WriteLine($"Загружено {apartments.Count} квартир из XML");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке XML: {ex.Message}");
            }
        }

        /// <summary>
        /// Сохранение квартир в XML
        /// </summary>
        public void SaveApartmentsToXml()
        {
            try
            {
                XDocument doc = new XDocument(
                    new XElement("Apartments",
                        from apt in apartments
                        select new XElement("Apartment",
                            new XElement("Id", apt.Id),
                            new XElement("Region", apt.Region),
                            new XElement("Address", apt.Address),
                            new XElement("Rooms", apt.Rooms),
                            new XElement("Area", apt.Area),
                            new XElement("Floor", apt.Floor),
                            new XElement("PricePerDay", apt.PricePerDay),
                            new XElement("Description", apt.Description),
                            new XElement("Views", apt.Views),
                            new XElement("IsAvailable", apt.IsAvailable)
                        )
                    )
                );

                doc.Save(xmlFilePath);
                Console.WriteLine("Данные успешно сохранены в XML");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении XML: {ex.Message}");
            }
        }

        /// <summary>
        /// Получение всех квартир
        /// </summary>
        public List<Apartment> GetAllApartments()
        {
            return apartments;
        }

        /// <summary>
        /// Получение уникальных регионов с использованием LINQ
        /// </summary>
        public List<string> GetUniqueRegions()
        {
            return apartments
                .Select(a => a.Region)
                .Distinct()
                .OrderBy(r => r)
                .ToList();
        }

        /// <summary>
        /// Поиск квартир по региону
        /// </summary>
        public List<Apartment> SearchByRegion(string region)
        {
            var results = apartments
                .Where(a => a.Region.Equals(region, StringComparison.OrdinalIgnoreCase))
                .ToList();

            OnSearchPerformed?.Invoke($"Регион: {region}", results.Count);
            return results;
        }

        /// <summary>
        /// Фильтрация квартир с использованием LINQ to Objects
        /// </summary>
        public List<Apartment> FilterApartments(string? region = null, int? minRooms = null, 
            int? maxRooms = null, decimal? maxPrice = null, bool? availableOnly = null)
        {
            var query = apartments.AsEnumerable();

            if (!string.IsNullOrEmpty(region))
                query = query.Where(a => a.Region.Equals(region, StringComparison.OrdinalIgnoreCase));

            if (minRooms.HasValue)
                query = query.Where(a => a.Rooms >= minRooms.Value);

            if (maxRooms.HasValue)
                query = query.Where(a => a.Rooms <= maxRooms.Value);

            if (maxPrice.HasValue)
                query = query.Where(a => a.PricePerDay <= maxPrice.Value);

            if (availableOnly.HasValue && availableOnly.Value)
                query = query.Where(a => a.IsAvailable);

            var results = query.ToList();
            
            string criteria = $"Регион: {region ?? "все"}, Комнаты: {minRooms}-{maxRooms}, Цена до: {maxPrice}";
            OnSearchPerformed?.Invoke(criteria, results.Count);

            return results;
        }

        /// <summary>
        /// Получение квартиры по ID
        /// </summary>
        public Apartment? GetApartmentById(int id)
        {
            return apartments.FirstOrDefault(a => a.Id == id);
        }

        /// <summary>
        /// Просмотр квартиры (увеличение счетчика)
        /// </summary>
        public void ViewApartment(int id)
        {
            var apartment = GetApartmentById(id);
            if (apartment != null)
            {
                apartment.IncrementViews();
                OnApartmentViewed?.Invoke(apartment);
                SaveApartmentsToXml();
            }
        }

        /// <summary>
        /// Сохранение информации о квартире в текстовый файл
        /// </summary>
        public void SaveApartmentToFile(Apartment apartment, string fileName)
        {
            try
            {
                // Проверка расширения файла
                if (!fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                    fileName += ".txt";

                using (StreamWriter writer = new StreamWriter(fileName, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("=== ИНФОРМАЦИЯ О КВАРТИРЕ ===");
                    writer.WriteLine($"Дата сохранения: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                    writer.WriteLine();
                    writer.WriteLine($"ID: {apartment.Id}");
                    writer.WriteLine($"Регион: {apartment.Region}");
                    writer.WriteLine($"Адрес: {apartment.Address}");
                    writer.WriteLine($"Количество комнат: {apartment.Rooms}");
                    writer.WriteLine($"Площадь: {apartment.Area} м²");
                    writer.WriteLine($"Этаж: {apartment.Floor}");
                    writer.WriteLine($"Цена за сутки: {apartment.PricePerDay.ToFormattedPrice()}");
                    writer.WriteLine($"Описание: {apartment.Description}");
                    writer.WriteLine($"Статус: {apartment.GetAvailabilityStatus()}");
                    writer.WriteLine($"Количество просмотров: {apartment.Views}");
                    writer.WriteLine();
                    writer.WriteLine("=== РАСЧЕТ СТОИМОСТИ ===");
                    writer.WriteLine($"7 дней: {apartment.CalculateRentalCost(7).ToFormattedPrice()}");
                    writer.WriteLine($"14 дней: {apartment.CalculateRentalCost(14).ToFormattedPrice()}");
                    writer.WriteLine($"30 дней: {apartment.CalculateRentalCost(30).ToFormattedPrice()}");
                }

                OnApartmentSaved?.Invoke(apartment);
                Console.WriteLine($"\nИнформация успешно сохранена в файл: {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении файла: {ex.Message}");
            }
        }

        /// <summary>
        /// Добавление новой квартиры (для собственника)
        /// </summary>
        public void AddApartment(Apartment apartment)
        {
            apartment.Id = apartments.Any() ? apartments.Max(a => a.Id) + 1 : 1;
            apartments.Add(apartment);
            SaveApartmentsToXml();
            Console.WriteLine($"Квартира успешно добавлена с ID: {apartment.Id}");
        }

        /// <summary>
        /// Получение статистики с использованием LINQ
        /// </summary>
        public void DisplayStatistics()
        {
            Console.WriteLine("\n=== СТАТИСТИКА ===");
            Console.WriteLine($"Всего квартир: {apartments.Count}");
            Console.WriteLine($"Доступных: {apartments.Count(a => a.IsAvailable)}");
            Console.WriteLine($"Занятых: {apartments.Count(a => !a.IsAvailable)}");
            Console.WriteLine($"Средняя цена: {apartments.Average(a => a.PricePerDay):F2} BYN");
            Console.WriteLine($"Минимальная цена: {apartments.Min(a => a.PricePerDay):F2} BYN");
            Console.WriteLine($"Максимальная цена: {apartments.Max(a => a.PricePerDay):F2} BYN");
            Console.WriteLine($"Всего просмотров: {apartments.Sum(a => a.Views)}");
            
            Console.WriteLine("\nРаспределение по регионам:");
            var regionStats = apartments
                .GroupBy(a => a.Region)
                .Select(g => new { Region = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count);

            foreach (var stat in regionStats)
            {
                Console.WriteLine($"  {stat.Region}: {stat.Count} квартир");
            }
        }

        /// <summary>
        /// Создание отчета о популярных квартирах с использованием LINQ to Objects
        /// </summary>
        public void GeneratePopularityReport(string fileName)
        {
            try
            {
                var popularApartments = apartments
                    .OrderByDescending(a => a.Views)
                    .ThenBy(a => a.PricePerDay)
                    .Take(10);

                using (StreamWriter writer = new StreamWriter(fileName, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("=== ОТЧЕТ О ПОПУЛЯРНЫХ КВАРТИРАХ ===");
                    writer.WriteLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                    writer.WriteLine();

                    int position = 1;
                    foreach (var apt in popularApartments)
                    {
                        writer.WriteLine($"{position}. {apt.GetShortInfo()}");
                        writer.WriteLine($"   Просмотров: {apt.Views}");
                        writer.WriteLine();
                        position++;
                    }
                }

                Console.WriteLine($"Отчет сохранен в файл: {fileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании отчета: {ex.Message}");
            }
        }
    }
}
