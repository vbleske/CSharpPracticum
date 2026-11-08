using PersonalDataBank.Models;

namespace PersonalDataBank.Data;

public interface IClientRepository
{
    IReadOnlyList<ClientStatus> GetStatuses();
    IReadOnlyList<Client> GetAll();
    long Insert(Client client);
    void Update(Client client);
    void Delete(long id);
}
