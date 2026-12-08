using System;
using System.Collections.Generic;
using System.Text;

namespace OopFundamentals;

public class Triangle
{
    public int Base { get; set; }
    public int Height { get; set; }

    public Triangle()
    {
        
    }

    public Triangle(int baseIn, int heightIn)
    {
        Base = baseIn;
        Height = heightIn;
    }

    public int Area
    {
        get
        {
            return (Base * Height) / 2;
        }
    }

    public int CalculateArea()
    {
        return (Base * Height) / 2;
    }


}
