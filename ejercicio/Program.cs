using System;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json.Nodes;
public class Producto
{
    public int Id {get; set;}
    public string Nombre {get; set;}
    public double Precio {get; set;}
    public int Stock {get; set;}
    public string Categoria {get; set;}
}
class program
{
    static void Main()
    {
        string jsonLeido=File.ReadAllText("productos1.json"); //leo como texto
        List<Producto> productos=JsonSerializer.Deserialize<List<Producto>>(jsonLeido);
        foreach(var p in productos)
        {
            Console.WriteLine($"Id: {p.Id} | Nombre: {p.Nombre} | Precio: {p.Precio} | Stock: {p.Stock} | Perifericos: {p.Categoria}");
        }
    }
}
