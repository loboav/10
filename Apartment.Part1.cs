using System;

namespace ApartmentRental
{
    /// <summary>
    /// Partial класс квартиры - часть 1 (поля и свойства)
    /// </summary>
    public partial class Apartment : RealEstateBase
    {
        // Защищенные поля
        protected int rooms;
        protected double area;
        protected int floor;
        protected int views;

        // Константа
        public const int MAX_FLOOR = 30;
        
        // Read-only поле
        public readonly DateTime CreatedDate;

        // Статическое поле для подсчета общего количества квартир
        private static int totalApartments = 0;

        // Свойства с get/set
        public int Rooms
        {
            get { return rooms; }
            set 
            { 
                if (value > 0 && value <= 10)
                    rooms = value;
                else
                    throw new ArgumentException("Количество комнат должно быть от 1 до 10");
            }
        }

        public double Area
        {
            get { return area; }
            set 
            { 
                if (value > 0)
                    area = value;
                else
                    throw new ArgumentException("Площадь должна быть положительным числом");
            }
        }

        public int Floor
        {
            get { return floor; }
            set 
            { 
                if (value > 0 && value <= MAX_FLOOR)
                    floor = value;
                else
                    throw new ArgumentException($"Этаж должен быть от 1 до {MAX_FLOOR}");
            }
        }

        public int Views
        {
            get { return views; }
            set 
            { 
                if (value >= 0)
                    views = value;
                else
                    throw new ArgumentException("Количество просмотров не может быть отрицательным");
            }
        }

        // Автосвойство
        public string OwnerContact { get; set; }

        // Конструктор
        public Apartment()
        {
            CreatedDate = DateTime.Now;
            totalApartments++;
            OwnerContact = string.Empty;
        }

        // Статический метод для получения общего количества квартир
        public static int GetTotalApartments()
        {
            return totalApartments;
        }
    }
}
