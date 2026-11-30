using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Carniceria.Models
{
    public class Factura
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        // Generado automáticamente 
        public string NumeroFactura { get; set; } = string.Empty;

        [Display(Name = "Fecha y hora de emisión")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime FechaHoraEmision { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe seleccionar un cliente...")]
        [Display(Name = "Cliente")]
        public Guid ClienteId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un empleado...")]
        [Display(Name = "Empleado")]
        public Guid EmpleadoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el método de pago...")]
        [Display(Name = "Método de pago")]
        public byte MetodoPagoId { get; set; }

        [Required(ErrorMessage = "Debe escribir el porcentaje de descuento...")]
        [Range(0, 25, ErrorMessage = "El porcentaje debe ser un valor entre 0 y 25")]
        [Display(Name = "Porcentaje de descuento")]
        public decimal PorcentajeDescuento { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el estado de la factura...")]
        [Display(Name = "Estado")]
        public byte EstadoId { get; set; } = 1; // Valor por defecto

        public List<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();

        // Cálculos automáticos
        public decimal Subtotal { get; set; }
        public decimal MontoDescuento { get; set; }
        public decimal BaseGravable { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
    }
}