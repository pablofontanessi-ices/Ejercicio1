using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaClases
{
    public abstract class Sensor
    {
        protected static Random random = new Random();
        public string Ubicacion {  get; set; }

        public Sensor(string pUbicacion) {
            
            this.Ubicacion = pUbicacion;
        }

        public virtual void LeerValor() { }
    }
}
