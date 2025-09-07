using Microsoft.AspNetCore.Mvc;

using MVC_Task.Models;

using System.Xml.Linq;
namespace MVC_Task.Controllers;

public class ProductController : Controller
{
	private static List<Product> _praducts = new List<Product>
	{
		new Product { Id = 1, Name = "Laptop", Description="This is Computer", Price = 120 },
		new Product { Id = 2, Name = "Smartphone" ,Description="This is Mobile Phone", Price = 799 },
		new Product { Id = 3, Name = "Headphones",Description="This is HeadPhones", Price = 149 },
		new Product { Id = 4, Name = "Keyboard",Description="This is KeyBoard", Price = 50 }
	};

	public IActionResult GetAll()
	{
		ViewData["Products"] = _praducts;
		return View();
	}

	public IActionResult AddProduct()
	{
		return View();
	}
	[HttpPost]
	public IActionResult AddProduct(Product product)
	{
		_praducts.Add(product);
		return RedirectToAction("GetAll");
	}
	[HttpPost]
	public IActionResult DeleteProductById(int id)
	{
		_praducts.RemoveAll(pr =>  pr.Id == id);
		return RedirectToAction("GetAll");
	}


	//[HttpPost, ActionName("UpdateById")]
	//public IActionResult UpdateById_(int id)
	//{
	//	var product = _praducts.FirstOrDefault(x => x.Id == id);
	//	ViewData["PR"] = product;
	//	return View();
	//}
	[HttpPost]
	public IActionResult UpdateById(int? id,Product product)
	{
		if (id.HasValue) // id varsa -> product-u gətir
		{
			var pr = _praducts.FirstOrDefault(x => x.Id == id.Value);
			ViewData["PR"] = pr;
			return View();
		}

		if (product != null) // product update etmək üçün gəlirsə
		{
			int index = _praducts.FindIndex(x => x.Id == product.Id);
			_praducts[index] = product;
			return RedirectToAction("GetAll");
		}
		return BadRequest();
	}


	public IActionResult GetById()
	{
		return View();
	}

	[HttpPost]
	public IActionResult GetById(int Id)
	{
		var product = _praducts.FirstOrDefault(x => x.Id == Id);
		ViewData["PR"] = product;
		ViewData["Products"] = _praducts;
		return View();
	}
}

