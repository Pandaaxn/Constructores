using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructores
{
    internal class Program
    {
        

        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            bool entrar = Loggin();
            if (entrar)
            {
                while (true)
                {
                    switch (Menu())
                    {
                        case EnumMenu.Consultar:
                            break;
                        case EnumMenu.Depositar:
                            break;
                        case EnumMenu.Retirar:
                            break;
                        case EnumMenu.Salir:
                            break;

                    }
                    
                }
            }
        }
        public enum EnumMenu
        { 
            Consultar=1,Depositar,Retirar,Salir
        }
        static EnumMenu Menu()
        {
            Console.WriteLine("1) Cosultar");
            Console.WriteLine("2) Depositar");
            Console.WriteLine("3) Retirar");
            Console.WriteLine("4) salir");

            EnumMenu opc =(EnumMenu)Convert.ToInt32(Console.ReadLine());
            return opc;
        
        }
        static bool Loggin()
        {
            Console.WriteLine("Dame PIN");
            string pin = Console.ReadLine();
            if (pin == "1234")
                return true;
            else return false;
        }
    }
}
