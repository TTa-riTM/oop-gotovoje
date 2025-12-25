using System;
using System.ComponentModel;

namespace Pstman
{
    public class Publication
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public int Periodicity { get; set; }
        public decimal Price { get; set; }
        public int InStock { get; set; }

        [Browsable(false)]

        public string FullInfo => $"{Title} ({Type}) - {Price:C} (в наличии: {InStock})";

        public Publication() { }

        public Publication(int id, string title, string type, int periodicity, decimal price, int inStock = 0)
        {
            Id = id;
            Title = title;
            Type = type;
            Periodicity = periodicity;
            Price = price;
            InStock = inStock;
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Title))
                throw new ArgumentException("Название обязательно");
            if (string.IsNullOrWhiteSpace(Type))
                throw new ArgumentException("Тип обязателен");
            if (Periodicity <= 0)
                throw new ArgumentException("Периодичность должна быть больше 0");
            if (Price <= 0)
                throw new ArgumentException("Цена должна быть больше 0");
            if (InStock < 0)
                throw new ArgumentException("Количество не может быть отрицательным");
        }
    }
}