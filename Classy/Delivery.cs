using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pstman
{
    public class Delivery
    {
        public int Id { get; set; }
        public int PublicationId { get; set; }
        public string PublicationTitle { get; set; }
        public string PublicationType { get; set; }
        public DateTime OrderDate { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }

            [Browsable(false)]
        public string FullInfo => $"{PublicationTitle} - {Quantity} шт. - {Status} ({OrderDate:dd.MM.yyyy})";

        public Delivery() { }

        public Delivery(int id, int publicationId, string publicationTitle, string publicationType,
                       DateTime orderDate, int quantity, string status)
        {
            Id = id;
            PublicationId = publicationId;
            PublicationTitle = publicationTitle;
            PublicationType = publicationType;
            OrderDate = orderDate;
            Quantity = quantity;
            Status = status;
        }

        public void Validate()
        {
            if (PublicationId <= 0)
                throw new ArgumentException("Выберите издание");
            if (OrderDate > DateTime.Now)
                throw new ArgumentException("Дата заказа не может быть в будущем");
            if (Quantity <= 0)
                throw new ArgumentException("Количество должно быть больше 0");
            if (string.IsNullOrWhiteSpace(Status))
                throw new ArgumentException("Выберите статус");

            if (Status != "Заказано" && Status != "Поступило")
                throw new ArgumentException("Статус должен быть 'Заказано' или 'Поступило'");
        }
    }
}