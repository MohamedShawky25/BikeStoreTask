using BikeStore.Data;
using BikeStore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections;
using System.Collections.Generic;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace BikeStore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext db = new ApplicationDbContext();

            //1.List all customers' first and last names along with their email addresses
            var customerList = db.Customers
                .Select(c => new
                {
                    c.FirstName,
                    c.LastName,
                    c.Email,
                });

            //2.Retrieve all orders processed by a specific staff member (e.g., staff_id = 3)
            var specificOrder = db.Orders.Where(o => o.StaffId == 3);

            //3.Get all products that belong to a category named "Mountain Bikes"
            var categoryProduct = db.Products
                .Include(p => p.Category)
                .Where(p => p.Category.CategoryName.Trim().ToLower() == "mountain bikes");

            //4.Count the total number of orders per store
            var numberOfOrders = db.Orders
                .GroupBy(o => o.StoreId)
                .Select(e => new
                {
                    key = e.Key,
                    count = e.Count()
                }).ToList();

            //5.List all orders that have not been shipped yet(shipped_date is null)
            var orderNotShipped = db.Orders
                .Where(o => o.ShippedDate == null);

            //6.Display each customer’s full name and the number of orders they have placed
            var customerOrders = db.Customers
                .Select(c => new
                {
                    name = $"{c.FirstName} {c.LastName}",
                    noOfOrders = c.Orders.Count()
                });

            //7.List all products that have never been ordered (not found in order_items)
            var productNotOrdered = db.Products
                .Where(p => !p.OrderItems.Any());


            //8.Display products that have a quantity of less than 5 in any store stock
            var productStock = db.Products
                .Where(p => p.Stocks.Sum(s => s.Quantity) > 5);

            //9.Retrieve the first product from the products table
            var firstProduct = db.Products.First();

            //10.Retrieve all products from the products table with a certain model year.
            var productModelYear = db.Products
                .Where(p => p.ModelYear == 2016);

            //11.Display each product with the number of times it was ordered
            var productNoOfOrdered = db.Products
                .Select(p => new
                {
                    Id = p.ProductId,
                    name = p.ProductName,
                    noOfOrders = p.OrderItems.Count()
                });

            //12. Count the number of products in a specific category
            var noOfProductCategory = db.Products
                .GroupBy(p => p.CategoryId)
                .Select(p => new
                {
                    categoryId = p.Key,
                    noOfProducts = p.Count()
                }).Where(p => p.categoryId == 3);

            //13.Calculate the average list price of products
            var avgPrice = db.Products.Average(p => p.ListPrice);

            //14.Retrieve a specific product from the products table by ID
            var specificProduct = db.Products
                .Where(p => p.ProductId == 10);

            //15.List all products that were ordered with a quantity greater than 3 in any order
            var productQuantityMoreThan3 = db.Products
                .Where(p => p.OrderItems.Any(oi => oi.Quantity > 3));

            //16.Display each staff member’s name and how many orders they processed
            var staffnoOfOrders = db.Staffs
                .Select(s => new
                {
                    name = $"{s.FirstName} {s.LastName}",
                    noOfOrders = s.Orders.Count()
                });

            //17.List active staff members only (active = true) along with their phone numbers
            var activeStaff = db.Staffs
                .Where(s => s.Active == 1)
                .Select(s => new
                {
                    name = $"{s.FirstName} {s.LastName}",
                    phoneNumber = s.Phone
                });

            //18.List all products with their brand name and category name
            var productCatBrand = db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand);

            //19.Retrieve orders that are completed
            var completedOrders = db.Orders
                .Where(o => o.OrderStatus == 4);

            //20.List each product with the total quantity sold (sum of quantity from order_items)
            var productQuantity = db.Products
                .Select(p => new
                {
                    Name = p.ProductName,
                    sum = p.OrderItems.Sum(oi => oi.Quantity)
                });
        }
    }
}
