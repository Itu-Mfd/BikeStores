using BikeStores.Models;
using PagedList;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BikeStores.ViewModel
{
    public class ProductVM
    {
        public int product_id { get; set; }
        [Required, StringLength(255)] public string product_name { get; set; }
        [Required] public int brand_id { get; set; }
        [Required] public int category_id { get; set; }
        [Required] public int model_year { get; set; }
        [Required] public decimal list_price { get; set; }

        // Bound to ~/Images/Bikes_Images/*
        [Display(Name = "Image Path")]
        public string image_path { get; set; } = "~/Images/Bikes_Images/default.jpg";

        // For dropdown display
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
    }

    public class CustomerVM
    {
        public int customer_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string full_name { get; set; }

        public string email { get; set; }
        public string city { get; set; }
        public string phone { get; set; }
    }

    public class StaffVM
    {
        public int staff_id { get; set; }

        // For display and editing
        public string first_name { get; set; }
        public string last_name { get; set; }

        // Contact information
        public string email { get; set; }
        public string phone { get; set; }

        // Navigation
        public Store Store { get; set; }
        public Staff Manager { get; set; }

        // For dropdowns
        public int store_id { get; set; }
        public int? manager_id { get; set; }

        // Status
        public byte active { get; set; }

        // Optional convenience property
        public string FullName => $"{first_name} {last_name}";
    }

    public class MaintainViewModel
    {
        public IPagedList<StaffViewModel> StaffPaged { get; set; }
        public IPagedList<CustomerViewModel> CustomersPaged { get; set; }
        public IPagedList<ProductViewModel> ProductsPaged { get; set; }
    }

    public class StaffViewModel
    {
        public int staff_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public byte active { get; set; }
        public int store_id { get; set; }
        public string store_name { get; set; }
        public int? manager_id { get; set; }
        public string manager_name { get; set; }
    }

    public class CustomerViewModel
    {
        public int customer_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string street { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string zip_code { get; set; }
    }

    public class ProductViewModel
    {
        public int product_id { get; set; }
        public string product_name { get; set; }
        public int brand_id { get; set; }
        public string brand_name { get; set; }
        public int category_id { get; set; }
        public string category_name { get; set; }
        public short model_year { get; set; }
        public decimal list_price { get; set; }
        public string ImagePath { get; set; }
    }

    public class PopularProductReport
    {
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class SalesFrequencyReport
    {
        public DateTime OrderDate { get; set; }
        public int TotalOrders { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class CustomerRankingReport
    {
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public int TotalOrders { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class StaffRankingReport
    {
        public string StaffName { get; set; }
        public string Email { get; set; }
        public int TotalSales { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class HomeViewModel
    {
        public IPagedList<Customer> Customers { get; set; }
        public IPagedList<Staff> Staff { get; set; }
        public IPagedList<Product> Products { get; set; }
    }
    public class ReportViewModel
    {
        public string ReportType { get; set; } = "popular";
        public List<PopularProductReport> PopularProducts { get; set; }
        public List<SalesFrequencyReport> SalesFrequency { get; set; }
        public List<CustomerRankingReport> CustomerRanking { get; set; }
        public List<StaffRankingReport> StaffRanking { get; set; }
        public IEnumerable<string> ArchiveFiles { get; set; }
    }
}