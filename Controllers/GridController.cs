using Kendo.Mvc.Extensions;          
using Kendo.Mvc.UI;                  
using Microsoft.AspNetCore.Mvc;  
using ProductManagement.Models;      

namespace ProductManagement.Controllers
{
    public class GridController : Controller
    {
        private static List<ProductViewModel> _products = new List<ProductViewModel>
        {
            new ProductViewModel { ProductID = 1,  ProductName = "Chai",                   UnitPrice = 18.00m,  LastSupply = new DateTime(2026, 1, 10), Discontinued = false },
            new ProductViewModel { ProductID = 2,  ProductName = "Chang",                  UnitPrice = 19.00m,  LastSupply = new DateTime(2026, 1, 15), Discontinued = false },
            new ProductViewModel { ProductID = 3,  ProductName = "Aniseed Syrup",          UnitPrice = 10.00m,  LastSupply = new DateTime(2026, 1, 20), Discontinued = false },
            new ProductViewModel { ProductID = 4,  ProductName = "Chef Anton's Seasoning", UnitPrice = 22.00m,  LastSupply = new DateTime(2026, 2, 2),  Discontinued = false },
            new ProductViewModel { ProductID = 5,  ProductName = "Gumbo Mix",              UnitPrice = 21.35m,  LastSupply = new DateTime(2026, 2, 8),  Discontinued = true  },
            new ProductViewModel { ProductID = 6,  ProductName = "Grandma's Boysenberry",  UnitPrice = 25.00m,  LastSupply = new DateTime(2026, 2, 14), Discontinued = false },
            new ProductViewModel { ProductID = 7,  ProductName = "Uncle Bob's Pears",      UnitPrice = 30.00m,  LastSupply = new DateTime(2026, 2, 21), Discontinued = false },
            new ProductViewModel { ProductID = 8,  ProductName = "Northwoods Cranberry",   UnitPrice = 40.00m,  LastSupply = new DateTime(2026, 3, 1),  Discontinued = false },
            new ProductViewModel { ProductID = 9,  ProductName = "Mishi Kobe Niku",        UnitPrice = 97.00m,  LastSupply = new DateTime(2026, 3, 5),  Discontinued = true  },
            new ProductViewModel { ProductID = 10, ProductName = "Ikura",                  UnitPrice = 31.00m,  LastSupply = new DateTime(2026, 3, 12), Discontinued = false },
            new ProductViewModel { ProductID = 11, ProductName = "Queso Cabrales",         UnitPrice = 21.00m,  LastSupply = new DateTime(2026, 3, 18), Discontinued = false },
            new ProductViewModel { ProductID = 12, ProductName = "Queso Manchego",         UnitPrice = 38.00m,  LastSupply = new DateTime(2026, 3, 25), Discontinued = false },
            new ProductViewModel { ProductID = 13, ProductName = "Konbu",                  UnitPrice = 6.00m,   LastSupply = new DateTime(2026, 4, 2),  Discontinued = false },
            new ProductViewModel { ProductID = 14, ProductName = "Tofu",                   UnitPrice = 23.25m,  LastSupply = new DateTime(2026, 4, 9),  Discontinued = false },
            new ProductViewModel { ProductID = 15, ProductName = "Genen Shouyu",           UnitPrice = 15.50m,  LastSupply = new DateTime(2026, 4, 15), Discontinued = false },
            new ProductViewModel { ProductID = 16, ProductName = "Pavlova",                UnitPrice = 17.45m,  LastSupply = new DateTime(2026, 4, 22), Discontinued = false },
            new ProductViewModel { ProductID = 17, ProductName = "Alice Mutton",           UnitPrice = 39.00m,  LastSupply = new DateTime(2026, 5, 1),  Discontinued = true  },
            new ProductViewModel { ProductID = 18, ProductName = "Carnarvon Tigers",       UnitPrice = 62.50m,  LastSupply = new DateTime(2026, 5, 7),  Discontinued = false },
            new ProductViewModel { ProductID = 19, ProductName = "Teatime Chocolate",      UnitPrice = 9.20m,   LastSupply = new DateTime(2026, 5, 14), Discontinued = false },
            new ProductViewModel { ProductID = 20, ProductName = "Sir Rodney's Marmalade", UnitPrice = 81.00m,  LastSupply = new DateTime(2026, 5, 20), Discontinued = false },
            new ProductViewModel { ProductID = 21, ProductName = "Sir Rodney's Scones",    UnitPrice = 10.00m,  LastSupply = new DateTime(2026, 5, 28), Discontinued = false },
            new ProductViewModel { ProductID = 22, ProductName = "Gustaf's Knäckebröd",    UnitPrice = 21.00m,  LastSupply = new DateTime(2026, 6, 3),  Discontinued = false },
            new ProductViewModel { ProductID = 23, ProductName = "Tunnbröd",               UnitPrice = 9.00m,   LastSupply = new DateTime(2026, 6, 10), Discontinued = false },
            new ProductViewModel { ProductID = 24, ProductName = "Guaraná Fantástica",     UnitPrice = 4.50m,   LastSupply = new DateTime(2026, 6, 17), Discontinued = true  },
            new ProductViewModel { ProductID = 25, ProductName = "NuNuCa Nuß-Nougat",      UnitPrice = 14.00m,  LastSupply = new DateTime(2026, 6, 24), Discontinued = false },
            new ProductViewModel { ProductID = 26, ProductName = "Gumbär Gummibärchen",    UnitPrice = 31.23m,  LastSupply = new DateTime(2026, 7, 1),  Discontinued = false },
            new ProductViewModel { ProductID = 27, ProductName = "Schoggi Schokolade",     UnitPrice = 43.90m,  LastSupply = new DateTime(2026, 7, 8),  Discontinued = false },
            new ProductViewModel { ProductID = 28, ProductName = "Rössle Sauerkraut",      UnitPrice = 45.60m,  LastSupply = new DateTime(2026, 7, 15), Discontinued = true  },
            new ProductViewModel { ProductID = 29, ProductName = "Thüringer Rostbratwurst",UnitPrice = 123.79m, LastSupply = new DateTime(2026, 7, 22), Discontinued = false },
            new ProductViewModel { ProductID = 30, ProductName = "Nord-Ost Matjeshering",  UnitPrice = 25.89m,  LastSupply = new DateTime(2026, 7, 29), Discontinued = false },
            new ProductViewModel { ProductID = 31, ProductName = "Gorgonzola Telino",      UnitPrice = 12.50m,  LastSupply = new DateTime(2026, 8, 5),  Discontinued = false },
            new ProductViewModel { ProductID = 32, ProductName = "Mascarpone Fabioli",     UnitPrice = 32.00m,  LastSupply = new DateTime(2026, 8, 12), Discontinued = false },
            new ProductViewModel { ProductID = 33, ProductName = "Geitost",                UnitPrice = 2.50m,   LastSupply = new DateTime(2026, 8, 19), Discontinued = false },
            new ProductViewModel { ProductID = 34, ProductName = "Sasquatch Ale",          UnitPrice = 14.00m,  LastSupply = new DateTime(2026, 8, 26), Discontinued = false },
            new ProductViewModel { ProductID = 35, ProductName = "Steeleye Stout",         UnitPrice = 18.00m,  LastSupply = new DateTime(2026, 9, 2),  Discontinued = false }
        };

        public IActionResult Index()
        {
            return View("EditingInline");
        }

        public IActionResult EditingInline()
        {
            return View();
        }

        public IActionResult EditingInline_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(_products.ToDataSourceResult(request));
        }

        [HttpPost]
        public IActionResult EditingInline_Create([DataSourceRequest] DataSourceRequest request, ProductViewModel product)
        {
            if (product != null && ModelState.IsValid)
            {
                product.ProductID = _products.Max(p => p.ProductID) + 1;
                _products.Add(product);
            }

            return Json(new[] { product }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public IActionResult EditingInline_Update([DataSourceRequest] DataSourceRequest request, ProductViewModel product)
        {
            if (product != null && ModelState.IsValid)
            {
                var existing = _products.FirstOrDefault(p => p.ProductID == product.ProductID);
                if (existing != null)
                {
                    existing.ProductName = product.ProductName;
                    existing.UnitPrice = product.UnitPrice;
                    existing.LastSupply = product.LastSupply;
                    existing.Discontinued = product.Discontinued;
                }
            }

            return Json(new[] { product }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public IActionResult EditingInline_Destroy([DataSourceRequest] DataSourceRequest request, ProductViewModel product)
        {
            if (product != null)
            {
                var existing = _products.FirstOrDefault(p => p.ProductID == product.ProductID);
                if (existing != null)
                {
                    _products.Remove(existing);
                }
            }

            return Json(new[] { product }.ToDataSourceResult(request, ModelState));
        }
    }
}
