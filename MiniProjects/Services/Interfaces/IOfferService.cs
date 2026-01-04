using MiniProjects.Models;
using MiniProjects.ViewModels.Offer;

namespace MiniProjects.Services.Interfaces
{
    public interface IOfferService
    {
        Task<IEnumerable<OfferUIVM>> GetAllAsync();
        Task<IEnumerable<OfferVM>> GetAllAdminAsync();
    }
}
