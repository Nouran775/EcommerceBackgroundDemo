namespace EcommerceBackgroudDemo.Background
{
    public class StockCheckerService:BackgroundService
    {
        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {

            while (!stoppingToken.IsCancellationRequested)
            {

                Console.WriteLine(
                    "Checking products stock..."
                );


                await Task.Delay(
                    TimeSpan.FromSeconds(10)
                );

            }

        }
    }
}
