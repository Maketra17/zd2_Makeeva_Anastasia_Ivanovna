using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_Makeeva_Anastasia_Ivanovna
{
    internal class PhoneBook //класс для телефонной книги. Содержит методы для поиска контактов,
                             //добавления контактов, удаления контактов, получения списка контактов и т. д.
    {
        private List<Contact> contacts = new List<Contact>();
        



        //ДОБАВЛЕНИЕ КОНТАКТОВ------------------------------------------------------------------------------
        public void AddingNumbers(Contact contact)//перегрузка добавления 1. через готовый объект Contact
        {
            if (contact == null) throw new ArgumentNullException(nameof(contact));
            contacts.Add(contact);
        }
        
        public void AddingNumbers(string name ,string phone)//перегрузка добавления 2. по номеру телефона и имени 
        {
            contacts.Add(new Contact { Name = name, Phone = phone });
        }
        public void AddingNumbers( string phone)//перегрузка добавления 3. по номеру телефона
        {
            contacts.Add(new Contact { Name = phone, Phone = phone });
        }




        //УДАЛЕНИЕ КОНТАКТОВ--------------------------------------------------------------------------------
        public bool DeleteContact(string name)//удаление контакта по имени перегрузка 1
        {
            var contact = contacts.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (contact != null)
            {
                contacts.Remove(contact);
                return true;
            }
            return false;
        }
        public bool DeleteContact(Contact contact)//удаление контакта по объекту Contact перегрузка 2
        {
            if (contact == null) return false;
            return contacts.Remove(contact);
        }





        //ПОИСК КОНТАКТОВ-------------------------------------------------------------------------------------------
        public List<Contact> PouskContactsName(string name)//поиск контакта по имени
        {
            if (string.IsNullOrEmpty(name)) return new List<Contact>();
            return contacts.Where(c => c.Name.ToLower().Contains(name.ToLower())).ToList();
        }

        public List<Contact> PouskContactsPhone(string phone)//поиск контакта по номеру телефона
        {
            if (string.IsNullOrEmpty(phone)) return new List<Contact>();
            return contacts.Where(c => c.Phone.Contains(phone)).ToList();
        }





        //ПОЛУЧЕНИЕ ВСЕХ КОНТАКТОВ--------------------------------------------------------------------------------------
        public List<Contact> AllContacts()
        {
            return contacts.ToList();
        }

        //КОЛЛИЧЕСТВО КОНТАКТОВ------------------------
        public int Count => contacts.Count;

        //ОЧИСТКА---------------------------------
        public void Clear()
        {
            contacts.Clear();
        }
    }
}