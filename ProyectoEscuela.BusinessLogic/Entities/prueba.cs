using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationCore.Entities
{
    public class Prueba1 : IPrueba
    {
        public int Contador { get; private set; }

        public void Caluclar()
        {
            Contador++;
        }
    }


    public class Prueba2 : IPrueba, IPruebaRest
    {
        public int Contador { get; private set; }

        public void Caluclar()
        {
            Contador--;
        }

        public void Reset()
        {
            Contador=0;
        }
    }


    public interface IPrueba
    {
        void Caluclar();
     
    }

    public interface IPruebaRest
    { 
        void Reset();
    }


    public class CalcularPrueba
    {
        private IPrueba _prueba;

        public CalcularPrueba(IPrueba prueba)
        {
            _prueba= prueba;
        }


        public void Caluclar()
        {
            _prueba.Caluclar();
        }


        public void Iniciar()
        {

            var prueba1 = new Prueba1();
            var prueba2 = new Prueba2();

            var proceso= new CalcularPrueba(prueba2);


        }
    }







}
