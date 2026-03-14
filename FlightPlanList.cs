using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlanList
    {
        FlightPlan[] vector = new FlightPlan[10];
        int number = 0;

        // añadir un nuevo flightplan 
        public int AddFlightPlan(FlightPlan p)
        {
            if (number == 10)
            {
                return -1;
            }

            else
            {
                vector[number] = p; // guardamos en la posicion number p
                number++;
                return 0; // todo correcto yo que me alegro
            }
        }



        // devuelve flight plan
        public FlightPlan GetFlightPlan(int i)
        {
            if (i < 0 || i >= number)  //// solo son validos los i entre 0 i number
            { return null; }

            else
            { return vector[i]; }

        }

        public void Mover(int tiempo)
        {
            int i = 0;

            while (i < number)
            {
                vector[i].Mover(tiempo);
                i++;
            }
        }

        public void EscribeConsola()
        {
            int i = 0;

            while (i < number)
            {
                vector[i].EscribeConsola();
                i++;
            }
        }

    
    }
}
