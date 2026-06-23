using System;

namespace SistemaVehiculos_Herencia
{
    // HERENCIA: Motocicleta hereda de Vehiculo
    public class Motocicleta : Vehiculo
    {
        private int Cilindraje { get; set; }

        public Motocicleta(string marca, string modelo, double tarifaBase, int cilindraje)
            : base(marca, modelo, tarifaBase)
        {
            this.Cilindraje = cilindraje;
        }

        // POLIMORFISMO (Override): Fórmula específica para las motos
        public override double CalcularCostoRenta(int diasRenta)
        {
            double costoTotal = TarifaBaseDia * diasRenta;

            // Si la moto es de alto cilindraje, cobra una tarifa de riesgo única
            if (Cilindraje >= 600)
            {
                costoTotal += 500.0; // Cuota fija de riesgo
            }
            return costoTotal;
        }
    }
}
