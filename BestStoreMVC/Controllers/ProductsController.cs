using BestStoreMVC.Models;
using BestStoreMVC.Services;
using Microsoft.AspNetCore.Mvc;
using System;


namespace BestStoreMVC.Controllers
{
    [Route("/Admin/[controller]/{action=Index}/{id?}")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly int pageSize = 5;

        public ProductsController(ApplicationDBContext context, IWebHostEnvironment environment) 
        { 
            _context = context;
            _environment = environment;
        }

        public IActionResult Index(int pageIndex, string? search, string? column, string? orderBy)
        {
            IQueryable<Product> query = _context.Products;

            if (search != null)
            {
                query = query.Where(p => p.Name.Contains(search) || p.Brand.Contains(search));
            }

            string[] validColumns = { "Id", "Name", "Brand", "Category", "CreatedAt", "Price" };
            string[] validOrder = {"desc", "asc"};

            if(!validColumns.Contains(column))
            {
                column = "Id";
            }

            if(!validOrder.Contains(orderBy))
            {
                orderBy = "desc";
            }

            switch(column)
            {
                case "Id":
                    if (orderBy == "asc")
                    {
                        query = query.OrderBy(p => p.Id);
                    }
                    else
                    {
                        query = query.OrderByDescending(p => p.Id);
                    }
                    break;

                case "Name":
                    if (orderBy == "asc")
                    {
                        query = query.OrderBy(p => p.Name);
                    }
                    else
                    {
                        query = query.OrderByDescending(p => p.Name);
                    }
                    break;

                case "Brand":
                    if (orderBy == "asc")
                    {
                        query = query.OrderBy(p => p.Brand);
                    }
                    else
                    {
                        query = query.OrderByDescending(p => p.Brand);
                    }
                    break;

                case "Category":
                    if (orderBy == "asc")
                    {
                        query = query.OrderBy(p => p.Category);
                    }
                    else
                    {
                        query = query.OrderByDescending(p => p.Category);
                    }
                    break;

                case "CreatedAt":
                    if (orderBy == "asc")
                    {
                        query = query.OrderBy(p => p.CreatedAt);
                    }
                    else
                    {
                        query = query.OrderByDescending(p => p.CreatedAt);
                    }
                    break;

                case "Price":
                    if (orderBy == "asc")
                    {
                        query = query.OrderBy(p => p.Price);
                    }
                    else
                    {
                        query = query.OrderByDescending(p => p.Price);
                    }
                    break;
            }
         
            if(pageIndex < 1)
            {
                pageIndex = 1;
            }

            float totalProducts = query.Count();
            int totalpages = (int)MathF.Ceiling(totalProducts/pageSize);
            query = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);

            var products = query.ToList();

            ViewData["PageIndex"] = pageIndex;
            ViewData["TotalPages"] = totalpages;
            ViewData["Column"] = column;
            ViewData["Order"] = orderBy;

            ViewData["Search"] = search ?? string.Empty;

            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProductDto productData)
        {
            if(productData.ImageFileName == null)
            {
                ModelState.AddModelError("ImageFileName", "Image File Required");
            }
            
            if(!ModelState.IsValid)
            {
                return View(productData);
            }

            string newImageName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            newImageName += Path.GetExtension(productData.ImageFileName!.FileName);

            string imagePath = _environment.WebRootPath + "/products/" + newImageName;
            using (var stream = System.IO.File.Create(imagePath))
            {
                productData.ImageFileName.CopyTo(stream);
            }

            Product newProduct = new Product()
            {
                Name = productData.Name,
                Brand = productData.Brand,
                Category = productData.Category,
                Description = productData.Description,
                Price = productData.Price,
                ImageFileName = newImageName,
                CreatedAt = DateTime.Now 
            };

            _context.Products.Add(newProduct);
            _context.SaveChanges();

            return RedirectToAction("Index", "Products");
        }

        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);

            if(product == null)
            {
                return RedirectToAction("Index", "Products");
            }

            var productData = new ProductDto
            {
                Name = product.Name,
                Brand = product.Brand,
                Category = product.Category,
                Description = product.Description,
                Price = product.Price,
            };

            ViewData["ProductId"] = product.Id;
            ViewData["ImageFileName"] = product.ImageFileName;
            ViewData["CreatedAt"] = product.CreatedAt.ToString("MM/dd/yyyy");

            return View(productData);
        }

        [HttpPost]
        public IActionResult Edit(int id, ProductDto productData)
        {
            var product = _context.Products.Find(id);

            if(product == null)
            {
                return RedirectToAction("Index", "Products");
            }

            if (!ModelState.IsValid)
            {
                ViewData["ProductId"] = product.Id;
                ViewData["ImageFileName"] = product.ImageFileName.ToString();
                ViewData["CreatedAt"] = product.CreatedAt.ToString("MM/dd/yyyy");

                return View(productData);
            }

            string newFileName = product.ImageFileName;

            if (productData.ImageFileName != null)
            {
                newFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                newFileName += Path.GetExtension(productData.ImageFileName.FileName);

                string imageFullPath = _environment.WebRootPath + "/products/" + newFileName;
                using (var stream = System.IO.File.Create(imageFullPath))
                {
                    productData.ImageFileName.CopyTo(stream);
                }

                string imageToDelete = Path.Combine(_environment.WebRootPath, "products", product.ImageFileName);
                System.IO.File.Delete(imageToDelete);

                product.ImageFileName = newFileName;
            }

            product.Name = productData.Name;
            product.Brand = productData.Brand;
            product.Description = productData.Description;
            product.Price = productData.Price;
            product.Category = productData.Category;

            _context.SaveChanges();

            return RedirectToAction("Index", "Products");
        }

        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return RedirectToAction("Index", "Products");
            }

            TempData["Deleted-Product"] = product.Name;

            string fileToDelete = _environment.WebRootPath + "/products/" + product.ImageFileName;

            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction("Index", "Products");
        }
    }
}
