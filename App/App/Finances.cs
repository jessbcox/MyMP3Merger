using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace App
{
    public class Finances
    {
        public static void Process(string[] args)
        {
            string filePath = @"..\..\Finances\Chase7868_Activity - Copy.CSV";
            StringComparison ignoreCase = StringComparison.CurrentCultureIgnoreCase;

            string[] lines = File.ReadAllLines(filePath);

            List<ChaseTransaction> transactions = new List<ChaseTransaction>();

            foreach (string line in lines.Skip(1))
                transactions.Add(new ChaseTransaction(line.Split(',')));

            List<ChaseTransaction> relevant = (from t in transactions
                                               where !t.Description.StartsWith("audible", ignoreCase) //****Recurring****
                                                  && !t.Description.StartsWith("ALD", ignoreCase)
                                                  && !t.Description.StartsWith("Mohel", ignoreCase)
                                                  && !t.Description.StartsWith("taco bell", ignoreCase)
                                                  && !t.Description.StartsWith("coldstone", ignoreCase)
                                                  && !t.Description.StartsWith("massage", ignoreCase)
                                                  && !t.Description.StartsWith("lowe", ignoreCase)
                                                  && !t.Description.StartsWith("wal-mart", ignoreCase)
                                                  && !t.Description.StartsWith("las fuent", ignoreCase)
                                                  && !t.Description.StartsWith("subway", ignoreCase)
                                                  && !t.Description.StartsWith("dierberg", ignoreCase)
                                                  && !t.Description.StartsWith("hobby", ignoreCase)
                                                  && !t.Description.StartsWith("schnuck", ignoreCase)
                                                  && !t.Description.StartsWith("walgreen", ignoreCase)
                                                  && !t.Description.StartsWith("wendy", ignoreCase)
                                                  && !t.Description.StartsWith("mcdonal", ignoreCase)
                                                  && !t.Description.StartsWith("ted drew", ignoreCase)
                                                  && !t.Description.StartsWith("wm super", ignoreCase)
                                                  && !t.Description.StartsWith("imos", ignoreCase)
                                                  && !t.Description.StartsWith("walmart", ignoreCase)
                                                  && !t.Description.StartsWith("payment to chase card", ignoreCase)
                                                  && !t.Description.StartsWith("popeye", ignoreCase)
                                                  && !t.Description.StartsWith("amazon", ignoreCase)
                                                  && !t.Description.StartsWith("google", ignoreCase)
                                                  && !t.Description.StartsWith("greenworks", ignoreCase)
                                                  && !t.Description.StartsWith("pizza hut", ignoreCase)
                                                  && !t.Description.StartsWith("speedway", ignoreCase)
                                                  && !t.Description.StartsWith("shell", ignoreCase)
                                                  && !t.Description.StartsWith("meijer", ignoreCase)
                                                  && !t.Description.StartsWith("arby", ignoreCase)
                                                  && !t.Description.StartsWith("QT")
                                                  && !t.Description.StartsWith("BP")
                                                  && !t.Description.StartsWith("AMZN")
                                                  && !t.Description.Contains("jam city", ignoreCase)
                                                  && !t.Description.Contains("*Seriously", ignoreCase)
                                                  && !t.Description.Contains("niantic", ignoreCase)
                                                  && !t.Description.Contains("mobilityware", ignoreCase)
                                                  && !t.Description.Contains("duolingo", ignoreCase) //****Recurring****
                                                  && !t.Description.Contains("wunder", ignoreCase)
                                                  && !t.Description.Contains("critical hit", ignoreCase)
                                                  && !t.Description.Contains("down dog", ignoreCase) //****Recurring****
                                                  && !t.Description.Contains("municipal theat", ignoreCase)
                                                  && !t.Description.Contains("justsomegame", ignoreCase)
                                                  && !t.Description.Contains("patreon", ignoreCase) //****Recurring****
                                                  && !t.Description.Contains("pretzel", ignoreCase)
                                                  && !t.Description.Contains("pocket cast", ignoreCase) //****Recurring****
                                                  && !t.Description.Contains("better", ignoreCase)
                                                  && !t.Description.Contains("glority", ignoreCase) //****Recurring****
                                                  && !t.Description.Contains("plex", ignoreCase) //****Recurring****
                                                  && !t.Description.Contains("ATM")
                                                  && !t.Description.Contains("TROT")
                                                  && t.Amount < 0
                                                  && t.CheckNum == null
                                               select t).ToList();

            List<string> relevantStrs = new List<string> { lines[0] };
            relevant.ForEach(x => relevantStrs.Add(x.ToString()));

            File.WriteAllLines(@"..\..\Finances\Chase7868_Activity - relevant.CSV", relevantStrs.ToArray());
        }
    }

    public class ChaseTransaction
    {
        public string Details { get; set; }
        public DateTime PostingDate { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; }
        public decimal Balance { get; set; }
        public int? CheckNum { get; set; }

        public ChaseTransaction(string[] parts)
        {
            Details = parts[0];
            PostingDate = DateTime.Parse(parts[1]);
            Description = parts[2].Replace("\"", string.Empty);
            Amount = decimal.Parse(parts[3]);
            Type = parts[4];
            Balance = decimal.Parse(parts[5]);
            CheckNum = parts[6] != string.Empty ? (int?)int.Parse(parts[6]) : null;
        }

        public override string ToString()
        {
            return $"{Details},{PostingDate:MM/dd/yyyy},\"{Description}\",{Amount:#.00},{Type},{Balance:#.00},{CheckNum},";
        }
    }
}
