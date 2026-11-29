using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnCall
{
    internal class ConsoleUI
    {
        public string ReadName()
        {
            Console.WriteLine("Add meg a neved:");
            string name = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Add meg a neved:");
                name = Console.ReadLine();
            }
            return name.Trim();
        }

        
        public int ReadNumber(int min, int max)
        {
            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();

                int number;
                bool ok = int.TryParse(input, out number);

                if (ok && number >= min && number <= max)
                {
                    return number;
                }

                Console.WriteLine("Érvénytelen választás. Adj meg egy számot " + min + " és " + max + " között.");
            }
        }

        public void ShowStatus(Admin admin, int time, int openTickets)
        {
            Console.WriteLine();
            Console.WriteLine(admin.Name + " | " + GameTime.DayName(time) + " " + GameTime.HourOf(time) +
                              ":00 | Elégedettség " + admin.Satisfaction + "/100 | Nyitott jegyek: " + openTickets);
        }

        
        public void ShowServers(List<Server> servers)
        {
            string line = "Szerverek: ";
            for (int i = 0; i < servers.Count; i++)
            {
                if (i > 0)
                {
                    line = line + " | ";
                }
                line = line + servers[i].Name + " " + servers[i].Condition;
            }
            Console.WriteLine(line);
        }

        
        public int ShowMenu(List<Ticket> sortedTickets, int now, Ticket internTicket, int handoverNo, int maintenanceNo)
        {
            if (internTicket != null)
            {
                Console.WriteLine("Gyakornoknál: " + FormatTicket(internTicket, now));
            }

            for (int i = 0; i < sortedTickets.Count; i++)
            {
                Console.WriteLine((i + 1) + ") " + FormatTicket(sortedTickets[i], now));
            }
            Console.WriteLine((sortedTickets.Count + 1) + ") Kávészünet");
            Console.WriteLine((sortedTickets.Count + 2) + ") Kilépés");

            int max = sortedTickets.Count + 2;

            if (handoverNo > 0)
            {
                Console.WriteLine(handoverNo + ") Jegy átadása a gyakornoknak");
                max = handoverNo;
            }
            if (maintenanceNo > 0)
            {
                Console.WriteLine(maintenanceNo + ") Karbantartás indítása");
                max = maintenanceNo;
            }

            return ReadNumber(1, max);
        }

        
        public int AskInternTicket(List<Ticket> candidates, int now)
        {
            Console.WriteLine("Melyik jegyet adod át a gyakornoknak?");
            for (int i = 0; i < candidates.Count; i++)
            {
                Console.WriteLine((i + 1) + ") " + FormatTicket(candidates[i], now));
            }
            Console.WriteLine((candidates.Count + 1) + ") Mégse");

            return ReadNumber(1, candidates.Count + 1);
        }

        
        public int AskServer(List<Server> options)
        {
            Console.WriteLine("Melyik szerveren indítasz karbantartást?");
            for (int i = 0; i < options.Count; i++)
            {
                Console.WriteLine((i + 1) + ") " + options[i].Name + " (állapot: " + options[i].Condition + ")");
            }
            Console.WriteLine((options.Count + 1) + ") Mégse");

            return ReadNumber(1, options.Count + 1);
        }

        public void ShowNewTicket(Ticket ticket)
        {
            Console.WriteLine();
            Console.WriteLine("Új jegy: [" + ticket.PriorityName() + "] " + ticket.Title);
        }

        public void ShowMessage(string text)
        {
            Console.WriteLine(text);
        }

        public void ShowSummary(Admin admin, GameStats stats)
        {
            Console.WriteLine();
            Console.WriteLine("--- Összegzés ---");
            Console.WriteLine("Elégedettség: " + admin.Satisfaction + "/100");

            for (int priority = 0; priority < stats.Closed.Length; priority++)
            {
                Console.WriteLine(Ticket.NameOf(priority).PadRight(10) +
                                  " lezárt: " + stats.Closed[priority] +
                                  ", lejárt: " + stats.Expired[priority]);
            }
        }

        public void ShowReport(string title, int closed, int expired, int change, string text)
        {
            Console.WriteLine();
            Console.WriteLine("--- " + title + " ---");
            Console.WriteLine("Lezárt jegyek: " + closed);
            Console.WriteLine("Lejárt jegyek: " + expired);

            string sign = "";
            if (change > 0)
            {
                sign = "+";
            }
            Console.WriteLine("Elégedettség változása: " + sign + change);
            Console.WriteLine(text);
        }

        private string FormatTicket(Ticket t, int now)
        {
            string deadline = "nincs határidő";
            if (t.HasDeadline)
            {
                deadline = "határidő " + GameTime.FormatDeadline(t.Deadline, now);
            }

            string prio = "[" + t.PriorityName() + "]";
            return prio.PadRight(15) + " " + t.Title.PadRight(32) + " " +
                   t.RemainingWork + " óra munka, " + deadline;
        }
    }
}