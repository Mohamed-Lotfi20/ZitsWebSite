using companyZITS.Core.ModelDto.AlbumDTO;
using companyZITS.Core.ModelDto.ProductAdditionDTO;
using companyZITS.Core.ViewModels;
using companyZITS.EF.BusinessServices.AlbumService;
using companyZITS.EF.BusinessServices.ProductAdditionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace companyZITS.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AdditionsController : ApiController
    {
        private readonly ProductAdditionService _productAdditionService;

        public AdditionsController(ProductAdditionService productAdditionService)
        {
            _productAdditionService = productAdditionService;
        }

        [AllowAnonymous]
        [HttpGet("{productId}")]
        [ProducesResponseType(typeof(List<AdditionVM>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByProduct(int productId, CancellationToken ct)
        {
            var result = await _productAdditionService.GetByProductAsync(productId, ct);

            return result.Match(
              response => Ok(response),
              Problem);
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromBody] DeleteProductAdditionsDTO dto, CancellationToken ct)
        {
            var result = await _productAdditionService.DeleteRangeAsync(dto, ct);

            return result.Match(
                _ => NoContent(),
                Problem);
        }

    }
}
