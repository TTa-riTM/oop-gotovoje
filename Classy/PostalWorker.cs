using System;
using System.Collections.Generic;

namespace Pstman
{
    public class PostalWorker : Person
    {
        private DateTime employmentDate;
        private List<Client> assignedClients;

        public DateTime EmploymentDate
        {
            get => employmentDate;
            set
            {
                employmentDate = value;
                OnPropertyChanged(nameof(EmploymentDate));
                OnPropertyChanged(nameof(ExperienceYears));
            }
        }

        public int ExperienceYears
        {
            get
            {
                var today = DateTime.Today;
                int years = today.Year - employmentDate.Year;
                if (employmentDate.Date > today.AddYears(-years)) years--;
                return years;
            }
        }

        public List<Client> AssignedClients
        {
            get => assignedClients;
            set
            {
                assignedClients = value;
                OnPropertyChanged(nameof(AssignedClients));
            }
        }

        public override string FullName => $"{LastName} {FirstName} {MiddleName} (почтальон)";


        public PostalWorker(int id, string lastName, string firstName, string middleName, DateTime employmentDate)
            : base(id, lastName, firstName, middleName)
        {
            EmploymentDate = employmentDate;
            AssignedClients = new List<Client>();
        }


        public PostalWorker(PostalWorker other) : base(other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            EmploymentDate = other.EmploymentDate;
            AssignedClients = new List<Client>(other.AssignedClients);
        }


        public override void Validate()
        {
            if (string.IsNullOrWhiteSpace(LastName))
                throw new ArgumentException("Фамилия обязательна");
            if (string.IsNullOrWhiteSpace(FirstName))
                throw new ArgumentException("Имя обязательно");
            if (EmploymentDate > DateTime.Now)
                throw new ArgumentException("Дата приема не может быть в будущем");
        }

        public virtual void AddClient(Client client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            if (!AssignedClients.Contains(client))
            {
                AssignedClients.Add(client);
                OnPropertyChanged(nameof(AssignedClients));
            }
        }


        public virtual bool RemoveClient(Client client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            bool removed = AssignedClients.Remove(client);
            if (removed)
            {
                OnPropertyChanged(nameof(AssignedClients));
            }
            return removed;
        }


        public override string ToString()
        {
            return $"{FullName} - стаж: {ExperienceYears} лет";
        }


        public override string GetShortInfo()
        {
            return $"{base.GetShortInfo()} - стаж: {ExperienceYears} лет";
        }


        public static string FormatForReport(PostalWorker worker)
        {
            return $"Почтальон: {worker.FullName}\n" +
                   $"Дата приема: {worker.EmploymentDate:dd.MM.yyyy}\n" +
                   $"Стаж работы: {worker.ExperienceYears} лет\n" +
                   $"Количество клиентов: {worker.AssignedClients.Count}";
        }
    }
}
