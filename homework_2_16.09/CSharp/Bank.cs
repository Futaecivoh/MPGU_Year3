using System;
namespace Composition
{

public class Bank
{
    public string Name {get; init;}
    public int OverallIncome {get; init;}

     public Bank(string name, int overallIncome)
        {
            Name = name;
            OverallIncome = overallIncome;
            clients = new Client[MaxGroupSize];
            clientsCount = 0;
        }

        public void AddClient(Client client)
        {
            if (clientsCount < clients.Length)
                clients[clientsCount++] = client;
            else
                throw new InvalidOperationException(GroupIsFullError);
        }

        public void RemoveClient(Client client)
        {
            var index = Array.IndexOf(clients, client);
            if (index < 0) return;

            for (var i = index + 1; i < clientsCount; i++)
                clients[i - 1] = clients[i];
            --clientsCount;
        }

        public int GetClientsCount()
        {
            return clientsCount;
        }

        public Client GetClient(int index)
        {
            if (index < clientsCount)
                return clients[index];
            else
                throw new InvalidOperationException(ClientNotExistsError);
        }

        public override string ToString()
        {
            return $"Банк: {Name}, клиентов: {clientsCount}";
        }
        
    private readonly Client[] clients;
    private const int MaxGroupSize = 100;
    private int clientsCount;
    private const string GroupIsFullError = "Group is full";
    private const string ClientNotExistsError = "Clients doesn't exist";
}
}
