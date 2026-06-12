using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaApp
{
    internal class Licuados : Bebida
    {
        protected string Fruta;
        public string fruta
        {
            get { return Fruta; }
            set { Fruta = value; }
        }
        public Licuados(string _nombre, string _tamaño, float _precio, string _fruta): base(_nombre, _tamaño, _precio)
        {
            Fruta = _fruta;
        }
        public override string Preparar()
        {
            return base.Preparar()+ "la fruta es " + Fruta;
        }
    }
}
