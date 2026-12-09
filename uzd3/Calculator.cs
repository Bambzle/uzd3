namespace ZhurnaluIerakstitajs;

// Klase Calculator nodrošina pamata aritmētiskās operācijas un reģistrē rezultātus.
public class Calculator
{
    private readonly ILogger _logger;

    public Calculator(ILogger logger)
    {
        _logger = logger;
    }

    public int Add(int a, int b)
    {
        int result = a + b;
        _logger.Log($"{a} + {b} = {result}");
        return result;
    }
}