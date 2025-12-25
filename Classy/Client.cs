using System;
using System.Linq;

namespace Pstman
{
    public class Client : Person
    {
        private string address;
        private string phone;

        public string Address
        {
            get => address;
            set
            {
                address = value;
                OnPropertyChanged(nameof(Address));
            }
        }

        public string Phone
        {
            get => phone;
            set
            {
                phone = value;
                OnPropertyChanged(nameof(Phone));
            }
        }

       
        public override string FullName => $"{LastName} {FirstName} {MiddleName} (клиент)";

        // Конструктор с параметрами
        public Client(int id, string lastName, string firstName, string middleName, string address, string phone)
            : base(id, lastName, firstName, middleName)
        {
            Address = address;
            Phone = phone;
        }

        // Конструктор копирования
        public Client(Client other) : base(other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            Address = other.Address;
            Phone = other.Phone;
        }

        // Реализация абстрактного метода Validate
        public override void Validate()
        {
            if (string.IsNullOrWhiteSpace(LastName))
                throw new ArgumentException("Фамилия обязательна");
            if (string.IsNullOrWhiteSpace(FirstName))
                throw new ArgumentException("Имя обязательно");
            if (string.IsNullOrWhiteSpace(Address))
                throw new ArgumentException("Адрес обязателен");
            if (!IsValidPhone(Phone))
                throw new ArgumentException("Неверный формат телефона");
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;
            string digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
            return digitsOnly.Length >= 10;
        }

        public override string ToString()
        {
            return $"{FullName} - {Address} - {Phone}";
        }

        public override string GetShortInfo()
        {
            return $"{base.GetShortInfo()} - {Phone}";
        }
    }
}
