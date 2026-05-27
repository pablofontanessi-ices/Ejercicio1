using BibliotecaClases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoConsola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Sensor> ListaSensores = new List<Sensor>();

            SensorHumedad sensorHumedad1 = new SensorHumedad("Cocina");
            SensorHumedad sensorHumedad2 = new SensorHumedad("Baño");
            SensorTemperatura sensorTemperatura1 = new SensorTemperatura("Cocina");
            
            ListaSensores.Add(sensorHumedad1);
            ListaSensores.Add(sensorHumedad2);
            ListaSensores.Add(sensorTemperatura1);
            ListaSensores.Add(new SensorTemperatura("Baño"));

            foreach (Sensor item in ListaSensores)
            {
                item.LeerValor();
            }



        }
    }
}
