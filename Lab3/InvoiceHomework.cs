using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    using System;
    using System.Collections.Generic;

  
    public class InvoiceHomework
    {
        public int Id { get; set; }
        public List<Item> Items { get; set; } = new List<Item>();
        public double IRSTaxRate { get; set; }
    }

    
    public class Item
    {
        public string Name { get; set; }
        public double Price { get; set; }
    }

  
    public class InvoiceCalculator
    {
        public double CalculateTotal(InvoiceHomework invoice)
        {
            double subTotal = 0;
            foreach (var item in invoice.Items)
            {
                subTotal += item.Price;
            }

            return subTotal + (subTotal * invoice.IRSTaxRate);
        }
    }

 
    public class InvoiceRepository
    {
        public void SaveToDatabase(InvoiceHomework invoice)
        {
           
            Console.WriteLine($"Invoice #{invoice.Id} saved to database.");
        }
    }

}
