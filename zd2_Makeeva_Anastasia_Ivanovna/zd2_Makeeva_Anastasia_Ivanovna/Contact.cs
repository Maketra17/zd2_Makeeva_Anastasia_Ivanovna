using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_Makeeva_Anastasia_Ivanovna
{
    internal class Contact //класс для одного контакта. Содержит два свойства: имя контакта и телефон.
    {
        public string Name { get; set; }
        public string Phone { get; set; }
        public override string ToString()
        {
            return $"{Name} - {Phone}";
        }
    }
}
