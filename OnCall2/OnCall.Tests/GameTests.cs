using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace OnCall.Tests
{
    [TestClass]
    public class GameTests
    {
        // TODO: ide kerülnek a tesztek (K3, K4, K5 és az A4).
        // Futtatás: Test menü → Run All Tests (Test Explorer).


        [TestMethod]
        public void Create_HighTicketOpenedAt10_DeadlineIsSameDay14()
        {
            int openedAt = 2;   

            Ticket ticket = TicketFactory.Create(2, openedAt, new Random(1));

            Assert.AreEqual(6, ticket.Deadline);               
            Assert.AreEqual(14, GameTime.HourOf(ticket.Deadline));
            Assert.AreEqual(0, GameTime.DayOf(ticket.Deadline));
        }

        [TestMethod]
        public void Work_OneHourTicket_ClosesAfterOneHour()
        {
            
            Ticket ticket = new Ticket("Új egér kell", 0, 1, 16, 1, 1);

            ticket.Work();

            Assert.IsTrue(ticket.IsClosed);
        }

        [TestMethod]
        public void CalculatePenalty_OverdueNormalTicket_ReducesSatisfactionByTwo()
        {
            Admin admin = new Admin("Teszt");   
            List<Ticket> tickets = new List<Ticket>
    {
        
        new Ticket("Nem nyomtat a nyomtató", 1, 2, 6, 2, 2)
    };

            int penalty = DeadlineRules.CalculatePenalty(tickets, 6);   
            admin.ChangeSatisfaction(-penalty);

            Assert.AreEqual(78, admin.Satisfaction);
        }

        [TestMethod]
        public void CalculatePenalty_NotYetOverdueTicket_NoPenalty()
        {
            List<Ticket> tickets = new List<Ticket>
    {
        new Ticket("Nem nyomtat a nyomtató", 1, 2, 6, 2, 2)
    };

            int penalty = DeadlineRules.CalculatePenalty(tickets, 5);  

            Assert.AreEqual(0, penalty);
        }
        [TestMethod]
        public void GetRating_Satisfaction70_IsExcellent()
        {
            Assert.AreEqual(Texts.RatingExcellent, EndRules.GetRating(70));
        }

        [TestMethod]
        public void GetRating_Satisfaction69_IsPassed()
        {
            Assert.AreEqual(Texts.RatingPassed, EndRules.GetRating(69));
        }

        [TestMethod]
        public void GetRating_Satisfaction39_IsProbation()
        {
            Assert.AreEqual(Texts.RatingProbation, EndRules.GetRating(39));
        }

        [TestMethod]
        public void ChangeSatisfaction_BelowZero_StopsAtZero()
        {
            Admin admin = new Admin("Teszt");

            admin.ChangeSatisfaction(-200);

            Assert.AreEqual(0, admin.Satisfaction);
        }

        [TestMethod]
        public void RecordExpired_SameTicketTwice_CountedOnce()
        {
            GameStats stats = new GameStats();
            List<Ticket> tickets = new List<Ticket>
    {
        new Ticket("Nem nyomtat a nyomtató", 1, 2, 6, 2, 2)
    };

            stats.RecordExpired(tickets, 6);
            stats.RecordExpired(tickets, 7);

            Assert.AreEqual(1, stats.Expired[1]);
        }

        [TestMethod]
        public void PassHour_TwoHoursPassed_InternWorksOneHour()
        {
            Intern intern = new Intern();
            Ticket ticket = new Ticket("Új egér kell", 0, 2, 16, 1, 1);
            intern.Give(ticket);

            bool first = intern.PassHour();    
            bool second = intern.PassHour();   

            Assert.IsTrue(!first);
            Assert.IsTrue(second);
            Assert.AreEqual(1, ticket.RemainingWork);
        }

        [TestMethod]
        public void PassHour_OneHourTicket_ClosesAndInternBecomesFree()
        {
            Intern intern = new Intern();
            Ticket ticket = new Ticket("Új egér kell", 0, 1, 16, 1, 1);
            intern.Give(ticket);

            intern.PassHour();
            intern.PassHour();

            Assert.IsTrue(ticket.IsClosed);
            Assert.IsTrue(intern.Current == null);
        }

        [TestMethod]
        public void CanTake_HighTicket_IsFalse()
        {
            Intern intern = new Intern();
            Ticket ticket = new Ticket("Nem működik a VPN", 2, 2, 4, 4, 4);

            Assert.IsTrue(!intern.CanTake(ticket));
        }

        [TestMethod]
        public void Period_TicketClosedAfterStart_CountedOnce()
        {
            GameStats stats = new GameStats();
            Admin admin = new Admin("Teszt");
            Period day = new Period(stats, admin);
            Ticket ticket = new Ticket("Új egér kell", 0, 1, 16, 1, 1);

            stats.RecordClosed(ticket);

            Assert.AreEqual(1, day.Closed(stats));
        }

        [TestMethod]
        public void Period_ClosedBeforeStart_NotCounted()
        {
            GameStats stats = new GameStats();
            Admin admin = new Admin("Teszt");
            Ticket ticket = new Ticket("Új egér kell", 0, 1, 16, 1, 1);
            stats.RecordClosed(ticket);

            Period day = new Period(stats, admin);   

            Assert.AreEqual(0, day.Closed(stats));
        }

        [TestMethod]
        public void Period_SatisfactionDrops_ChangeIsNegative()
        {
            GameStats stats = new GameStats();
            Admin admin = new Admin("Teszt");
            Period day = new Period(stats, admin);

            admin.ChangeSatisfaction(-6);

            Assert.AreEqual(-6, day.SatisfactionChange(admin));
        }

        [TestMethod]
        public void ClosingText_NoChange_IsGoodDay()
        {
            Assert.AreEqual(Texts.GoodDay, Period.ClosingText(0));
        }

        [TestMethod]
        public void ClosingText_Decrease_IsBadDay()
        {
            Assert.AreEqual(Texts.BadDay, Period.ClosingText(-1));
        }

        [TestMethod]
        public void MorningDecay_WebServer_LosesEight()
        {
            Server web = new Server("Web", 60, 8);

            web.MorningDecay();

            Assert.AreEqual(52, web.Condition);
        }

        [TestMethod]
        public void MorningDecay_Monday_NoDecay()
        {
            List<Server> servers = ServerRules.CreateServers();

            ServerRules.MorningDecay(servers, 0);   

            Assert.AreEqual(60, servers[0].Condition);
        }

        [TestMethod]
        public void MorningDecay_Tuesday_AllServersDecay()
        {
            List<Server> servers = ServerRules.CreateServers();

            ServerRules.MorningDecay(servers, 8);  

            Assert.AreEqual(52, servers[0].Condition);   
            Assert.AreEqual(38, servers[1].Condition);  
            Assert.AreEqual(64, servers[2].Condition);   
            Assert.AreEqual(45, servers[3].Condition);   
        }

        [TestMethod]
        public void RollIncident_LowConditionAndLowRoll_OpensTicket()
        {
            Server file = new Server("Fájl", 25, 12);

            Assert.IsTrue(file.RollIncident(10));
        }

        [TestMethod]
        public void RollIncident_HealthyServer_NoTicket()
        {
            Server web = new Server("Web", 60, 8);

            Assert.IsTrue(!web.RollIncident(0));
        }

        [TestMethod]
        public void RollIncident_AlreadyHasIncident_NoSecondTicket()
        {
            Server file = new Server("Fájl", 25, 12);
            file.HasIncident = true;

            Assert.IsTrue(!file.RollIncident(0));
        }

        [TestMethod]
        public void Improve_Maintenance_StopsAt100()
        {
            Server web = new Server("Web", 80, 8);

            web.Improve(50);

            Assert.AreEqual(100, web.Condition);
        }

    }
}
