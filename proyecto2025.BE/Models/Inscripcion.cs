using proyecto2025.BE.Models;
using System.Text.Json.Serialization;

namespace Proyecto2025.BE.Models
{
    public class Inscripcion
    {
        public int Id { get; set; }

        public int AlumnoId { get; set; }

        public Alumno? Alumno { get; set; }

        public int MateriaId { get; set; }

        public Materia? Materia { get; set; }
    }
}