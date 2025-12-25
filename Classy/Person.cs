using System;
using System.ComponentModel;

namespace Pstman
{
    public abstract class Person : INotifyPropertyChanged
    {
        private int id;
        private string lastName;
        private string firstName;
        private string middleName;

        public int Id
        {
            get => id;
            set
            {
                id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        public string LastName
        {
            get => lastName;
            set
            {
                lastName = value;
                OnPropertyChanged(nameof(LastName));
                OnPropertyChanged(nameof(FullName));
            }
        }

        public string FirstName
        {
            get => firstName;
            set
            {
                firstName = value;
                OnPropertyChanged(nameof(FirstName));
                OnPropertyChanged(nameof(FullName));
            }
        }

        public string MiddleName
        {
            get => middleName;
            set
            {
                middleName = value;
                OnPropertyChanged(nameof(MiddleName));
                OnPropertyChanged(nameof(FullName));
            }
        }

        // Виртуальное свойство 
        public virtual string FullName => $"{LastName} {FirstName} {MiddleName}";

        // Абстрактный метод для валидации
        public abstract void Validate();

        // Виртуальный метод
        public virtual string GetShortInfo()
        {
            return $"{LastName} {FirstName[0]}. {MiddleName[0]}.";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected Person(int id, string lastName, string firstName, string middleName)
        {
            Id = id;
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }

        protected Person(Person other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            Id = other.Id;
            LastName = other.LastName;
            FirstName = other.FirstName;
            MiddleName = other.MiddleName;
        }
    }
}
