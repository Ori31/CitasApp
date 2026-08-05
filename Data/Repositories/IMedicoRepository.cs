using CitasApp.Models;

namespace CitasApp.Data.Repositories;

public interface IMedicoRepository
{
    IEnumerable<Medico> GetAll();
    Medico? GetById(int id);
    void Add(Medico medico);
}
