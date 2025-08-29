namespace RequestProcessingPipeline
{
    public static class FromHundredExtension
    {
        public static IApplicationBuilder UseFromOneThousandToHundredThousandMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<FromOneThousandToHundredThousandMiddleware>();
        }
        public static IApplicationBuilder UseFromOneHundredToThousandMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<FromOneHundredToThousandMiddleware>();
        }
    }
}
