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
    // agrego
    public bool NecesitaRepo=>Stock<3; //retorna el valor de la condicion
    public double ValorTotalStock=> Precio * Stock;
}
public class Filtro
{
    public string Nombre{get;set;}
    public bool NecesitaRepo{get;set;}
    public double ValorTotalStock{get;set;}
}
class program
{
    static void Main()
    {
        string jsonLeido=File.ReadAllText("productos1.json"); //leo como texto
        List<Producto> productos=JsonSerializer.Deserialize<List<Producto>>(jsonLeido);
        //nueva Lista
        List<Filtro> NuevaLista=new List<Filtro>();
        foreach(var p in productos)
        {
            Console.WriteLine($"Id: {p.Id} | Nombre: {p.Nombre} | Precio: {p.Precio} | Stock: {p.Stock} | Perifericos: {p.Categoria} | Reponer:{p.NecesitaRepo} | ValorStock: {p.ValorTotalStock}");
            Filtro f=new Filtro();
            f.Nombre=p.Nombre;
            f.NecesitaRepo=p.NecesitaRepo;
            f.ValorTotalStock=p.ValorTotalStock;
            NuevaLista.Add(f); //add no append
        }
        Console.WriteLine("#------Nuevalista-------#");
        foreach(var x in NuevaLista)
        {
            Console.WriteLine($"Nombre: {x.Nombre} | Reponer:{x.NecesitaRepo} | ValorStock: {x.ValorTotalStock}");
        }
        string nuevoJson=JsonSerializer.Serialize(NuevaLista);

        File.WriteAllText("Reporte.json",nuevoJson);
    }
}
