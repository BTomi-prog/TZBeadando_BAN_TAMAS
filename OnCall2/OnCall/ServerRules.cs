using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnCall
{
    internal static class ServerRules
    {
        
        public static List<Server> CreateServers()
        {
            return new List<Server>
            {
                new Server("Web", 60, 8),
                new Server("Fájl", 50, 12),
                new Server("Levelezés", 70, 6),
                new Server("Adatbázis", 55, 10),
            };
        }

        
        public static void MorningDecay(List<Server> servers, int time)
        {
            bool morning = time > 0 && time % GameTime.HoursPerDay == 0;
            if (!morning)
            {
                return;
            }

            foreach (Server server in servers)
            {
                server.MorningDecay();
            }
        }

        
        public static List<Ticket> SpawnIncidents(List<Server> servers, int time, Random random)
        {
            List<Ticket> result = new List<Ticket>();

            foreach (Server server in servers)
            {
                if (server.RollIncident(random.Next(100)))
                {
                    server.HasIncident = true;
                    result.Add(TicketFactory.CreateServerTicket(server, time, random));
                }
            }

            return result;
        }

        
        public static Ticket CreateMaintenance(Server server)
        {
            Ticket ticket = new Ticket("Karbantartás: " + server.Name + " szerver", 0, 2, int.MaxValue, 0, 0);
            ticket.Server = server;
            ticket.ServerBoost = 50;
            ticket.IsMaintenance = true;
            server.UnderMaintenance = true;
            return ticket;
        }

        
        public static void OnTicketClosed(Ticket ticket)
        {
            if (ticket.Server == null)
            {
                return;
            }

            ticket.Server.Improve(ticket.ServerBoost);

            if (ticket.IsMaintenance)
            {
                ticket.Server.UnderMaintenance = false;
            }
            else
            {
                ticket.Server.HasIncident = false;
            }
        }
    }
}
