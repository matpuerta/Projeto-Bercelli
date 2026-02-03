using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string mensagem = "\nHello World\n";
            string outraMensagem = "Olá Mundo Maravilhoso!\n";

            Random rnd = new Random();
            int opcao = rnd.Next(3);

            if (opcao == 1)
            {

                Console.WriteLine("Opção 1 => " + mensagem);
            }
            else
            {
                Console.WriteLine("Opção 2 => ", outraMensagem);
            }
            Console.WriteLine("\nPressione qualquer tecla para sair\n");
            Console.ReadKey();
        }
    }
}
