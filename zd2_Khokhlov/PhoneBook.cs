using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_Khokhlov
{
    public class PhoneBook
    {
        private List<Contact> contacts = new List<Contact>();
        public IReadOnlyList<Contact> GetAllContacts() => contacts.AsReadOnly();
        public void Add(Contact contact) // Добавление контакта
        {
            if (contact == null)
                throw new ArgumentNullException(nameof(contact));
            if (!Contact.IsValidPhone(contact.Phone))
                throw new ArgumentException("Номер телефона содержит недопустимые символы. Разрешены только цифры, пробелы, скобки, дефисы и знак +.");
            contacts.Add(contact);
        }
        public void Add(string name, string phone) //Перегрузка: добавление по имени и телефону
        {
            if (!Contact.IsValidPhone(phone))
                throw new ArgumentException("Номер телефона содержит недопустимые символы. Разрешены только цифры, пробелы, скобки, дефисы и знак +.");
            Add(new Contact { Name = name, Phone = phone });
        }
        public bool Remove(Contact contact) // Удаление контакта по объекту
        {
            return contacts.Remove(contact);
        }
        public int Remove(string name) //Перегрузка: удаление по имени (удаляет все совпадения)
        {
            var toRemove = contacts.Where(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).ToList();
            int count = toRemove.Count;
            foreach (var c in toRemove)
                contacts.Remove(c);
            return count;
        }
        public IEnumerable<Contact> FindByName(string name) //Поиск контактов по имени
        {
            return contacts.Where(c => c.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
        }
        public bool ContainsName(string name) // Проверка, существует ли контакт с таким именем
        {
            return contacts.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
