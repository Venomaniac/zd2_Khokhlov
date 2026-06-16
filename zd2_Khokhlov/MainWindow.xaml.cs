using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace zd2_Khokhlov
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private PhoneBook phoneBook = new PhoneBook();
        private const string DefaultFileName = "contacts.csv";
        public MainWindow()
        {
            InitializeComponent();
            PhoneBookLoader.Load(phoneBook, DefaultFileName);
            RefreshList();
        }
        private void RefreshList(IEnumerable<Contact> contacts = null) // Обновление списка в интерфейсе
        {
            ContactsListBox.ItemsSource = null;
            var displayList = contacts ?? phoneBook.GetAllContacts();
            ContactsListBox.ItemsSource = displayList;
            CountTextBlock.Text = $"Всего: {displayList.Count()}";
            StatusTextBlock.Text = "Готово";
        }
        private string ShowInputDialog(string title, string prompt, string defaultValue = "") // Показывает диалог ввода для получения строки от пользователя
        {
            var dialog = new InputDialog(title, prompt, defaultValue);
            if (dialog.ShowDialog() == true)
                return dialog.Answer;
            return null;
        }
        private void Load_Click(object sender, RoutedEventArgs e) // Загрузка из CSV файла
        {
            var dialog = new OpenFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Выберите CSV файл"
            };
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    PhoneBookLoader.Load(phoneBook, dialog.FileName);
                    RefreshList();
                    StatusTextBlock.Text = $"Загружено из {System.IO.Path.GetFileName(dialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void Save_Click(object sender, RoutedEventArgs e) // Сохранение в CSV файл
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Сохранить как",
                FileName = DefaultFileName
            };
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    PhoneBookLoader.Save(phoneBook, dialog.FileName);
                    StatusTextBlock.Text = $"Сохранено в {System.IO.Path.GetFileName(dialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void Exit_Click(object sender, RoutedEventArgs e) // Выход из программы
        {
            Close();
        }
        private void ShowAll_Click(object sender, RoutedEventArgs e) // Показать все контакты
        {
            RefreshList();
        }
        private void Find_Click(object sender, RoutedEventArgs e) // Поиск по имени
        {
            string name = ShowInputDialog("Поиск", "Введите имя для поиска:");
            if (!string.IsNullOrWhiteSpace(name))
            {
                var result = phoneBook.FindByName(name);
                if (result.Any())
                {
                    RefreshList(result);
                    StatusTextBlock.Text = $"Найдено: {result.Count()}";
                }
                else
                {
                    MessageBox.Show("Контактов не найдено.", "Поиск", MessageBoxButton.OK, MessageBoxImage.Information);
                    RefreshList();
                }
            }
        }
        private void Add_Click(object sender, RoutedEventArgs e) // Добавление контакта
        {
            string name = ShowInputDialog("Добавление контакта", "Введите имя:");
            if (string.IsNullOrWhiteSpace(name))
                return;

            string phone = ShowInputDialog("Добавление контакта", "Введите номер телефона:");
            if (string.IsNullOrWhiteSpace(phone))
                return;
            try
            {
                phoneBook.Add(name, phone);
                RefreshList();
                StatusTextBlock.Text = $"Добавлен: {name}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void RemoveByObject_Click(object sender, RoutedEventArgs e) // Удаление выбранного контакта (по объекту)
        {
            if (ContactsListBox.SelectedItem is Contact selected)
            {
                if (MessageBox.Show($"Удалить контакт \"{selected.Name}\"?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    phoneBook.Remove(selected);
                    RefreshList();
                    StatusTextBlock.Text = $"Удалён: {selected.Name}";
                }
            }
            else
            {
                MessageBox.Show("Выберите контакт для удаления.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void RemoveByName_Click(object sender, RoutedEventArgs e) // Удаление всех контактов с указанным именем
        {
            string name = ShowInputDialog("Удаление по имени", "Введите имя для удаления (будут удалены все совпадения):");
            if (!string.IsNullOrWhiteSpace(name))
            {
                if (MessageBox.Show($"Удалить все контакты с именем \"{name}\"?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    int count = phoneBook.Remove(name);
                    RefreshList();
                    StatusTextBlock.Text = $"Удалено контактов: {count}";
                    if (count == 0)
                    {
                        MessageBox.Show("Контактов с таким именем не найдено.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }
        private void LoadTestData_Click(object sender, RoutedEventArgs e) // Загрузка тестовых контактов (встроенные данные)
        {
            try
            {
                if (phoneBook.GetAllContacts().Any())
                {
                    var result = MessageBox.Show("Очистить текущие контакты?", "Загрузка тестовых данных", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (result == MessageBoxResult.Yes)
                    {
                        var allContacts = phoneBook.GetAllContacts().ToList();
                        foreach (var contact in allContacts)
                            phoneBook.Remove(contact);
                    }
                }
                var testContacts = new List<Contact>
        {
            new Contact { Name = "Иван Петров", Phone = "+7 (912) 345-67-89" },
            new Contact { Name = "Анна Сидорова", Phone = "+7 (923) 456-78-90" },
            new Contact { Name = "Петр Иванов", Phone = "+7 (934) 567-89-01" },
            new Contact { Name = "Мария Козлова", Phone = "+7 (945) 678-90-12" },
            new Contact { Name = "Сергей Смирнов", Phone = "+7 (956) 789-01-23" },
            new Contact { Name = "Елена Попова", Phone = "+7 (967) 890-12-34" },
            new Contact { Name = "Алексей Соколов", Phone = "+7 (978) 901-23-45" },
            new Contact { Name = "Ольга Лебедева", Phone = "+7 (989) 012-34-56" },
            new Contact { Name = "Дмитрий Новиков", Phone = "+7 (990) 123-45-67" },
            new Contact { Name = "Татьяна Морозова", Phone = "+7 (901) 234-56-78" }
        };
                foreach (var contact in testContacts)
                    phoneBook.Add(contact);
                RefreshList();
                StatusTextBlock.Text = $"Загружены тестовые данные ({testContacts.Count} контактов)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тестовых данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
