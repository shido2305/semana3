using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //que lea e imprima los nombres, edad y estaura
            //de un alumno y determine su año de nacimiento

            //entrada (declaracion de variables)
            string nombres; // a-z 1-9 $"!$#
            int edad;                //18
            float estatura;          //1.80
            int anio;

            //proceso (logica)
            Console.WriteLine("ingresar sus nombres");
            nombres = Console.ReadLine();//leer lineas de la consola
            Console.Beep(800, 700);//sonido
            Console.WriteLine("ingresar su edad");
            edad = int.Parse(Console.ReadLine());//leer lineas de la consola
            Console.Beep(1000, 900);//sonido
            Console.WriteLine("ingresar su estatura");
            estatura = float.Parse(Console.ReadLine());//leer lineas de la consola
            Console.Beep(1300, 1100);//sonido
            anio = 2025 - edad; //anio = 2025 - 30

            //salida (imprimir los resultados)
            Console.WriteLine("bienvenido");
            Console.WriteLine(nombres +" tu edad es:"+edad+" años");
            Console.WriteLine("y tu año de nacimiento es" + anio);

        }
    }
}
