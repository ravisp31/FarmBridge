using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using FarmBridge.Models;

namespace FarmBridge.Controllers
{
    public class OrdersController : Controller
    {
        private FarmBridgeContext db = new FarmBridgeContext();

        
        public ActionResult PlaceOrder(int? cropId)
        {
            if (cropId == null)
            {
                TempData["ErrorMsg"] = "Please select a crop from the marketplace first!";
                return RedirectToAction("Index", "Crops");
            }

            var crop = db.Crops.Find(cropId);
            if (crop == null) return HttpNotFound();

            ViewBag.Crop = crop;
            return View(new BulkOrder { CropId = crop.CropId });
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PlaceOrder(BulkOrder order)
        {
            var crop = db.Crops.Find(order.CropId);
            if (crop == null) return HttpNotFound();

            if (order.OrderQuantityKg > crop.AvailableQuantityKg)
            {
                ModelState.AddModelError("OrderQuantityKg", $"Only {crop.AvailableQuantityKg} kg available!");
                ViewBag.Crop = crop;
                return View(order);
            }

            if (ModelState.IsValid)
            {
                order.TotalAmount = order.OrderQuantityKg * crop.PricePerKg;
                order.OrderDate = DateTime.Now;
                order.Status = "Confirmed";

                crop.AvailableQuantityKg -= order.OrderQuantityKg;

                db.BulkOrders.Add(order);
                db.SaveChanges();

                TempData["SuccessMsg"] = $"Order Confirmed! Total Payable: ₹{order.TotalAmount} for {order.OrderQuantityKg} kg.";
                return RedirectToAction("MyOrders");
            }

            ViewBag.Crop = crop;
            return View(order);
        }

        
        public ActionResult MyOrders(string search)
        {
            var orders = db.BulkOrders.Include(o => o.Crop).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                orders = orders.Where(o => o.BuyerName.Contains(search) || o.BuyerPhone.Contains(search));
            }

            return View(orders.OrderByDescending(o => o.OrderId).ToList());
        }

        
        [HttpPost]
        public ActionResult UpdateStatus(int orderId, string status)
        {
            var order = db.BulkOrders.Find(orderId);
            if (order != null)
            {
                order.Status = status;
                db.SaveChanges();
                TempData["SuccessMsg"] = $"Order #FB-{orderId} marked as {status}!";
            }
            return RedirectToAction("MyOrders");
        }

        
        [HttpPost]
        public ActionResult UpdateOrder(int orderId, string buyerName, string buyerPhone, int orderQuantityKg)
        {
            var order = db.BulkOrders.Include(o => o.Crop).FirstOrDefault(o => o.OrderId == orderId);
            if (order != null && orderQuantityKg > 0)
            {
                if (order.Crop != null)
                {
                    int quantityDifference = orderQuantityKg - order.OrderQuantityKg;
                    if (order.Crop.AvailableQuantityKg < quantityDifference)
                    {
                        TempData["ErrorMsg"] = $"Cannot update Order #FB-{orderId}: only {order.Crop.AvailableQuantityKg} extra kg available in stock!";
                        return RedirectToAction("MyOrders");
                    }

                    order.Crop.AvailableQuantityKg -= quantityDifference;
                    order.OrderQuantityKg = orderQuantityKg;
                    order.TotalAmount = orderQuantityKg * order.Crop.PricePerKg;
                }
                else
                {
                    order.OrderQuantityKg = orderQuantityKg;
                }

                order.BuyerName = buyerName;
                order.BuyerPhone = buyerPhone;
                db.SaveChanges();

                TempData["SuccessMsg"] = $"Order #FB-{orderId} updated! New Total: ₹{order.TotalAmount:0.00} ({order.OrderQuantityKg} kg).";
            }
            return RedirectToAction("MyOrders");
        }

        
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var order = db.BulkOrders.Include(o => o.Crop).FirstOrDefault(o => o.OrderId == id);
            if (order != null)
            {
                if (order.Crop != null)
                {
                    order.Crop.AvailableQuantityKg += order.OrderQuantityKg;
                }

                db.BulkOrders.Remove(order);
                db.SaveChanges();

                TempData["SuccessMsg"] = $"Order #FB-{id} deleted and {order.OrderQuantityKg} kg restored to stock!";
            }
            return RedirectToAction("MyOrders");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}