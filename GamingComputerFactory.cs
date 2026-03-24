using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4._1
{
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer CreateComputer()
        {
            return new ComputerBuilder()
                .WithCPU("AMD Ryzen 7 7800X3D (игровой)")
                .WithRAM(32)
                .WithGPU("NVIDIA RTX 4080 Super 16GB")
                .WithComponent("Мышь игровая RGB")
                .WithComponent("Клавиатура механическая")
                .WithComponent("Наушники игровые 7.1")
                .WithComponent("Коврик большой")
                .WithComponent("Охлаждение жидкостное")
                .Build();
        }
    }
}
