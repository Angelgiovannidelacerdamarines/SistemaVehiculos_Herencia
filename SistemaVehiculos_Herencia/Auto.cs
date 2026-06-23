using System;

namespace SistemaVehiculos_Herencia
{
    // HERENCIA: Auto hereda de Vehiculo
    public class Auto : Vehiculo
    {
        private bool IncluyeSeguroPremium { get; set; }

        // El constructor envía los datos al padre usando "base"
        public Auto(string marca, string modelo, double tarifaBase, bool seguro)
            : base(marca, modelo, tarifaBase)
        {
            this.IncluyeSeguroPremium = seguro;
        }

        // POLIMORFISMO (Override): Fórmula específica para los autos
        public override double CalcularCostoRenta(int diasRenta)
        {
            double costoTotal = TarifaBaseDia * diasRenta;

            // Si tiene seguro, suma $150 extra por día
            if (IncluyeSeguroPremium)
            {
                costoTotal += (150.0 * diasRenta);
            }
            return costoTotal;
        }
    }
}