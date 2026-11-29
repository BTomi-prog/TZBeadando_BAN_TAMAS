using OnCall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnCall
{
    
    internal class Period
    {
        private readonly int _closedAtStart;
        private readonly int _expiredAtStart;
        private readonly int _satisfactionAtStart;

        public Period(GameStats stats, Admin admin)
        {
            _closedAtStart = stats.TotalClosed();
            _expiredAtStart = stats.TotalExpired();
            _satisfactionAtStart = admin.Satisfaction;
        }

        public int Closed(GameStats stats)
        {
            return stats.TotalClosed() - _closedAtStart;
        }

        public int Expired(GameStats stats)
        {
            return stats.TotalExpired() - _expiredAtStart;
        }

        public int SatisfactionChange(Admin admin)
        {
            return admin.Satisfaction - _satisfactionAtStart;
        }

        // Ha az elégedettség nőtt vagy nem változott: jó nap, ha csökkent: rossz nap
        public static string ClosingText(int change)
        {
            if (change >= 0)
            {
                return Texts.GoodDay;
            }
            return Texts.BadDay;
        }
    }
}