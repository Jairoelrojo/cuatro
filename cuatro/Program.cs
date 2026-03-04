// Cree un diccionario de tipo int, string y agregue 5 ciudades con su respectivo código. Luego muestre una ciudad usando su clave.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
       Dictionary<int, string> ciudades = new Dictionary<int, string>();

       
       ciudades.Add(1, "Bogotá");   // Agregar 5 ciudades con su código
       ciudades.Add(2, "El Cairo");
       ciudades.Add(3, "Paris");
       ciudades.Add(4, "Washington");
       ciudades.Add(5, "Guatemala");

       
       Console.WriteLine("Ciudad con código 3: " + ciudades[3]);  // Mostrar una ciudad usando su clave
    }
}