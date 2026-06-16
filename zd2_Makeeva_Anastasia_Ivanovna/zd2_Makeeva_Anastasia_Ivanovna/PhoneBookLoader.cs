using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace zd2_Makeeva_Anastasia_Ivanovna
{
    static internal class PhoneBookLoader //статический класс
    {
        public static void Load(PhoneBook phoneBook, string fileName)//загразка из CSV в телефонную книгу
        {
            try
            {
                if (!File.Exists(fileName))// проверка на наличие файла
                {
                    return;
                }

                phoneBook.Clear();
                string[] lines = File.ReadAllLines(fileName);//читает контакты из файла

                foreach (string line in lines)
                {
                    string fixedLine = line.Replace('\t', ',');
                    fixedLine = line.Replace(';', ',');
                    string[] parts = fixedLine.Split(',');

                    if (parts.Length >= 2)
                    {
                        string name = parts[0].Trim();
                        string phone = parts[1].Trim();
                        phoneBook.AddingNumbers(name, phone);// добавляем контакт в телефонную книгу
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static void Save(PhoneBook phoneBook, string fileName)//все контакты из телефонной книги в файл
        {
            try
            {
                List<Contact> contacts = phoneBook.AllContacts();
                List<string> lines = new List<string>();//список строк,нужный чтобы загрузить потом все в файл

                foreach (Contact contact in contacts)
                {
                    lines.Add($"{contact.Name},{contact.Phone}");
                }

                File.WriteAllLines(fileName, lines); //записывает все строки из списка в файл
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}