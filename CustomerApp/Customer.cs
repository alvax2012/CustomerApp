using System;

namespace CustomerApp
{
    [Serializable]
    public class Customer
    {
        public string LastName { get; set; }       // Фамилия
        public string FirstName { get; set; }      // Имя
        public string MiddleName { get; set; }     // Отчество
        public string Address { get; set; }        // Адрес
        public string CardNumber { get; set; }     // Номер кредитной карты
        public string BankAccount { get; set; }    // Номер банковского счета

        public Customer()
        {
            LastName = "";
            FirstName = "";
            MiddleName = "";
            Address = "";
            CardNumber = "";
            BankAccount = "";
        }

        public Customer(string lastName, string firstName, string middleName,
                        string address, string cardNumber, string bankAccount)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
            Address = address;
            CardNumber = cardNumber;
            BankAccount = bankAccount;
        }

        // Полное имя (ФИО)
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        public override string ToString()
        {
            return $"{FullName} | Адрес: {Address} | Карта: {CardNumber} | Счёт: {BankAccount}";
        }
    }
}