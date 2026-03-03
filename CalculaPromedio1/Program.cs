using System;
namespace CalculaPromedio1

{
    class Program
    {
        static void Main(string[] args)
        {
            string nombreApellido;
            double biologia, arte, sociales, matematica, literatura;
            double Norden, promedio;

            Console.WriteLine("Digite el Nombre y el Apellido del Estudiante:");
            nombreApellido = Console.ReadLine();

            Console.WriteLine("Digite el Número de Lista del Estudiante:");
            Norden = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese la Calificación de: Biología, Arte, Sociales, Matemática y Literatura");
            biologia = double.Parse(Console.ReadLine());
            arte = double.Parse(Console.ReadLine());
            sociales = double.Parse(Console.ReadLine());
            matematica = double.Parse(Console.ReadLine());
            literatura = double.Parse(Console.ReadLine());

            promedio = (biologia + arte + sociales + matematica + literatura) / 5;

            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("-------BOLETA DEL PROMEDIO DEL ALUMNO-------");
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("Nombre y Apellido: " + nombreApellido);
            Console.WriteLine("Número de Lista: " + Norden);
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("- Biología: " + biologia);
            Console.WriteLine("- Arte: " + arte);
            Console.WriteLine("- Sociales: " + sociales);
            Console.WriteLine("- Matemática: " + matematica);
            Console.WriteLine("- Literatura : " + literatura);
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("- Su promedio es: " + promedio);
            Console.WriteLine("--------------------------------------------");

            Console.ReadKey();
        }
    }
}
