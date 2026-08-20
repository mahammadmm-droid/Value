enum Currecy
{
    USD,
    EUR,
    Try
}
class ExchangeValue
{
    public double Azn {  get; set; }

    public double Exchange(Enum currecy, double azn)
    {
        if (currecy is not Currecy)
        {
            return 0;
        }
        Currecy selectedCurrecy = (Currecy)currecy;
        switch (selectedCurrecy)
        {
            case Currecy.USD:
                return azn * 0.59;
            case Currecy.EUR:
                return azn * 0.55;
            case Currecy.Try:
                return azn * 0.47;
            default:
                return 0;

        }
    }
    
}
class Program
{
    static void Main()
    {
        ExchangeValue exchange= new ExchangeValue();
        double result = exchange.Exchange(Currecy.USD, 6);
        Console.WriteLine(result);
    }
}