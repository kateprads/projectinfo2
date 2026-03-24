using System;
using System.Windows.Forms;
using FlightLib;

namespace InterfazGrafica
{
    public partial class Principal : Form
    {
        FlightPlanList lista;
        double distanciaSeguridad;
        double tiempoCiclo;

        public Principal()
        {
            InitializeComponent();
        }

        private void datosDePlanesDeVueloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormularioPlanesVuelo formulario = new FormularioPlanesVuelo();
            formulario.ShowDialog();
            lista = formulario.GetFlightPlanList();
        }

        private void parámetrosDeSimulaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormularioParametrosSimulacion formulario = new FormularioParametrosSimulacion();

            formulario.ShowDialog();

            distanciaSeguridad = formulario.GetDistanciaSeguridad();
            tiempoCiclo = formulario.GetTiempoCiclo();
        }

        private void iniciarSimulaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lista == null)
            {
                MessageBox.Show("Primero debes introducir los planes de vuelo");
                return;
            }

            // Comprobar si habrá conflicto antes de iniciar
            if (HayConflictoFuturo())
            {
               
                
                 ResolverConflicto();
               
            }

            FormularioSimulacion f = new FormularioSimulacion();
            f.SetFlightPlanList(lista);
            f.SetDistanciaSeguridad(distanciaSeguridad);
            f.SetTiempoCiclo(tiempoCiclo);
            f.ShowDialog();
        }

        private bool HayConflictoFuturo()
        {
            FlightPlan v1 = lista.GetFlightPlan(0);
            FlightPlan v2 = lista.GetFlightPlan(1);

            if (v1 == null || v2 == null) return false;

            // Crear copias para simular sin modificar los originales
            FlightPlan copia1 = new FlightPlan(
                v1.GetId(),
                v1.GetCurrentPosition().GetX(),
                v1.GetCurrentPosition().GetY(),
                v1.GetFinalPosition().GetX(),
                v1.GetFinalPosition().GetY(),
                v1.GetVelocidad());

            FlightPlan copia2 = new FlightPlan(
                v2.GetId(),
                v2.GetCurrentPosition().GetX(),
                v2.GetCurrentPosition().GetY(),
                v2.GetFinalPosition().GetX(),
                v2.GetFinalPosition().GetY(),
                v2.GetVelocidad());

            int maxCiclos = 500;
            int i = 0;

            while (i < maxCiclos)
            {
                if (copia1.Conflicto(copia2, distanciaSeguridad))
                {
                    return true;
                }
                copia1.Move(tiempoCiclo);
                copia2.Move(tiempoCiclo);
                i++;
            }

            return false;
        }

        private void ResolverConflicto()
        {
            FlightPlan v2 = lista.GetFlightPlan(1);
            double velocidadOriginal = v2.GetVelocidad();
            double nuevaVelocidad = velocidadOriginal;

            while (HayConflictoConVelocidad(nuevaVelocidad) && nuevaVelocidad > 1)
            {
                nuevaVelocidad = nuevaVelocidad - 1;
            }

            if (nuevaVelocidad > 1)
            {
                DialogResult respuesta = MessageBox.Show(
                    "Los vuelos entrarán en conflicto.\n\n" +
                    "Se propone cambiar la velocidad de " + v2.GetId() +
                    " de " + velocidadOriginal + " a " + nuevaVelocidad +
                    ".\n\n¿Deseas aplicar el cambio?",
                    "Conflicto detectado",
                    MessageBoxButtons.YesNo);

                if (respuesta == DialogResult.Yes)
                {
                    v2.SetVelocidad(nuevaVelocidad);
                }
            }
            else
            {
                MessageBox.Show("No se ha podido resolver el conflicto automáticamente");
            }
        }

        private bool HayConflictoConVelocidad(double velocidadV2)
        {
            FlightPlan v1 = lista.GetFlightPlan(0);
            FlightPlan v2 = lista.GetFlightPlan(1);

            FlightPlan copia1 = new FlightPlan(
                v1.GetId(),
                v1.GetCurrentPosition().GetX(),
                v1.GetCurrentPosition().GetY(),
                v1.GetFinalPosition().GetX(),
                v1.GetFinalPosition().GetY(),
                v1.GetVelocidad());

            FlightPlan copia2 = new FlightPlan(
                v2.GetId(),
                v2.GetCurrentPosition().GetX(),
                v2.GetCurrentPosition().GetY(),
                v2.GetFinalPosition().GetX(),
                v2.GetFinalPosition().GetY(),
                velocidadV2);

            int maxCiclos = 500;
            int i = 0;

            while (i < maxCiclos)
            {
                if (copia1.Conflicto(copia2, distanciaSeguridad))
                {
                    return true;
                }
                copia1.Move(tiempoCiclo);
                copia2.Move(tiempoCiclo);
                i++;
            }

            return false;
        }
    }
}