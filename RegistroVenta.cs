using System;

namespace Programa8_RadixSortVentas
{
    public class RegistroVenta
    {
        public int Folio { get; set; }
        public string Descripcion { get; set; }
        public decimal Monto { get; set; }

        public RegistroVenta(int folio, string descripcion, decimal monto)
        {
            Folio = folio;
            Descripcion = descripcion;
            Monto = monto;
        }

        public override string ToString()
        {
            return $"Folio: {Folio,-6} | Descripción: {Descripcion,-24} | Monto: {Monto,10:C2}";
        }
    }
}