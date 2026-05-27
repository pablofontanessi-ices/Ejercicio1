using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaClases
{
    public class SensorHumedad : Sensor
    {
        public SensorHumedad(string pUbicacion) : base(pUbicacion)
        {

        }

        public override void LeerValor()
        {
            Console.WriteLine($"La humedad en {this.Ubicacion} es {random.Next(0,50)}");
        }
    }
}
