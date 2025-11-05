using API.RequestHelpers;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class BaseAPIController : ControllerBase
    {
        // helper function / not an endpoint
        protected async Task<Pagination<T>> CreatePageResult<T>(IGenericRepository<T> repo, ISpecification<T> spec, int pageInd, int pageSize) where T : BaseEntity
        {
            var data = await repo.ListAsync(spec);
            var count = await repo.CountAsync(spec);

            Pagination<T> pagination = new Pagination<T>(pageInd, pageSize, count, data);

            return pagination;
        }
    }
}
