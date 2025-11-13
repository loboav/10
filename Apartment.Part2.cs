using System;

namespace ApartmentRental
{
    /// <summary>
    /// Partial класс квартиры - часть 2 (методы)
    /// </summary>
    public partial class Apartment : RealEstateBase
    {
        /// <summary>
        /// Переопределенный метод отображения информации
        /// </summary>
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Количество комнат: {Rooms}");
            Console.WriteLine($"Площадь: {Area} м²");
            Console.WriteLine($"Этаж: {Floor}");
            Console.WriteLine($"Просмотров: {Views}");
            Console.WriteLine(new string('-', 50));
        }

        /// <summary>
        /// Переопределенный метод расчета стоимости с учетом скидок
        /// </summary>
        public override decimal CalculateRentalCost(int days)
        {
            decimal baseCost = base.CalculateRentalCost(days);
            
            // Скидка 5% при аренде от 7 дней
            if (days >= 7 && days < 30)
                return baseCost * 0.95m;
            
            // Скидка 10% при аренде от 30 дней
            if (days >= 30)
                return baseCost * 0.90m;
            
            return baseCost;
        }

        /// <summary>
        /// Метод для увеличения счетчика просмотров
        /// </summary>
        public void IncrementViews()
        {
            Views++;
        }

        /// <summary>
        /// Метод для получения краткой информации
        /// </summary>
        public string GetShortInfo()
        {
            return $"[ID: {Id}] {Rooms}-комн., {Area}м², {Floor} этаж - {PricePerDay} BYN/сутки ({Region})";
        }

        /// <summary>
        /// Метод для проверки соответствия критериям поиска
        /// </summary>
        public bool MatchesCriteria(int? minRooms, int? maxRooms, decimal? maxPrice)
        {
            bool matches = true;

            if (minRooms.HasValue && Rooms < minRooms.Value)
                matches = false;

            if (maxRooms.HasValue && Rooms > maxRooms.Value)
                matches = false;

            if (maxPrice.HasValue && PricePerDay > maxPrice.Value)
                matches = false;

            return matches;
        }

        /// <summary>
        /// Статический метод для сравнения квартир по цене
        /// </summary>
        public static int CompareByPrice(Apartment a1, Apartment a2)
        {
            return a1.PricePerDay.CompareTo(a2.PricePerDay);
        }

        /// <summary>
        /// Статический метод для сравнения квартир по площади
        /// </summary>
        public static int CompareByArea(Apartment a1, Apartment a2)
        {
            return a1.Area.CompareTo(a2.Area);
        }
    }
}
