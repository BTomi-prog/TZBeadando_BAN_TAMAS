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
                    Ticket newTicket = TicketFactory.TrySpawn(time, random);
                    if (newTicket != null)
                    {
                        tickets.Add(newTicket);
                        ui.ShowNewTicket(newTicket);
                    }
                    newHour = false;
                }

                
                List<Ticket> sorted = tickets
                    .Where(t => t != intern.Current)
                    .OrderBy(t => t.Deadline)
                    .ThenByDescending(t => t.Priority)
                    .ToList();

                
                List<Ticket> candidates = sorted.Where(t => intern.CanTake(t)).ToList();
                bool canHandOver = candidates.Count > 0;

                ui.ShowStatus(admin, time, tickets.Count);
                int choice = ui.ShowMenu(sorted, time, intern.Current, canHandOver);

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
                else if (choice == sorted.Count + 3)
                {
                    
                    int pick = ui.AskInternTicket(candidates, time);
                    if (pick <= candidates.Count)
                    {
                        Ticket given = candidates[pick - 1];
                        intern.Give(given);
                        ui.ShowMessage("Átadtad a gyakornoknak: " + given.Title);
                    }
                }
                else
                {
                    
                    Ticket ticket = sorted[choice - 1];
                    ticket.Work();

                    if (ticket.IsClosed)
                    {
                        admin.ChangeSatisfaction(ticket.Reward);
                        stats.RecordClosed(ticket);
                        tickets.Remove(ticket);
                        ui.ShowMessage(Texts.DoneTexts[random.Next(Texts.DoneTexts.Length)] +
                                       " +" + ticket.Reward + " elégedettség");
                    }
                    else
                    {
                        ui.ShowMessage(Texts.WorkTexts[random.Next(Texts.WorkTexts.Length)] +
                                       " Még " + ticket.RemainingWork + " óra munka van vele.");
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