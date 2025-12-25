using System;

namespace Pstman
{
    public class Subscription
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int PublicationId { get; set; }
        public int WorkerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


        public string ClientName { get; set; }
        public string PublicationTitle { get; set; }
        public string WorkerName { get; set; }

        public bool IsActive => DateTime.Now >= StartDate && DateTime.Now <= EndDate;

        public Subscription() { }

        public Subscription(int id, int clientId, int publicationId, int workerId,
                           DateTime startDate, DateTime endDate)
        {
            Id = id;
            ClientId = clientId;
            PublicationId = publicationId;
            WorkerId = workerId;
            StartDate = startDate;
            EndDate = endDate;
        }

        public void Validate()
        {
            if (ClientId <= 0)
                throw new ArgumentException("Выберите клиента");
            if (PublicationId <= 0)
                throw new ArgumentException("Выберите издание");
            if (WorkerId <= 0)
                throw new ArgumentException("Выберите почтальона");
            if (StartDate >= EndDate)
                throw new ArgumentException("Дата окончания должна быть позже даты начала");
            if (EndDate < DateTime.Now)
                throw new ArgumentException("Дата окончания не может быть в прошлом");
        }
    }
}