using System;
using System.Collections.Generic;
using System.IO;

namespace Shoes_demo_exam.Models;

public partial class Product
{
    public string Article { get; set; } = null!;

    public int? NameProductId { get; set; }

    public int? UnitId { get; set; }

    public decimal? Price { get; set; }

    public int? SupplierId { get; set; }

    public int? ProducerId { get; set; }

    public int? CategoryId { get; set; }

    public int? Discount { get; set; }

    public int? Remains { get; set; }

    public string? Description { get; set; }

    public string? ImagePath { get; set; }

    public virtual Category? Category { get; set; }

    public virtual GoodsName? NameProduct { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual Producer? Producer { get; set; }

    public virtual Supplier? Supplier { get; set; }

    public virtual Unit? Unit { get; set; }

    public String RowBackground
    {
        get
        {
            if (Discount > 12) return "#F4A460";
            if (Remains == 0) return "LightBlue";
            return "White";
        }
    }

    public string HasDiscount => Discount > 0 ? "Visible" : "Collapsed";
    public decimal? FinalPrice => Price * (1 - Discount / 100m);

    public string SearchText
    {
        get
        {
            return string.Format("{0} {1} {2} {3} {4} {5} {6}",
                Article ?? "",
                NameProduct,
                Category?.NameCategory ?? "",
                Description ?? "",
                Producer?.NameProducer ?? "",
                Supplier?.NameSupplier ?? "",
                Unit?.NameUnit ?? ""
            ).ToLower();
        }
    }

    public string ImageSource
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(ImagePath))
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", ImagePath);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }
            return $"pack://application:,,,/Resources/picture.png";
        }
    }
}
