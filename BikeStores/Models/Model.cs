using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace BikeStores.Models
{
    
        [Table("brands", Schema = "production")]
        public class Brand
        {
            [Key] public int brand_id { get; set; }
            [Required, StringLength(255)] public string brand_name { get; set; }

            public virtual ICollection<Product> Products { get; set; }
        }

    [Table("categories", Schema = "production")]
    public class Category
    {
        [Key] public int category_id { get; set; }
        [Required, StringLength(255)] public string category_name { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }

    [Table("products", Schema = "production")]
    public class Product
    {
        [Key] public int product_id { get; set; }

        [Required, StringLength(255)]
        public string product_name { get; set; }

        [ForeignKey(nameof(Brand))] public int brand_id { get; set; }
        [ForeignKey(nameof(Category))] public int category_id { get; set; }

        public short model_year { get; set; }

        [System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Currency)]
        public decimal list_price { get; set; }


        [NotMapped]
        public string ImagePath { get; set; } = "~/Images/Bikes_Images/";

        public virtual Brand Brand { get; set; }
        public virtual Category Category { get; set; }
    }

    [Table("customers", Schema = "sales")]
    public class Customer
    {
        [Key] public int customer_id { get; set; }
        [Required, StringLength(255)] public string first_name { get; set; }
        [Required, StringLength(255)] public string last_name { get; set; }
        [StringLength(25)] public string phone { get; set; }
        [StringLength(255), EmailAddress] public string email { get; set; }
        [StringLength(255)] public string street { get; set; }
        [StringLength(255)] public string city { get; set; }
        [StringLength(10)] public string state { get; set; }
        [StringLength(5)] public string zip_code { get; set; }
    }

    [Table("staffs", Schema = "sales")]
    public class Staff
    {
        [Key] public int staff_id { get; set; }
        [Required, StringLength(255)] public string first_name { get; set; }
        [Required, StringLength(255)] public string last_name { get; set; }
        [StringLength(255), EmailAddress] public string email { get; set; }
        [StringLength(25)] public string phone { get; set; }
   
        public byte active { get; set; }



        [ForeignKey(nameof(Store))] public int store_id { get; set; }
        public int? manager_id { get; set; }
        [ForeignKey("manager_id")]
        public virtual Staff Manager { get; set; }

        public virtual Store Store { get; set; }
    }

    [Table("orders", Schema = "sales")]
    public class Order
    {
        [Key] public int order_id { get; set; }

        [ForeignKey(nameof(Customer))] public int customer_id { get; set; }
        public int order_status { get; set; }
        public DateTime order_date { get; set; }
        public DateTime? required_date { get; set; }
        public DateTime? shipped_date { get; set; }

        [ForeignKey(nameof(Store))] public int store_id { get; set; }
        [ForeignKey(nameof(Staff))] public int staff_id { get; set; }

        public virtual Customer Customer { get; set; }
        public virtual Store Store { get; set; }
        public virtual Staff Staff { get; set; }
    }

    [Table("order_items", Schema = "sales")]
    public class OrderItem
    {
        [Key, Column(Order = 0)] public int order_id { get; set; }
        [Key, Column(Order = 1)] public int item_id { get; set; }

        [ForeignKey(nameof(Product))] public int product_id { get; set; }
        public int quantity { get; set; }
        public decimal list_price { get; set; }
        public decimal discount { get; set; }

        public virtual Product Product { get; set; }
        public virtual Order Order { get; set; }
    }

    [Table("stocks", Schema = "production")]
    public class Stock
    {
        [Key, Column(Order = 0)] public int store_id { get; set; }
        [Key, Column(Order = 1)] public int product_id { get; set; }
        public int quantity { get; set; }
    }

    [Table("stores", Schema = "sales")]
    public class Store
    {
        [Key]
        public int store_id { get; set; }

        [Required, StringLength(255)]
        public string store_name { get; set; }

        [StringLength(25)]
        public string phone { get; set; }

        [StringLength(255)]
        public string email { get; set; }

        [StringLength(255)]
        public string street { get; set; }

        [StringLength(255)]
        public string city { get; set; }

        [StringLength(10)]
        public string state { get; set; }

        [StringLength(5)]
        public string zip_code { get; set; }
    }
}