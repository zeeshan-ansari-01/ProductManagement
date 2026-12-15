using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Models;
using ProductManagement.Repositories;

namespace ProductManagement.Controllers
{
    public class GridController : Controller
    {
        private readonly IProductRepository _productRepository;

        public GridController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            return View("EditingInline");
        }

        public IActionResult EditingInline()
        {
            return View();
        }

        public async Task<IActionResult> EditingInline_Read([DataSourceRequest] DataSourceRequest request)
        {
            var products = await _productRepository.GetAllProductsAsync();

            return Json(products.ToDataSourceResult(request));
        }

        [HttpPost]
        public async Task<IActionResult> EditingInline_Create([DataSourceRequest] DataSourceRequest request,ProductViewModel product)
        {
            if (product != null && ModelState.IsValid)
            {
                await _productRepository.CreateProductAsync(product);
            }

            return Json(new[] { product }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public async Task<IActionResult> EditingInline_Update([DataSourceRequest] DataSourceRequest request, ProductViewModel product)
        {
            if (product != null && ModelState.IsValid)
            {
                await _productRepository.UpdateProductAsync(product);
            }

            return Json(new[] { product }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public async Task<IActionResult> EditingInline_Destroy([DataSourceRequest] DataSourceRequest request, ProductViewModel product)
        {
            if (product != null)
            {
                await _productRepository.DeleteProductAsync(product.ProductID);
            }

            return Json(new[] { product }.ToDataSourceResult(request, ModelState));
        }
    }
}
