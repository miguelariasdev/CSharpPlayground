using System.Reflection;

namespace Playground.Lib;

public class RefAndOut
{
    int numero = 0;

    public void DuplicateRefNumber(ref int numberRef)
    {
        numberRef = numberRef * 2;
    }

    public void CalculateTheArea(int radio, out int area)
    {
        area = (int)(Math.PI * radio * radio);
    }
}
