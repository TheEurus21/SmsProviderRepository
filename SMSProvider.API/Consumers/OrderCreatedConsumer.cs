using FoodOrder.Contracts.Events;
using MassTransit;
using System;
namespace SMSProvider.API.Consumers
{
    public class OrderCreatedConsumer: IConsumer<OrderCreated>
    {
        public Task Consume(ConsumeContext<OrderCreated> context)
        {
            var msg=context.Message;
            string time = msg.ReadyBy.ToString("hh:mm tt");
            Console.WriteLine($"{msg.PhoneNumber} your order has been registered. Be ready by {time}"); 
            return Task.CompletedTask;
        }
    }
}
