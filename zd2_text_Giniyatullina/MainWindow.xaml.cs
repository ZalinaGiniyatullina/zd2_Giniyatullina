using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace zd2_text_Giniyatullina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //телефонная книга
        private PhoneBook phoneBook = new PhoneBook();

        public MainWindow()
        {
            InitializeComponent();
            try
            {
                if (File.Exists("contacts (1).csv"))
                {
                    PhoneBookLoader.Load(phoneBook, "contacts (1).csv");
                }
                else if (File.Exists("contacts.csv"))
                {
                    PhoneBookLoader.Load(phoneBook, "contacts.csv");
                }
            }
            catch (Exception ex)
            {
            }
            ShowAllContacts();
            
        }

        //проверка имени (не пустое и не больше 100 символов)
        private bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.Length <= 100;
        }

        //проверка телефона (только цифры, +, -, пробелы, скобки)
        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;

            //удаляем все пробелы, тире, скобки
            string cleaned = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            // Разрешённые форматы:
            // 1. Только цифры (11 цифр): 89564322768
            // 2. С +7 в начале: +795432896445
            // 3. Очищенный номер после удаления пробелов/тире/скобок должен быть корректным

            Regex regex = new Regex(@"^\+?[0-9]+$");

            if (!regex.IsMatch(cleaned))
            {
                return false;
            }

            //проверка длины номера
            if (cleaned.Length < 10 || cleaned.Length > 15)
            {
                return false;
            }

            return true;
        }

        //показать все контакты в списке
        private void ShowAllContacts()
        {
            var allContacts = phoneBook.GetAllContacts();
            contactsListBox.Items.Clear();

            foreach (var contact in allContacts)
            {
                contactsListBox.Items.Add(contact);
            }

        }

        //очистить поля ввода
        private void ClearInputs()
        {
            nameTextBox.Text = "";
            phoneTextBox.Text = "";
        }

        //диалог для удаление по имени и фамилии
        private string ShowInputDialog(string title, string prompt)
        {
            Window dialog = new Window();
            dialog.Title = title;
            dialog.Width = 400;
            dialog.Height = 150;
            dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            dialog.Owner = this;
            dialog.ResizeMode = ResizeMode.NoResize;

            StackPanel panel = new StackPanel();
            panel.Margin = new Thickness(10);

            TextBlock promptText = new TextBlock();
            promptText.Text = prompt;
            promptText.Margin = new Thickness(0, 0, 0, 10);
            panel.Children.Add(promptText);

            TextBox inputBox = new TextBox();
            inputBox.Margin = new Thickness(0, 0, 0, 10);
            panel.Children.Add(inputBox);

            Button okButton = new Button();
            okButton.Content = "OK";
            okButton.Width = 80;
            okButton.Margin = new Thickness(0, 0, 10, 0);
            okButton.Click += (s, e) => { dialog.DialogResult = true; dialog.Close(); };

            Button cancelButton = new Button();
            cancelButton.Content = "Отмена";
            cancelButton.Width = 80;
            cancelButton.Click += (s, e) => { dialog.DialogResult = false; dialog.Close(); };

            StackPanel buttonPanel = new StackPanel();
            buttonPanel.Orientation = Orientation.Horizontal;
            buttonPanel.HorizontalAlignment = HorizontalAlignment.Right;
            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            panel.Children.Add(buttonPanel);

            dialog.Content = panel;

            if (dialog.ShowDialog() == true)
                return inputBox.Text;
            else
                return null;
        }


        //добавление контакта
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string name = nameTextBox.Text;
            string phone = phoneTextBox.Text;

            if (!IsValidName(name))
            {
                MessageBox.Show("Введите имя (не более 100 символов)", "Ошибка", MessageBoxButton.OK);
                nameTextBox.Focus();
                return;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show("Телефон может содержать только цифры, +, -, пробелы и скобки (длина 10 - 15)", "Ошибка", MessageBoxButton.OK);
                phoneTextBox.Focus();
                return;
            }

            Contact newContact = new Contact { Name = name, Phone = phone };
            bool added = phoneBook.AddContact(newContact);

            if (added)
            {
                ShowAllContacts();
                ClearInputs();
                MessageBox.Show($"Контакт '{name}' добавлен", "Успех");
            }
            else
            {
                MessageBox.Show($"Номер телефона '{phone}' уже существует в телефонной книге", "Ошибка", MessageBoxButton.OK);
                phoneTextBox.Focus();
            }
        }

        //добавление контакта (перегрузка)
        private void AddOverloadButton_Click(object sender, RoutedEventArgs e)
        {
            string name = nameTextBox.Text;
            string phone = phoneTextBox.Text;

            if (!IsValidName(name))
            {
                MessageBox.Show("Введите имя (не более 100 символов)", "Ошибка", MessageBoxButton.OK);
                nameTextBox.Focus();
                return;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show("Телефон может содержать только цифры, +, -, пробелы и скобки", "Ошибка", MessageBoxButton.OK);
                phoneTextBox.Focus();
                return;
            }

            bool added = phoneBook.AddContact(name, phone);

            if (added)
            {
                ShowAllContacts();
                ClearInputs();
                MessageBox.Show($"Контакт '{name}' добавлен (перегрузка)", "Успех", MessageBoxButton.OK);
            }
            else
            {
                MessageBox.Show($"Номер телефона '{phone}' уже существует в телефонной книге", "Ошибка", MessageBoxButton.OK);
                phoneTextBox.Focus();
                phoneTextBox.SelectAll();
            }
        }


        //поиск по имени/фамилии 
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = searchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Введите имя для поиска", "Поиск", MessageBoxButton.OK);
                searchTextBox.Focus();
                return;
            }

            //ищем контакты
            var foundContacts = phoneBook.FindContactsByName(searchText);

            contactsListBox.Items.Clear();
            foreach (var contact in foundContacts)
            {
                contactsListBox.Items.Add(contact);
            }

            if (foundContacts.Count == 0)
            {
                MessageBox.Show("Контакты не найдены", "Результат", MessageBoxButton.OK);
            }
            else
            {
                MessageBox.Show($"Найдено контактов: {foundContacts.Count}", "Результат", MessageBoxButton.OK);
            }
        }

        //показать все контакты (сброс поиска)
        private void ShowAllButton_Click(object sender, RoutedEventArgs e)
        {
            ShowAllContacts();
            searchTextBox.Text = "";
        }


        //удаление выбранного контакта
        private void RemoveSelected_Click(object sender, RoutedEventArgs e)
        {
            if (contactsListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите контакт для удаления", "Ошибка", MessageBoxButton.OK);
                return;
            }

            //получаем выбранный контакт
            Contact selectedContact = (Contact)contactsListBox.SelectedItem;

            phoneBook.RemoveContact(selectedContact);

            ShowAllContacts();

            MessageBox.Show("Контакт удалён", "Успех", MessageBoxButton.OK);
        }

        //удаление по имени (перегрузка)
        private void RemoveByName_Click(object sender, RoutedEventArgs e)
        {
            string name = ShowInputDialog("Удаление по имени", "Введите имя контакта для удаления:");

            if (string.IsNullOrWhiteSpace(name))
                return;

            bool deleted = phoneBook.RemoveContact(name);

            if (deleted)
            {
                ShowAllContacts();
                MessageBox.Show("Контакт удалён", "Успех", MessageBoxButton.OK);
            }
            else
            {
                MessageBox.Show("Контакт не найден", "Ошибка", MessageBoxButton.OK);
            }
        }


        //сохранение в файл
        private void SaveFile_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            dialog.DefaultExt = ".csv";
            dialog.Title = "Сохранить телефонную книгу";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    PhoneBookLoader.Save(phoneBook, dialog.FileName);
                    MessageBox.Show("Телефонная книга сохранена", "Успех", MessageBoxButton.OK);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK);
                }
            }
        }

        //загрузка из файла
        private void LoadFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            dialog.Title = "Загрузить телефонную книгу";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    PhoneBookLoader.Load(phoneBook, dialog.FileName);
                    ShowAllContacts();
                    searchTextBox.Text = "";
                    MessageBox.Show($"Загружено {phoneBook.Count} контактов", "Успех", MessageBoxButton.OK);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK);
                }
            }
        }


        //показать все контакты (из меню)
        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            ShowAllContacts();
            searchTextBox.Text = "";
            MessageBox.Show($"Всего контактов: {phoneBook.Count}", "Информация", MessageBoxButton.OK);
        }

        //выход из программы
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
