using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace biblioteca
{
    public class logicacalculadora
    {
    public void sumar(float numero1, float numero2)
        {
            Console.WriteLine("La suma es: "+(numero1+numero2));
        }
    public void restar(float numero1, float numero2)
        {
            Console.WriteLine("La resta es: " + (numero1 - numero2));
        }
    public void multiplicar(float numero1, float numero2, ref float resultado)
        {
            resultado= (numero1 * numero2);
        }
    public void dividir(float numero1, float numero2,out float resultado)
        {
            resultado = (numero1 / numero2);
        }

    }
}
