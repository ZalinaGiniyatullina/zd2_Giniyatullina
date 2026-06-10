using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_text_Giniyatullina
{
    //класс для одного контакта
    internal class Contact
    {
        public string Name { get; set; }//имя контакта
        public string Phone { get; set; }//телефон

        //для отображения в ListBox
        public override string ToString()
        {
            return $"{Name} - {Phone}";
        }
    }
}
