using System;
using System.Collections.Generic;
using System.Linq;

namespace ApartmentRental
{
    /// <summary>
    /// Класс с методами расширения
    /// </summary>
    public static class Extensions
    {
        /// <summary>
        /// Метод расширения для форматирования цены
        /// </summary>
        public static string ToFormattedPrice(this decimal price)
        {
            return $"{price:F2} BYN";
        }

        /// <summary>
        /// Метод расширения для получения описания доступности
        /// </summary>
        public static string GetAvailabilityStatus(this Apartment apartment)
        {
            return apartment.IsAvailable ? "✓ Доступна" : "✗ Занята";
        }

        /// <summary>
        /// Метод расширения для фильтрации квартир по региону
        /// </summary>
        public static IEnumerable<Apartment> FilterByRegion(this IEnumerable<Apartment> apartments, string region)
        {
            return apartments.Where(a => a.Region.Equals(region, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Метод расширения для получения самых популярных квартир
        /// </summary>
        public static IEnumerable<Apartment> GetMostViewed(this IEnumerable<Apartment> apartments, int count)
        {
            return apartments.OrderByDescending(a => a.Views).Take(count);
        }

        /// <summary>
        /// Метод расширения для получения квартир в ценовом диапазоне
        /// </summary>
        public static IEnumerable<Apartment> InPriceRange(this IEnumerable<Apartment> apartments, decimal minPrice, decimal maxPrice)
        {
            return apartments.Where(a => a.PricePerDay >= minPrice && a.PricePerDay <= maxPrice);
        }

        /// <summary>
        /// Метод расширения для форматирования строки с заглавной буквы
        /// </summary>
        public static string Capitalize(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;
            
            return char.ToUpper(str[0]) + str.Substring(1).ToLower();
        }
    }
}
