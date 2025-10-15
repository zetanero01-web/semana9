using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using biblioteca;
namespace semana9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            logicacalculadora lc = new logicacalculadora();
            float resultado = 0;
            Console.WriteLine(" Ingrese numero 1: ");
           float n1 = float.Parse(Console.ReadLine());
            Console.WriteLine(" Ingrese numero 2: ");
            float n2 = float.Parse(Console.ReadLine());
            lc.sumar(n1, n2);
            lc.restar(n1, n2);
            lc.multiplicar(n1, n2,ref resultado);//referencia O REF
            Console.WriteLine("La multiplicacion es: " + resultado);
            lc.dividir(n1, n2, out resultado);//valor U OUT
            Console.WriteLine("La divicion es: " + resultado);
        }
    }
}
