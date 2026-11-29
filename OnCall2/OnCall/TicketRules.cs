using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnCall
{
    internal static class TicketRules
    {
        // Határidő szerint rendez, egyenlő határidőnél a fontosabb (nagyobb szám) van elöl
        public static List<Ticket> SortByDeadline(List<Ticket> tickets)
        {
            return tickets
                .OrderBy(t => t.Deadline)
                .ThenByDescending(t => t.Priority)
                .ToList();
        }
    }
}
