using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_text_Giniyatullina
{
    //статический класс для работы с файлами CSV
    internal class PhoneBookLoader
    {
        //сохраняет телефонную книгу в CSV-файл
        public static void Save(PhoneBook phoneBook, string fileName)
        {
            if (phoneBook == null) throw new ArgumentNullException("phoneBook");
            if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("fileName");

            var allContacts = phoneBook.GetAllContacts();
            var lines = allContacts.Select(c => $"{c.Name};{c.Phone}").ToArray();//(LINQ)
            File.WriteAllLines(fileName, lines);
        }

        //загружает телефонную книгу из CSV-файла
        public static void Load(PhoneBook phoneBook, string fileName)
        {
            if (phoneBook == null) throw new ArgumentNullException("phoneBook");
            if (!File.Exists(fileName)) throw new FileNotFoundException("Файл не найден", fileName);

            var lines = File.ReadAllLines(fileName);
            phoneBook.Clear();
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(';');
                if (parts.Length >= 2)
                {
                    phoneBook.AddContact(parts[0].Trim(), parts[1].Trim());
                }
            }
        }
    }
}
