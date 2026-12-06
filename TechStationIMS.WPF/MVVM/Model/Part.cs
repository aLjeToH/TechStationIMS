using System.Diagnostics;
using System.IO;

namespace TechStationIMS.WPF.MVVM.Model
{
    public class Part
    {
        public string Part_code { get; set; }
        public string SKU_code { get; set; }
        public string Part_name { get; set; }
        public string Category_name { get; set; }
        public string Part_description { get; set; }
        public string Brand_name { get; set; }
        public string Manufacturer_name { get; set; }
        public string Image_url { get; set; }
        public string ImagePath
        {
            get
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string fileName = Image_url ?? "no_image.png";
                string imagePath = Path.Combine(basePath, "Resources", "Images", fileName);

                if (!File.Exists(imagePath))
                {
                    imagePath = Path.Combine(basePath, "Resources", "Images", "no_image.png");
                }

                Debug.WriteLine($"Generated ImagePath: {imagePath}");
                return imagePath;
            }
        }

        public Part(string part_code, string sku_code, string part_name, string category_name, string part_description, string brand_name, string manufacturer_name)
        {
            Part_code = part_code;
            SKU_code = sku_code;
            Part_name = part_name;
            Category_name = category_name;
            Part_description = part_description;
            Brand_name = brand_name;
            Manufacturer_name = manufacturer_name;
            Image_url = null;
        }

        public Part(string part_code, string sku_code, string part_name, string category_name, string part_description, string brand_name, string manufacturer_name, string image_url)
        {
            Part_code = part_code;
            SKU_code = sku_code;
            Part_name = part_name;
            Category_name = category_name;
            Part_description = part_description;
            Brand_name = brand_name;
            Manufacturer_name = manufacturer_name;
            Image_url = image_url;
        }

        public override string ToString()
        {
            return $"{Part_name} ({SKU_code})";
        }
    }
}
