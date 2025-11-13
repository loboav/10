using System;

namespace ApartmentRental
{
    /// <summary>
    /// Базовый класс для объектов недвижимости
    /// </summary>
    public class RealEstateBase
    {
        public int Id { get; set; }
        public string Region { get; set; }
        public string Address { get; set; }
        public decimal PricePerDay { get; set; }
        public string Description { get; set; }
        public bool IsAvailable { get; set; }

        public RealEstateBase()
        {
            Region = string.Empty;
            Address = string.Empty;
            Description = string.Empty;
            IsAvailable = true;
        }

        /// <summary>
        /// Виртуальный метод для отображения информации
        /// </summary>
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Регион: {Region}");
            Console.WriteLine($"Адрес: {Address}");
            Console.WriteLine($"Цена за сутки: {PricePerDay} BYN");
            Console.WriteLine($"Описание: {Description}");
            Console.WriteLine($"Доступность: {(IsAvailable ? "Доступна" : "Занята")}");
        }

        /// <summary>
        /// Виртуальный метод для расчета стоимости аренды
        /// </summary>
        public virtual decimal CalculateRentalCost(int days)
        {
            if (days <= 0)
                throw new ArgumentException("Количество дней должно быть положительным числом");
            
            return PricePerDay * days;
        }

        /// <summary>
        /// Метод для изменения статуса доступности
        /// </summary>
        public void ToggleAvailability()
        {
            IsAvailable = !IsAvailable;
        }
    }
}
