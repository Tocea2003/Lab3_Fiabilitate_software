using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace Lab3_Fiabilitate_software
{

    public class CarSaleTests
    {


        [Fact]
        public void TestLineReader()
        {
            var lineReader = new LineReader();
            var lines = lineReader.ReadLines("C:\\Users\\crist\\source\\repos\\Lab3_Fiabilitate_software\\Lab3_Fiabilitate_software\\car-sales_data.csv");
            Assert.NotEmpty(lines);
        }
        [Fact]
        public void TestLineSplitter()
        {
            var lineSplitter = new LineSplitter();
            string line = "entity,code,year,ev_sales,non_ev_cars_sold";
            var fields = lineSplitter.SplitLine(line);
            Assert.Equal(5, fields.Length);
        }
        [Fact]
        public void TestConverter()
        {
            var converter = new Converter();
            string[] fields = new string[] { "USA", "US", "2020", "1000", "5000" };
            var carSalesData = converter.ConvertToCarSalesData(fields);
            Assert.Equal("USA", carSalesData.Entity);
            Assert.Equal("US", carSalesData.Code);
            Assert.Equal(2020, carSalesData.Year);
            Assert.Equal(1000, carSalesData.EvSales);
            Assert.Equal(5000, carSalesData.NonEvCarsSold);
        }
        [Fact]
        public void TestConstructor()
        {
            var lineReader = new LineReader();
            var lineSplitter = new LineSplitter();
            var converter = new Converter();
            var constructor = new Constructor(lineReader, lineSplitter, converter);
            List<CarSalesData> carSalesDataList = constructor.CreateCarSalesDataList("C:\\Users\\crist\\source\\repos\\Lab3_Fiabilitate_software\\Lab3_Fiabilitate_software\\car-sales_data.csv");
            Assert.NotEmpty(carSalesDataList);
        }
        [Fact]
        public void TestEmptyFile()
        {
            var lineReader = new LineReader();
            var lineSplitter = new LineSplitter();
            var converter = new Converter();
            var constructor = new Constructor(lineReader, lineSplitter, converter);
            List<CarSalesData> carSalesDataList = constructor.CreateCarSalesDataList("C:\\Users\\crist\\source\\repos\\Lab3_Fiabilitate_software\\Lab3_Fiabilitate_software\\test.csv");
            Assert.Empty(carSalesDataList);
        }
        [Fact]
        public void TestInvalidData()
        {
            var converter = new Converter();
            string[] fields = new string[] { "USA", "US", "invalid_year", "1000", "5000" };
            Assert.Throws<FormatException>(() => converter.ConvertToCarSalesData(fields));
        }


    }

}