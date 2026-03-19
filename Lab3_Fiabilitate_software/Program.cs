//Sa citeasca csv
//si sa instamtieze obiecte din acest set de date

//4 componente caree transforma din csv in obiecte

//- Componenta 1 - LineReader- care sa citeasca fiecare linie in parte
//- Componenta 2 - LineSpliter -  care imparte sirul in mai multe siruri dupa virgula
//- Componenta 3 - Converter - care din stringuri trece in tipurile de date corespunzatoare
//- Componenta 4 - Constructor - car initializeaza fiecare obiect pentru aceea linie
//- Componenta main

//- Vreau sa am o clasa unde vad ce sa initializez

// apoi trebuie sa am teste cu unixt pentru fiecare componenta
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

// Define a class to represent the data structure for each line in the CSV

public class CarSalesData
{

    // entity,code,year,ev_sales,non_ev_cars_sold

    public string Entity { get; set; }
    public string Code { get; set; }
    public int Year { get; set; }
    public int EvSales { get; set; }
    public int NonEvCarsSold { get; set; }
    public CarSalesData(string entity, string code, int year, int evSales, int nonEvCarsSold)
    {
        Entity = entity;
        Code = code;
        Year = year;
        EvSales = evSales;
        NonEvCarsSold = nonEvCarsSold;
    }
}
// Componenta 1 - LineReader- care sa citeasca fiecare linie in parte
public class LineReader
{
    public IEnumerable<string> ReadLines(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"The file at path '{filePath}' does not exist.");
        }
        
        return File.ReadLines(filePath);
    }
}
// Componenta 2 - LineSpliter -  care imparte sirul in mai multe siruri dupa virgula

public class LineSplitter
{
    public string[] SplitLine(string line)
    {
        return line.Split(',');
    }
}

// Componenta 3 - Converter - care din stringuri trece in tipurile de date corespunzatoare
public class Converter
{
    public CarSalesData ConvertToCarSalesData(string[] fields)
    {
        
        string entity = fields[0];
        string code = fields[1];
        int year = int.Parse(fields[2]);
        int evSales = int.Parse(fields[3]);
        int nonEvCarsSold = int.Parse(fields[4]);
        return new CarSalesData(entity, code, year, evSales, nonEvCarsSold);
    }
}
// Componenta 4 - Constructor - car initializeaza fiecare obiect pentru aceea linie
public class Constructor
{

    private LineReader _lineReader;
    private LineSplitter _lineSplitter;
    private Converter _converter;
    public Constructor(LineReader lineReader, LineSplitter lineSplitter, Converter converter)
    {
        _lineReader = lineReader;
        _lineSplitter = lineSplitter;
        _converter = converter;
    }
    public List<CarSalesData> CreateCarSalesDataList(string filePath)
    {
        var carSalesDataList = new List<CarSalesData>();
        foreach (var line in _lineReader.ReadLines(filePath).Skip(1))
        {
            var fields = _lineSplitter.SplitLine(line);
            var carSalesData = _converter.ConvertToCarSalesData(fields);
            carSalesDataList.Add(carSalesData);
        }
        return carSalesDataList;
    }

}



// MAIN unde apelam totul
class Program
{
    static void Main(string[] args)
    {
        string filePath = "C:\\Users\\crist\\source\\repos\\Lab3_Fiabilitate_software\\Lab3_Fiabilitate_software\\car-sales_data.csv";
        var lineReader = new LineReader();
        var lineSplitter = new LineSplitter();
        var converter = new Converter();
        var constructor = new Constructor(lineReader, lineSplitter, converter);
        List<CarSalesData> carSalesDataList = constructor.CreateCarSalesDataList(filePath);
        
        // Print the data to verify
        foreach (var data in carSalesDataList)
        {
            Console.WriteLine($"Entity: {data.Entity}, Code: {data.Code}, Year: {data.Year}, EV Sales: {data.EvSales}, Non-EV Cars Sold: {data.NonEvCarsSold}");
        }
    }
}

