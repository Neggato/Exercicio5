using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio5
{
    internal class Room
    {
        public int Number { get; set; } /*Numero do quarto*/
        public string Name { get; set; } /*Nome do locatario*/
        public string Email { get; set; } /*Email do locatario*/
        public Room(int number, string name, string email) /*Construtor da classe Room*/
        {
            Number = number;
            Name = name;
            Email = email;
        }
    }
}
