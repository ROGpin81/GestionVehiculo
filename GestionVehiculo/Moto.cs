using System;

namespace GestionVehiculos
{
    public class Moto : Vehiculo
    {
        public int Cilindraje { get; set; }
        public bool TieneMaletero { get; set; }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Cilindraje: {Cilindraje} cc");
            Console.WriteLine($"¿Tiene maletero?: {(TieneMaletero ? "Si" : "No")}");
        }
    }
}
