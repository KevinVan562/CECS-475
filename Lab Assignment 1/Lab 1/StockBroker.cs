using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Stock
{
    public class StockBroker
    {
        public string BrokerName { get; set; }
        public List<Stock> stocks = new List<Stock>();
        private readonly string destPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Lab1_Output.txt");
        private static readonly object _fileLock = new object();
        private static bool _headerPrinted = false;

        public string titles = "Broker".PadRight(10) + "Stock".PadRight(15) + "Value".PadRight(10) + "Changes".PadRight(10) + "Date and Time";

        public StockBroker(string brokerName)
        {
            BrokerName = brokerName;
            lock (_fileLock)
            {
                if (!_headerPrinted)
                {
                    Console.WriteLine(titles);
                    File.WriteAllText(destPath, titles + Environment.NewLine);
                    _headerPrinted = true;
                }
            }
        }

        public void AddStock(Stock stock)
        {
            stocks.Add(stock);
            stock.StockEvent += EventHandler;
        }

        private async void EventHandler(object? sender, StockNotification e)
        {
            string line = $"{BrokerName.PadRight(10)}{e.StockName.PadRight(15)}{e.CurrentValue.ToString().PadRight(10)}{e.NumChanges.ToString().PadRight(10)}{DateTime.Now}";

            await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    Console.WriteLine(line);
                    try
                    {
                        using (StreamWriter outputFile = new StreamWriter(destPath, true))
                        {
                            outputFile.WriteLine(line);
                        }
                    }
                    catch (IOException ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            });
        }
    }
}