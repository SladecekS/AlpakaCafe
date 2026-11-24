using AlpakaCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AlpakaCafe.BLL.Interfaces
{
    public interface IAlpacaService
    {
        Task AddAlpacaAsync(Alpaca alpaca);

        Task<IEnumerable<Alpaca>> GetAllAlpacasAsync();

        Task<IEnumerable<Alpaca>> GetActiveAlpacasAsync();

        Task<Alpaca?> GetAlpacaByIdAsync(int id);

        Task UpdateAlpacaAsync(Alpaca alpaca);

        Task DeleteAlpacaAsync(int id);
    }
}
