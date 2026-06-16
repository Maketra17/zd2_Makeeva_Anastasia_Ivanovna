using System;
using System.Collections.Generic;
using System.IO;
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

namespace zd2_Makeeva_Anastasia_Ivanovna
{
    public partial class MainWindow : Window
    {
        private PhoneBook phoneBook = new PhoneBook();
        private string file = @"C:\Users\Пользователь\Desktop\2Yp_m\zd2_Makeeva_Anastasia_Ivanovna\zd2_Makeeva_Anastasia_Ivanovna\bin\Debug\contacts.csv";

        public MainWindow()
        {
            InitializeComponent();
            ShowDefaultPanel();
            UpdateContactList();
            if (File.Exists(file))
            {
                PhoneBookLoader.Load(phoneBook, file);
            }
        }

        //закрытие и открытие понелей
        private void ShowDefaultPanel()
        {
            DefaultPanel.Visibility = Visibility.Visible;
            AddPanel.Visibility = Visibility.Collapsed;
            SearchPanel.Visibility = Visibility.Collapsed;
            DeletePanel.Visibility = Visibility.Collapsed;
        }

        private void ShowAddPanel()
        {
            DefaultPanel.Visibility = Visibility.Collapsed;
            AddPanel.Visibility = Visibility.Visible;
            SearchPanel.Visibility = Visibility.Collapsed;
            DeletePanel.Visibility = Visibility.Collapsed;
            AddResultText.Text = "";
            NameTextBox.Clear();
            PhoneTextBox.Clear();
        }

        private void ShowSearchPanel()
        {
            DefaultPanel.Visibility = Visibility.Collapsed;
            AddPanel.Visibility = Visibility.Collapsed;
            SearchPanel.Visibility = Visibility.Visible;
            DeletePanel.Visibility = Visibility.Collapsed;
            SearchResultText.Text = "";
            SearchTextBox.Clear();
            ResultListBox.ItemsSource = null;
        }

        private void ShowDeletePanel()
        {
            DefaultPanel.Visibility = Visibility.Collapsed;
            AddPanel.Visibility = Visibility.Collapsed;
            SearchPanel.Visibility = Visibility.Collapsed;
            DeletePanel.Visibility = Visibility.Visible;
            DeleteResultText.Text = "";
            DeleteTextBox.Clear();
        }

        //ОБНОВЛЕНИЕ СПИСКА-----------------------------------------------------------
        private void UpdateContactList()
        {
            List<Contact> contacts = phoneBook.AllContacts();
            ContactsListBox.ItemsSource = contacts;
            CountText.Text = $"Всего: {contacts.Count}";
            StatusText.Text = $"Контактов: {contacts.Count}";
        }

        //МЕНЮ-----------------------------------------------------------------------

        private void SaveToFile_Click(object sender, RoutedEventArgs e)
        {
            PhoneBookLoader.Save(phoneBook, file);
            StatusText.Text = $"Сохранено в: {file}";
            MessageBox.Show($"Контакты сохранены в файл");
        }

        private void LoadFromFile_Click(object sender, RoutedEventArgs e)
        {
            PhoneBookLoader.Load(phoneBook, file);
            UpdateContactList();
            StatusText.Text = $"Загружено из: {file}";
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void ShowAddPanel_Click(object sender, RoutedEventArgs e)
        {
            ShowAddPanel();
            StatusText.Text = "Режим: добавление контакта";
        }

        private void ShowSearchPanel_Click(object sender, RoutedEventArgs e)
        {
            ShowSearchPanel();
            StatusText.Text = "Режим: поиск контакта";
        }

        private void ShowDeletePanel_Click(object sender, RoutedEventArgs e)
        {
            ShowDeletePanel();
            StatusText.Text = "Режим: удаление контакта";
        }

        private void ShowAllContacts_Click(object sender, RoutedEventArgs e)
        {
            ShowDefaultPanel();
            UpdateContactList();
            StatusText.Text = "Показаны все контакты";
        }

        //ДОБАВЛЕНИЕ------------------------------------------------------------------------------
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();

            // ПРОВЕРКА ТЕЛЕФОНА
            if (string.IsNullOrEmpty(phone))
            {
                AddResultText.Text = "Ошибка: введите телефон!";
                AddResultText.Foreground = Brushes.Red;
                return;
            }
            string cleanPhone = phone.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");//отчистка от лишн сиволов

            //проверка на буквы
            bool isDigits = true;
            foreach (char c in cleanPhone)
            {
                if (!char.IsDigit(c))
                {
                    isDigits = false;
                    break;
                }
            }

            if (!isDigits)
            {
                AddResultText.Text = "Ошибка: телефон должен содержать только цифры, скобки и тире!";
                AddResultText.Foreground = Brushes.Red;
                return;
            }

            
            if (cleanPhone.Length != 10)//ПРОВЕРЯЕМ, ЧТО 10 ЦИФР
            {
                AddResultText.Text = "Ошибка: телефон должен содержать 10 цифр!\nПример: 9327979493 или (932)797-94-93";
                AddResultText.Foreground = Brushes.Red;
                return;
            }

            //выбор перегрузки
            if (string.IsNullOrEmpty(name))
            {
                //имя пустое - вызываем перегрузку с телефоном
                phoneBook.AddingNumbers(phone);
                AddResultText.Text = $"Контакт с номером '{phone}' добавлен без имени!";
                AddResultText.Foreground = Brushes.Green;
            }
            else
            {
                //имя есть - вызываем перегрузку с именем и телефоном
                phoneBook.AddingNumbers(name, phone);
                AddResultText.Text = $"Контакт '{name}' добавлен!";
                AddResultText.Foreground = Brushes.Green;
            }

            NameTextBox.Clear();
            PhoneTextBox.Clear();
            UpdateContactList();
        }
        //ПОИСК-------------------------------------------------------------------------------
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = SearchTextBox.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                SearchResultText.Text = "Ошибка: введите имя!";
                SearchResultText.Foreground = Brushes.Red;
                return;
            }

            List<Contact> results = phoneBook.PouskContactsName(searchText);
            ResultListBox.ItemsSource = results;

            if (results.Count == 0)
            {
                SearchResultText.Text = "Контакты не найдены";
                SearchResultText.Foreground = Brushes.Red;
            }
            else
            {
                SearchResultText.Text = $"Найдено: {results.Count}";
                SearchResultText.Foreground = Brushes.Green;
            }
        }

        //УДАЛЕНИЕ--------------------------------------------------------------
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            
            Contact selectedContact = ContactsListBox.SelectedItem as Contact;//проверяем, выделен ли контакт в списке

            if (selectedContact != null)
            {
                //вызываем перегрузку с Contact
                bool deleted = phoneBook.DeleteContact(selectedContact);

                if (deleted)
                {
                    DeleteResultText.Text = $"Контакт '{selectedContact.Name}' удален!";
                    DeleteResultText.Foreground = Brushes.Green;
                    DeleteTextBox.Clear();
                    UpdateContactList();
                }
                return;
            }

            
            string name = DeleteTextBox.Text.Trim();//контакт не выделен значит удаляем по имени из поля

            if (string.IsNullOrEmpty(name))
            {
                DeleteResultText.Text = "Ошибка: выберите контакт из списка или введите имя!";
                DeleteResultText.Foreground = Brushes.Red;
                return;
            }
            bool deletedByName = phoneBook.DeleteContact(name);

            if (deletedByName)
            {
                DeleteResultText.Text = $"Контакт '{name}' удален!";
                DeleteResultText.Foreground = Brushes.Green;
                DeleteTextBox.Clear();
                UpdateContactList();
            }
            else
            {
                DeleteResultText.Text = $"Контакт '{name}' не найден!";
                DeleteResultText.Foreground = Brushes.Red;
            }
        }
    }
}