using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace zd2_Khokhlov
{
    public static class PhoneBookLoader
    {
        public static void Load(PhoneBook phoneBook, string fileName) // Загружает контакты из CSV-файла
        {
            if (phoneBook == null)
                throw new ArgumentNullException(nameof(phoneBook));
            if (!File.Exists(fileName))
                return;
            var lines = File.ReadAllLines(fileName);
            int invalidCount = 0;
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                var parts = line.Split(',');
                if (parts.Length >= 2)
                {
                    string name = parts[0];
                    string phone = parts[1];
                    if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(phone))
                    {
                        if (Contact.IsValidPhone(phone))
                        {
                            phoneBook.Add(name, phone);
                        }
                        else
                        {
                            invalidCount++;
                        }
                    }
                }
            }
            if (invalidCount > 0)
            {
                System.Windows.MessageBox.Show($"Загружено контактов: {phoneBook.GetAllContacts().Count()}\n" + $"Пропущено (неверный формат телефона): {invalidCount}", "Результат загрузки", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
            }
        }
        public static void Save(PhoneBook phoneBook, string fileName) // Сохраняет все контакты в CSV-файл
        {
            if (phoneBook == null)
                throw new ArgumentNullException(nameof(phoneBook));
            var lines = phoneBook.GetAllContacts().Select(c => $"{c.Name},{c.Phone}");
            File.WriteAllLines(fileName, lines);
        }
    }
}
