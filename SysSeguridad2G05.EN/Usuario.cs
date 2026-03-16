using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Text;

namespace SysSeguridad2G05.EN
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Rol")]
        [Required(ErrorMessage = "El rol es obligatorio")]
        [Display(Name = "Rol")]
        public int IdRool { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(40,ErrorMessage ="Maximo 40 letras, no sea burro")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El Apellido es obligatorio")]
        [StringLength(40, ErrorMessage = "Maximo 40 letras, no sea burro")]
        [Display(Name = "Nombre")]
        public string Apellido { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(200, ErrorMessage = "Maximo 200 letras, no sea burro")]
        public string Login { get; set; }
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(100, ErrorMessage = "Maximo 100 letras, no sea burro")]
        [Display(Name = "Contraseña")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required(ErrorMessage ="El estado es obligatorio")]
        public byte Estatus { get; set; }
        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; }
        public Rol Rol { get; set; }
        [NotMapped]
        public int Top_Aux { get; set; }
        [Required(ErrorMessage = "Confirmar password  es obligatorio")]
        [StringLength(100, ErrorMessage = "Maximo 100 letras, no sea burro")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar Contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
        [NotMapped]
        public string ConfirmaPassword_aux { get; set; }

    }
    public enum UsuarioEstatus
    {
        Inactivo = 2,
        Activo = 1
    }
}
