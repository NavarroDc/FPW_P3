using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Carniceria.Models
{
    public class Producto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un proveedor principal...")]
        [Display(Name = "Proveedor principal")]
        public Guid ProveedorPrincipalId { get; set; }

        [Required(ErrorMessage = "Debe escribir el código del producto...")]
        [StringLength(20, MinimumLength = 1, ErrorMessage = "El código del producto debe tener entre 1 y 20 caracteres")]
        [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "El código del producto solo debe tener letras y números sin espacios")]
        [Display(Name = "Código del producto")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe escribir el nombre del producto...")]
        [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre del producto debe tener entre 3 y 80 caracteres")]
        [RegularExpression(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = "El nombre solo permite caracteres alfanuméricos y espacios.")]
        [Display(Name = "Nombre del producto")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar la categoría del producto...")]
        [Display(Name = "Categoría")]
        public byte CategoriaId {  get; set; }

        [Required(ErrorMessage = "Debe seleccionar la unidad de medida del producto...")]
        [Display(Name = "Unidad de medida")]
        public byte UnidadMedidaId { get; set; }

        [Required(ErrorMessage = "Debe escribir el precio de por la unidad de medida...")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0 o un valor válido...")]
        [DisplayFormat(DataFormatString = "{0:C0}", ApplyFormatInEditMode = false)]
        [Display(Name = "Precio por unidad de medida")]
        public decimal PrecioPorUnidadMedida { get; set; }

        [Required(ErrorMessage = "Debe escribir la existencia actual del producto...")]
        [Range(0, double.MaxValue, ErrorMessage = "La existencia actual debe ser igual o mayor a cero...")]
        [Display(Name = "Existencia actual")]
        public decimal ExistenciaActual {  get; set; }

        [Required(ErrorMessage = "Debe escribir la existencia mínima del producto...")]
        [Range(0, double.MaxValue, ErrorMessage = "La existencia mínima debe ser igual o mayor a cero...")]
        [Display(Name = "Existencia mínima")]
        public decimal ExistenciaMinima { get; set; }
    }
}