using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade__4
{
    internal class Program
    {
        static void Main(string[] args)
        { }
            class Parque
        {
            static void Main()
            {
            
                bool temIdadePermitida = true;     
                bool temAlturaPermitida = false;   
                bool estaComResponsavel = true;    
                bool estaDoente = false;           

               
                bool podeEntrar = !estaDoente && (temIdadePermitida && temAlturaPermitida || estaComResponsavel);

               
                bool apenasComResponsavel = !estaDoente && estaComResponsavel && !(temIdadePermitida && temAlturaPermitida);

              
                bool entradaNegadaPorDoenca = estaDoente;

               
                Console.WriteLine("Pode entrar na montanha-russa? " + podeEntrar);
                Console.WriteLine("Entrada garantida apenas por estar com responsável? " + apenasComResponsavel);
                Console.WriteLine("Entrada negada por estar doente? " + entradaNegadaPorDoenca);

                Console.WriteLine("Pressione qualquer tecla para encerrar...");
                Console.ReadKey();
            }
        }
    }
    }
