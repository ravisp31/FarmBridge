using System.Linq;
using System.Web.Mvc;
using FarmBridge.Models;

namespace FarmBridge.Controllers
{
    public class CropsController : Controller
    {
        private FarmBridgeContext db = new FarmBridgeContext();

       
        public ActionResult Index(string category, string location)
        {
            if (!db.Crops.Any())
            {
                db.Crops.AddRange(new[]
                {
                    new Crop { FarmerName = "Muthuvel", CropName = "Nadu Tomatoes", Category = "Vegetables", Location = "Salem", AvailableQuantityKg = 500, PricePerKg = 24, FarmerPhone = "9876543210" },
                    new Crop { FarmerName = "Senthil Kumar", CropName = "Red Onions (Bellary)", Category = "Vegetables", Location = "Madurai", AvailableQuantityKg = 800, PricePerKg = 32, FarmerPhone = "9876501234" },
                    new Crop { FarmerName = "Kavitha Farms", CropName = "Alphonso Mangoes", Category = "Fruits", Location = "Krishnagiri", AvailableQuantityKg = 300, PricePerKg = 95, FarmerPhone = "9840112233" },
                    new Crop { FarmerName = "Ramasamy", CropName = "Yelakki Bananas", Category = "Fruits", Location = "Pollachi", AvailableQuantityKg = 450, PricePerKg = 48, FarmerPhone = "9443211223" },
                    new Crop { FarmerName = "Palanisamy", CropName = "Ponni Raw Rice", Category = "Grains", Location = "Thanjavur", AvailableQuantityKg = 1200, PricePerKg = 54, FarmerPhone = "9789055443" },
                    new Crop { FarmerName = "Lakshmi Agro", CropName = "Toor Dal (Unpolished)", Category = "Grains", Location = "Coimbatore", AvailableQuantityKg = 600, PricePerKg = 115, FarmerPhone = "9944556677" }
                });
                db.SaveChanges();
            }

            var crops = db.Crops.Where(c => c.AvailableQuantityKg > 0).AsQueryable();

            if (!string.IsNullOrEmpty(category))
                crops = crops.Where(c => c.Category == category);

            if (!string.IsNullOrEmpty(location))
                crops = crops.Where(c => c.Location.Contains(location));

            ViewBag.HasSearched = !string.IsNullOrEmpty(category) || !string.IsNullOrEmpty(location);

            return View(crops.OrderByDescending(c => c.CropId).ToList());
        }

        
        public ActionResult Create()
        {
            if (Session["UserRole"]?.ToString() != "Farmer")
            {
                TempData["ErrorMsg"] = "Only logged-in Farmers can post harvests!";
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Crop crop)
        {
            if (Session["UserRole"]?.ToString() != "Farmer")
            {
                TempData["ErrorMsg"] = "Only logged-in Farmers can post harvests!";
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                db.Crops.Add(crop);
                db.SaveChanges();
                TempData["SuccessMsg"] = "Harvest listed successfully on FarmBridge!";
                return RedirectToAction("Index");
            }
            return View(crop);
        }

        
        [HttpPost]
        public ActionResult Delete(int id)
        {
            if (Session["UserRole"]?.ToString() != "Farmer")
            {
                TempData["ErrorMsg"] = "Only logged-in Farmers can delete harvests!";
                return RedirectToAction("Login", "Account");
            }

            var crop = db.Crops.Find(id);
            if (crop != null)
            {
                db.Crops.Remove(crop);
                db.SaveChanges();
                TempData["SuccessMsg"] = "Crop listing removed.";
            }
            return RedirectToAction("Index");
        }
    }
}