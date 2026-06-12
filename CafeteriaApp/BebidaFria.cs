using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaApp
{
    internal class BebidaFria : Bebida
    {
        protected int CantidadHielos;
        public int cantidadHielos
        {
            get { return CantidadHielos; }
            set { CantidadHielos = value; }
        }
        public BebidaFria(string _nombre,string _tamaño, float _precio, int _cantidadHielos):base(_nombre, _tamaño ,_precio)
        {
            CantidadHielos = _cantidadHielos;
        }
        public override string Preparar()
        {
            return base .Preparar() + "hielos:"+ CantidadHielos;
        }

        
    }
    

}
