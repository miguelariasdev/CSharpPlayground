namespace Playground.Lib;

public delegate void Print(string value);

public class Delegates
{
    public void PrintScreen(string v)
    {
        Console.WriteLine(v);
    }

    public void DelegateExample()
    {
        Print printDelegate = new Print(PrintScreen);

        printDelegate("Text to print");
    }
}
