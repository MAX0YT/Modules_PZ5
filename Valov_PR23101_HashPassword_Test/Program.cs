using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HashClasses;

namespace Valov_PR23101_HashPassword_Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var str = "Hello world!";
            Console.WriteLine(Hash.HashPassword(str));
        }
    }
}
