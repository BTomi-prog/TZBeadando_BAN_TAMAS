using System.Text;
using System.Linq;
using System.Collections.Generic;

namespace OnCall
{
    internal class Game
    {
        public void Run()
        {
            Console.OutputEncoding = Encoding.UTF8; // hogy az ékezetes betűk jól jelenjenek meg
            Console.WriteLine(Texts.Title);
            Console.WriteLine();
            Console.WriteLine(Texts.Intro);
            Console.WriteLine();

            ConsoleUI ui = new ConsoleUI();
            Admin admin = new Admin(ui.ReadName());
            GameStats stats = new GameStats();
            Intern intern = new Intern();
            List<Server> servers = ServerRules.CreateServers();  
            Random random = new Random();
            List<Ticket> tickets = new List<Ticket>();
            int time = 0;   
            bool running = true;
            bool quit = false;
            bool fired = false;
            bool newHour = true;   

            
            Period day = new Period(stats, admin);
            Period week = new Period(stats, admin);

            while (running && time < GameTime.WeekEnd)
            {
                if (newHour)
                {
                   
                    ServerRules.MorningDecay(servers, time);

                    
                    Ticket newTicket = TicketFactory.TrySpawn(time, random);
                    if (newTicket != null)
                    {
                        tickets.Add(newTicket);
                        ui.ShowNewTicket(newTicket);
                    }

                   
                    foreach (Ticket incident in ServerRules.SpawnIncidents(servers, time, random))
                    {
                        tickets.Add(incident);
                        ui.ShowNewTicket(incident);
                    }

                    newHour = false;
                }

                
                List<Ticket> sorted = tickets
                    .Where(t => t != intern.Current)
                    .OrderBy(t => t.Deadline)
                    .ThenByDescending(t => t.Priority)
                    .ToList();

                
                List<Ticket> candidates = sorted.Where(t => intern.CanTake(t)).ToList();

               
                List<Server> maintainable = servers.Where(s => !s.UnderMaintenance).ToList();

                
                int nextNo = sorted.Count + 3;
                int handoverNo = 0;
                if (candidates.Count > 0)
                {
                    handoverNo = nextNo;
                    nextNo++;
                }
                int maintenanceNo = 0;
                if (maintainable.Count > 0)
                {
                    maintenanceNo = nextNo;
                }

                ui.ShowStatus(admin, time, tickets.Count);
                ui.ShowServers(servers);   
                int choice = ui.ShowMenu(sorted, time, intern.Current, handoverNo, maintenanceNo);

                bool hourPassed = false;

                if (choice == sorted.Count + 2)
                {
                    
                    quit = true;
                    running = false;
                }
                else if (choice == sorted.Count + 1)
                {
                    
                    ui.ShowMessage(Texts.CoffeeTexts[random.Next(Texts.CoffeeTexts.Length)]);
                    hourPassed = true;
                }
                else if (choice == handoverNo)
                {
                    
                    int pick = ui.AskInternTicket(candidates, time);
                    if (pick <= candidates.Count)
                    {
                        Ticket given = candidates[pick - 1];
                        intern.Give(given);
                        ui.ShowMessage("Átadtad a gyakornoknak: " + given.Title);
                    }
                }
                else if (choice == maintenanceNo)
                {
                    
                    int pick = ui.AskServer(maintainable);
                    if (pick <= maintainable.Count)
                    {
                        Ticket maintenance = ServerRules.CreateMaintenance(maintainable[pick - 1]);
                        tickets.Add(maintenance);
                        ui.ShowMessage("Elindítottad a karbantartást: " + maintenance.Title);
                    }
                }
                else
                {
                    
                    Ticket ticket = sorted[choice - 1];
                    ticket.Work();

                    if (ticket.IsClosed)
                    {
                        tickets.Remove(ticket);
                        ServerRules.OnTicketClosed(ticket);  

                        if (ticket.IsMaintenance)
                        {
                            
                            ui.ShowMessage(Texts.MaintenanceTexts[random.Next(Texts.MaintenanceTexts.Length)] +
                                           " A karbantartás kész: " + ticket.Server.Name + " szerver +" +
                                           ticket.ServerBoost + " állapot.");
                        }
                        else
                        {
                            admin.ChangeSatisfaction(ticket.Reward);
                            stats.RecordClosed(ticket);

                            string extra = "";
                            if (ticket.Server != null)
                            {
                                extra = " " + ticket.Server.Name + " szerver +" + ticket.ServerBoost + " állapot.";
                            }
                            ui.ShowMessage(Texts.DoneTexts[random.Next(Texts.DoneTexts.Length)] +
                                           " +" + ticket.Reward + " elégedettség." + extra);
                        }
                    }
                    else
                    {
                        string text = Texts.WorkTexts[random.Next(Texts.WorkTexts.Length)];
                        if (ticket.IsMaintenance)
                        {
                            text = Texts.MaintenanceTexts[random.Next(Texts.MaintenanceTexts.Length)];
                        }
                        ui.ShowMessage(text + " Még " + ticket.RemainingWork + " óra munka van vele.");
                    }
                    hourPassed = true;
                }

                if (hourPassed)
                {
                    
                    Ticket internTicket = intern.Current;
                    if (intern.PassHour())
                    {
                        if (internTicket.IsClosed)
                        {
                            admin.ChangeSatisfaction(internTicket.Reward);
                            stats.RecordClosed(internTicket);
                            tickets.Remove(internTicket);
                            ui.ShowMessage(Texts.InternDone + " +" + internTicket.Reward + " elégedettség");
                        }
                        else
                        {
                            ui.ShowMessage(Texts.InternTexts[random.Next(Texts.InternTexts.Length)] +
                                           " Még " + internTicket.RemainingWork + " óra munka van vele.");
                        }
                    }

                   
                    stats.RecordExpired(tickets, time);

                    int penalty = DeadlineRules.CalculatePenalty(tickets, time);
                    if (penalty > 0)
                    {
                        admin.ChangeSatisfaction(-penalty);
                        ui.ShowMessage(Texts.LateTexts[random.Next(Texts.LateTexts.Length)] +
                                       " -" + penalty + " elégedettség");
                    }

                    
                    if (admin.Satisfaction == 0)
                    {
                        fired = true;
                        running = false;
                    }

                    time++;
                    newHour = true;

                    
                    if (running && time % GameTime.HoursPerDay == 0)
                    {
                        int dayChange = day.SatisfactionChange(admin);
                        ui.ShowReport(GameTime.DayName(time - 1) + " napi riport",
                                      day.Closed(stats), day.Expired(stats),
                                      dayChange, Period.ClosingText(dayChange));
                        day = new Period(stats, admin);

                       
                        if (time == GameTime.WeekEnd)
                        {
                            int weekChange = week.SatisfactionChange(admin);
                            ui.ShowReport("Heti összesítés",
                                          week.Closed(stats), week.Expired(stats),
                                          weekChange, Period.ClosingText(weekChange));
                        }
                    }
                }
            }

            
            Console.WriteLine();
            if (fired)
            {
                ui.ShowMessage(Texts.Fired);
            }
            else if (quit)
            {
                ui.ShowMessage(Texts.QuitText);
            }
            else
            {
                ui.ShowMessage(EndRules.GetRating(admin.Satisfaction));
            }

            ui.ShowSummary(admin, stats);

            Console.WriteLine("Nyomj meg egy billentyűt a kilépéshez.");
            Console.ReadKey(true);
        }
    }
}