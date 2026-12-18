using ApolzanTeodoraLaborator7.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApolzanTeodoraLaborator7.Data
{
    public interface IShopListService
    {
        Task<List<ShopList>> GetShopListsAsync();
        Task<List<ShopList>> SearchShopListsAsync(string text);
        Task SaveShopListAsync(ShopList slist);
        Task DeleteShopListAsync(ShopList slist);
    }
}
