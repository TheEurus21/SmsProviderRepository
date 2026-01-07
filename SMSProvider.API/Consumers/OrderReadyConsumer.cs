using FoodOrder.Contracts.Events;
using MassTransit;

namespace SMSProvider.API.Consumers
{
    public class OrderReadyConsumer :IConsumer<OrderReady>
    {
        public Task Consume(ConsumeContext<OrderReady> context)
        {
            var msg = context.Message;
            Console.WriteLine($"{msg.PhoneNumber}Your order is ready. Come pick it up");
            return Task.CompletedTask;
        }
    }
}
