using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaClases
{
    public class SensorTemperatura : Sensor
    {
        public SensorTemperatura(string pUbicacion): base(pUbicacion) {
        
        }
        public override void LeerValor()
        {
            Console.WriteLine($"La tempreratura en {this.Ubicacion} es {random.Next(-10,50)}");
        }
        
    }
}
