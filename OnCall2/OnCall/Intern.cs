using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnCall
{
    internal class Intern
    {
        public const int HoursPerWork = 2;   

        private int _hoursPassed;

        
        public Ticket Current { get; private set; }

       
        public bool CanTake(Ticket ticket)
        {
            return Current == null && !ticket.IsClosed && ticket.Priority <= 1 && ticket.Server == null;
        }

        public void Give(Ticket ticket)
        {
            if (!CanTake(ticket))
            {
                throw new InvalidOperationException("A gyakornok ezt a jegyet nem veheti át.");
            }
            Current = ticket;
            _hoursPassed = 0;
        }

        
        public bool PassHour()
        {
            if (Current == null)
            {
                return false;
            }

            _hoursPassed++;
            if (_hoursPassed < HoursPerWork)
            {
                return false;
            }

            _hoursPassed = 0;
            Current.Work();
            if (Current.IsClosed)
            {
                Current = null;   
            }
            return true;
        }
    }
}



