namespace RequestProcessingPipeline
{
    public class FromOneHundredToThousandMiddleware
    {
        private readonly RequestDelegate _next;

        public FromOneHundredToThousandMiddleware(RequestDelegate next) => this._next = next;

        public async Task Invoke(HttpContext context)
        {
            string? token = context.Request.Query["number"];
            try
            {
                int number = Convert.ToInt32(token);
                number = Math.Abs(number);

                if (number < 101 || number > 999)
                {
                    await _next.Invoke(context);
                }
                else
                {
                    string[] Ones = { "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
                    int hundreds = number / 100;
                    int remainder = number % 100;
                    string result = Ones[hundreds - 1] + " hundred";

                    if (remainder == 0)
                    {
                        await context.Response.WriteAsync("Your number is " + result);
                    }
                    else
                    {
                        await _next.Invoke(context);
                        string? remainderInWords = context.Session.GetString("number");

                        await context.Response.WriteAsync("Your number is " + result + " " + remainderInWords);
                    }
                }
            }
            catch (Exception)
            {
                await context.Response.WriteAsync("Incorrect parameter");
            }
        }
    }
}