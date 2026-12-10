using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp2;

internal class Class1:ConsoleApp1.Class2
{
    void test2()
    {
        Factorial(number: 5);
        Max(numbers:new double[] { 2, 5, 5, 8, 9 });
        Min(numbers:new double[] {2,5,5,8,9});
        Sum(numbers:new double[] { 2, 5, 5, 8, 9 });


    }
}
