using Quartz;

namespace EcommerceBackgroudDemo.Jobs
{
    public class ReportJob : IJob
    {
        public Task Execute(
IJobExecutionContext context)
        {

            Console.WriteLine(
            "Generating daily report"
            );


            return Task.CompletedTask;
        }
    }
}
