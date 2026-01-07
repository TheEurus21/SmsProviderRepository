using MassTransit;
using FoodOrder.Contracts.Commands;

namespace SMSProvider.API.Consumers
{
    public class SendSmsConsumer:IConsumer<SendSms>
    {
        public async Task Consume(ConsumeContext<SendSms> context)
        {
            Console.WriteLine($"Sending sms{context.Message.PhoneNumber}");
            Console.WriteLine($"Message:{context.Message.Message}");
            await Task.Delay(200);
        }
    }
}
