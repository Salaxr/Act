using System;
using System.Collections.Generic;

// Clase base
abstract class Figura
{
    public abstract double CalcularArea();
}

// Clase hija Rectangulo
class Rectangulo : Figura
{
    public double Base { get; set; }
    public double Altura { get; set; }

    public Rectangulo(double baseRect, double altura)
    {
        Base = baseRect;
        Altura = altura;
    }

    public override double CalcularArea()
    {
        return Base * Altura;
    }
}

// Clase hija Circulo
class Circulo : Figura
{
    public double Radio { get; set; }

    public Circulo(double radio)
    {
        Radio = radio;
    }

    public override double CalcularArea()
    {
        return Math.PI * Radio * Radio;
    }
}

// Programa principal
class Program
{
    static void Main(string[] args)
    {
        // Lista de figuras (polimorfismo)
        List<Figura> figuras = new List<Figura>();

        figuras.Add(new Rectangulo(5, 3));
        figuras.Add(new Circulo(4));
        figuras.Add(new Rectangulo(10, 2));
        figuras.Add(new Circulo(2.5));

        // Recorrer la lista y calcular áreas
        foreach (Figura figura in figuras)
        {
            Console.WriteLine($"Área: {figura.CalcularArea():F2}");
        }

        Console.ReadKey();
    }
}
