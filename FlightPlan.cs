using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlan
    {
        // Atributos

        string id; // identificador
        Position initialPosition; //posición inical 
        Position currentPosition; // posicion actual
        Position finalPosition; // posicion final
        double velocidad;

        // Constructures
        public FlightPlan(string id, double cpx, double cpy, double fpx, double fpy, double velocidad)
        {
            this.id = id;
            this.initialPosition = new Position(cpx, cpy);
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.velocidad = velocidad;
        }

        // Metodos

        public void SetVelocidad(double velocidad) // GUARDAR ATRIBUTOS
        // setter del atributo velocidad
        { this.velocidad = velocidad; }
        public double GetVelocidad()
        { return velocidad; }

        public string GetId()
        { return id; }

        public void SetId(string id)
        { this.id = id; }

        public Position GetCurrentPosition()
        { return currentPosition; }

        public void SetCurrentPosition(Position p)
        { this.currentPosition = p; }

        public Position GetFinalPosition()
        { return finalPosition; }

        public void SetFinalPosition(Position p)
        { this.finalPosition = p; }

        public Position GetInitialPosition()
        { return initialPosition; }


        public void Move(double tiempo)
        // Mueve el vuelo a la posición correspondiente a viajar durante el tiempo que se recibe como parámetro
        {
            //Calculamos la distancia recorrida en el tiempo dado
            double distancia = tiempo * this.velocidad / 60;

            //Calculamos las razones trigonométricas
            double hipotenusa = Math.Sqrt((finalPosition.GetX() - currentPosition.GetX()) * (finalPosition.GetX() - currentPosition.GetX()) + (finalPosition.GetY() - currentPosition.GetY()) * (finalPosition.GetY() - currentPosition.GetY()));
            double coseno = (finalPosition.GetX() - currentPosition.GetX()) / hipotenusa;
            double seno = (finalPosition.GetY() - currentPosition.GetY()) / hipotenusa;

            //Caculamos la nueva posición del vuelo
            double x = currentPosition.GetX() + distancia * coseno;
            double y = currentPosition.GetY() + distancia * seno;


            // modificar mover vuelo para que no se pase del destino
            Position nextPosition = new Position(x, y);

            // comprobar que la distancia de la lpos. actual a la final es mas grande que la hipotenusa
            if (currentPosition.Distancia(nextPosition) < hipotenusa)
            {
                currentPosition = nextPosition;
            }
            else
            {
                currentPosition = finalPosition;
            }

        }

        // metodo que nos diga si un vuelo ha llegado a su destino
        // tiene que ser consultable y ejecutable
        public bool HasArrived()
        {
            bool resultado = false;
            // comprobamos si la posición actual y la posición final  son las mismas
            if (currentPosition.Distancia(finalPosition) < 0.1)
                resultado = true; //si que se cumple

            return resultado;

        }
        public void Restart()
        {
            this.currentPosition = new Position(initialPosition.GetX(), initialPosition.GetY());

        }

        public double Distance(FlightPlan plan)
        {
            return this.currentPosition.Distancia(plan.currentPosition);
        }

        // metodo que detecte el conflicto entre dos flightplans (revisa que un flightplan este cercano a otro)
        public bool Conflicto(FlightPlan b, double distanciaSeguridad) //  esta en conflicto o no (true or false)
        {
            bool conflicto = false;

            if (this.currentPosition.Distancia(b.currentPosition) < distanciaSeguridad)
                conflicto = true;

            return conflicto;
        }

        
        public void EscribeConsola()
        // escribe en consola los datos del plan de vuelo
        {
            Console.WriteLine("******************************");
            Console.WriteLine("Datos del vuelo: ");
            Console.WriteLine("Identificador: {0}", id);
            Console.WriteLine("Velocidad: {0}", velocidad);
            Console.WriteLine("Posición actual: ({0:F2},{1:F2})", currentPosition.GetX(), currentPosition.GetY()); //F2 para coger solo 2 decimales --> // buscra como escribir datos reales con solo dos decimales

            // solo queremos ejecutar esta línea si se cumple la condicion de que el vuelo esta en destino
            if (this.HasArrived())
                Console.WriteLine("Ha llegado a su destino");


            Console.WriteLine("******************************");
        }
    }
}