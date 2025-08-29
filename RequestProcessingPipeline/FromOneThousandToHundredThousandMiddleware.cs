namespace RequestProcessingPipeline
{
    public class FromOneThousandToHundredThousandMiddleware
    {
        private readonly RequestDelegate _next;

        public FromOneThousandToHundredThousandMiddleware(RequestDelegate next) => this._next = next;

        public async Task Invoke(HttpContext context)
        {
            string? token = context.Request.Query["number"];
            try
            {
                int number = Convert.ToInt32(token);
                number = Math.Abs(number);

                if (number < 1000 || number > 100000)
                {
                    await _next.Invoke(context);
                }
                else if (number == 100000)
                {
                    await context.Response.WriteAsync("Your number is one hundred thousand");
                }
                else
                {
                    int thousands = number / 1000;
                    int remainder = number % 1000;
                    await _next.Invoke(context);
                    string? thousandsInWords = context.Session.GetString("number");

                    string result = thousandsInWords + " thousand";

                    if (remainder > 0)
                    {
                        await _next.Invoke(context);
                        string? remainderInWords = context.Session.GetString("number");
                        result += " " + remainderInWords;
                    }

                    await context.Response.WriteAsync("Your number is " + result);
                }
            }
            catch (Exception)
            {
                await context.Response.WriteAsync("Incorrect parameter");
            }
        }
    }
}