using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4._1
{
    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer CreateComputer()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i3-12100 (офисный)")
                .WithRAM(8)
                .WithGPU("Встроенная графика Intel UHD 730")
                .WithComponent("Клавиатура офисная")
                .WithComponent("Мышь оптическая")
                .WithComponent("Монитор 24\"")
                .WithComponent("Коврик для мыши")
                .Build();
        }
    }
}
