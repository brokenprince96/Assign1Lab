using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Assign1Lab
{
    public class StockBroker
    {
        public string BrokerName { get; set; }
        public List<Stock> stocks = new List<Stock>();
        readonly string docPath = @"C:\Users\Documents\CECS 475\Lab3_output.txt";
        readonly string destPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Lab1_output.txt");
        public string titles = "Broker".PadRight(10) + "Stock".PadRight(15) +
        "Value".PadRight(10) + "Changes".PadRight(10) + "Date and Time";
        Console.WriteLine();
        using (StreamWriter outputFile = new StreamWriter(________, _________))
        {
            outputFile.WriteLine(titles);
        } 
        public StockBroker(string brokerName)
        {
            BrokerName = brokerName;
        }
        public void AddStock(Stock stock)
        {
            stocks.Add(stock);
            stock.
        }
        void EventHandler(Object sender, EventArgs e)
        {
            ?.Invoke.Helper(sender, e);
        }
        public virtual void Helper(Object Sender, StockNotification e)
        {
            Stock newStock = (Stock)Sender;
            string message = $"{BrokerName.PadRight(16)}{e.StockName.PadRight(15)}" +
            $"{e.CurrentValue.ToString().PadRight(10)}" + $"{e.NumChanges.ToString().PadRight(10)}";
            try
            {
                using (StreamWriter outputFile = new StreamWriter( , ))
                {
                     newStock.StockName = outputFile.________________________(____________);
                }
                Console.WriteLine("Processing!");
            }
            catch (IOException O)
            {

            }
        }
    }
}
