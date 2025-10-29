using RegistroComunitario.Models;
using System.Collections.Generic;
using System.Linq;

namespace RegistroComunitario.Repositories
{
    public class ParticipanteRepository
    {
        private static readonly List<Participante> participantes = new List<Participante>();

        public void Agregar(Participante participante)
        {
            participantes.Add(participante);
        }

        public List<Participante> ObtenerTodos()
        {
            return participantes.ToList();
        }

        public void Limpiar()
        {
            participantes.Clear();
        }
    }
}
