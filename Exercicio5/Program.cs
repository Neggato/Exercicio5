using System;
using System.Globalization;

namespace Exercicio5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many rooms will be rented?");

            int n =  int.Parse(Console.ReadLine()); /* Lê o número de quartos a serem alugados */

            Room[] quartos = new Room[10]; /* Cria um array para armazenar os quartos */

            if (n < 0 || n > 9) /* Verifica se o número de quartos é válido */
            {
                Console.WriteLine("Número inválido de quartos. Deve ser entre 0 e 9.");
                return;
            }

            for (int i = 1; i <= n; i++) /* Loop para ler os dados dos quartos alugados */
            {
                Console.WriteLine($"Rent #{i}:");
                Console.Write("Name: ");
                string name = Console.ReadLine(); /* Lê o nome do locatário */
                Console.Write("Email: ");
                string email = Console.ReadLine(); /* Lê o email do locatário */
                Console.Write("Room number: ");
                int number = int.Parse(Console.ReadLine()); /* Lê o número do quarto */
                if (number < 0 || number > 9) /* Verifica se o número do quarto é válido */
                {
                    Console.WriteLine("Número de quarto inválido. Deve ser entre 0 e 9.");
                    i--; /* Decrementa i para repetir a iteração atual */
                    continue;
                }
                if (quartos[number] != null) /* Verifica se o quarto já está alugado */
                {
                    Console.WriteLine("Quarto já está alugado. Escolha outro quarto.");
                    i--; /* Decrementa i para repetir a iteração atual */
                    continue;
                }
                quartos[number] = new Room(number, name, email); /* Cria um novo objeto Room e armazena no array */
            }
        }
    }
}
