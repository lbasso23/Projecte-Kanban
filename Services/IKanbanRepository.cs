using System.Collections.Generic;
using ProjecteKanban.Models;

namespace ProjecteKanban.Services
{
    public interface IKanbanRepository
    {
        // Consultes
        List<ColumnaEstat> ObtenirColumnes();
        List<Tasca> ObtenirTasques();
        List<Responsable> ObtenirResponsables();

        // Gestió de tasques
        void AfegirTasca(Tasca tasca);
        void ActualitzarTasca(Tasca tasca);
        void EliminarTasca(int tascaId);
        bool MoureTasca(int tascaId, int novaColumnaId);

        // Gestió de responsables
        void AfegirResponsable(Responsable responsable);
        bool EliminarResponsable(int responsableId);
    }
}
