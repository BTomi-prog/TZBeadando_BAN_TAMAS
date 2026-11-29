using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnCall
{
    internal class Server
    {
        public string Name { get; }
        public int Condition { get; private set; }  
        public int DailyDecay { get; }               
        public bool HasIncident { get; set; }        
        public bool UnderMaintenance { get; set; }  

        public Server(string name, int condition, int dailyDecay)
        {
            Name = name;
            Condition = condition;
            DailyDecay = dailyDecay;
        }

        public void MorningDecay()
        {
            Change(-DailyDecay);
        }

        public void Improve(int amount)
        {
            Change(amount);
        }

        
        public bool RollIncident(int roll)
        {
            return Condition < 30 && !HasIncident && roll < 20;
        }

        private void Change(int delta)
        {
            Condition = Condition + delta;

            if (Condition > 100)
            {
                Condition = 100;
            }
            if (Condition < 0)
            {
                Condition = 0;
            }
        }
    }
}