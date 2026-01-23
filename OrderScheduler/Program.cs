using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OrderSchduler.Application.Features.Itinerary;
using System;
using System.Threading.Tasks;

namespace OrderScheduler
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices();

            var mediator = host.Services.GetRequiredService<IMediator>();

            while (true)
            {
                Console.WriteLine("Order scheduler");
                Console.WriteLine("1) Orders");
                Console.WriteLine("2) Quit");
                Console.WriteLine("3) Hello world");
                Console.Write("Select option: ");

                var input = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (input)
                {
                    case "1":
                        await ShowOrdersAsync(mediator);
                        break;
                    case "2":
                    case "q":
                    case "Q":
                        return;
                    case "3":
                        Console.WriteLine("Hello world");
                        break;
                    default:
                        Console.WriteLine($"Invalid option: '{(string.IsNullOrEmpty(input) ? "<empty>" : input)}'.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        private static async Task ShowOrdersAsync(IMediator mediator)
        {
            var itineraryQuery = new GetItineraryListQuery();
            var itineraries = await mediator.Send(itineraryQuery);

            itineraries.ForEach(d =>
            {
                Console.WriteLine(d.ToString());
                d.Orders.ForEach(o => Console.WriteLine(o.ToString()));
                Console.WriteLine();
            });
        }
    }
}