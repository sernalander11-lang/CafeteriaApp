using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaApp
{
    internal class Bebidacaliente : Bebida
    {
        protected float Temperatura;
        public float temperatura
        {
            get { return Temperatura; }
            set { Temperatura = value; }
        }
        public Bebidacaliente(string _nombre, string _tamaño, float _precio, float _temperatura): base (_nombre, _tamaño,_precio)
        {
            Temperatura= _temperatura;
        }
        public override string Preparar()
        {
            return base.Preparar()+ "temperatura es " + Temperatura;
        }
    }
}
