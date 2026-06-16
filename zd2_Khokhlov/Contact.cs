using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace zd2_Khokhlov
{
    public class Contact
    {
        private string _phone;
        public string Name { get; set; }
        public string Phone
        {
            get => _phone;
            set
            {
                if (!IsValidPhone(value))
                    throw new ArgumentException("Номер телефона содержит недопустимые символы. Разрешены только цифры, пробелы, скобки, дефисы и знак +.");

                _phone = value;
            }
        }
        public static bool IsValidPhone(string phone) // Проверяет, является ли номер телефона валидным
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;
            return Regex.IsMatch(phone, @"^[\d\s\(\)\+\-]+$");
        }
        public override string ToString() // Переопределение ToString для отображения в ListBox
        {
            return $"{Name} - {Phone}";
        }
    }
}
