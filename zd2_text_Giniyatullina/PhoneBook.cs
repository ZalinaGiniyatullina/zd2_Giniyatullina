using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_text_Giniyatullina
{
    //класс для телефонной книги
    internal class PhoneBook
    {
        //коллекция контактов
        private List<Contact> contacts = new List<Contact>();

        //добавление контакта
        public bool AddContact(Contact contact)
        {
            if (contact == null) return false;
            if (IsReal(contact.Phone))
            {
                return false;//номер уже существует
            }
            contacts.Add(contact);
            return true;
        }

        //добавление контакта (перегрузка)
        public bool AddContact(string name, string phone)
        {
            if (IsReal(phone))
            {
                return false; //номер уже существует
            }
            Contact newContact = new Contact { Name = name, Phone = phone };
            contacts.Add(newContact);
            return true;
        }

        //удаление контакта
        public bool RemoveContact(Contact contact)
        {
            if (contact == null) return false;
            return contacts.Remove(contact);
        }

        //удаления контакта (перегрузка)
        public bool RemoveContact(string name)
        {
            //находим все контакты с таким именем (LINQ)
            var found = contacts.Where(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).ToList();
            if (found.Count == 0) return false;
            //удаляем первый найденный
            return contacts.Remove(found.First());
        }

        //поиск контактов по имени (без регистра) (LINQ)
        public List<Contact> FindContactsByName(string namePart)
        {
            return contacts.Where(c => c.Name.IndexOf(namePart, StringComparison.OrdinalIgnoreCase) >= 0)
                           .ToList();
        }

        //получение всех контактов (LINQ)
        public List<Contact> GetAllContacts()
        {
            return contacts.OrderBy(c => c.Name).ToList();
        }

        //проверка существования номера телефона (LING)
        public bool IsReal(string phone)
        {
            return contacts.Any(c => c.Phone == phone);
        }

        //очищает всю телефонную книгу
        public void Clear()
        {
            contacts.Clear();
        }

        //количество контактов
        public int Count
        {
            get
            {
                return contacts.Count;
            }
        }
    }
}
