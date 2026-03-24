using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4._1
{
    public class HomeComputerFactory : IComputerFactory
    {
        public Computer CreateComputer()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i5-13400 (домашний)")
                .WithRAM(16)
                .WithGPU("NVIDIA RTX 3060 12GB")
                .WithComponent("Wi-Fi адаптер")
                .WithComponent("Bluetooth адаптер")
                .WithComponent("Картридер USB-C")
                .WithComponent("Веб-камера HD")
                .Build();
        }
    }
}
