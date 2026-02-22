using demka1.DataAccess;
using demka1.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demka1.Views
{
    public partial class ProductCard : UserControl
    {
        private readonly DBHelper DbHelper;
        private Products CurrentProducts;

        public ProductCard()
        {
            InitializeComponent();
            DbHelper = new DBHelper();
            this.BackColor = ColorTranslator.FromHtml("#7FFF00");
        }

        public void LoadData(Products product)
        {
            if (product == null) return;
            CurrentProducts = product;

            LoadProductImage();

            categoryNameLabel.Text = product.Category.Name + " | " + product.Name;
            descriptionLabel.Text = product.Description;
            providerLabel.Text = product.Provider.Name;
            
            if(product.Discount > 0)
            {
                priceLabel.ForeColor = Color.Red;
                priceLabel.Font = new Font(priceLabel.Font, FontStyle.Strikeout);
                var discount = product.Price - (product.Price / 100 * product.Discount);
                priceDiscountLabel.Text = discount.ToString();
            }
            else
            {
                priceLabel.Text = product.Price.ToString();
                priceDiscountLabel.Visible = false;
            }

            discountLabel.Text = product.Discount.ToString();

            unitLabel.Text = product.Unit;
            countLabel.Text = product.Count.ToString();
        }

        private void LoadProductImage()
        {
            string imagesPath = Path.Combine(Application.StartupPath, "Image", CurrentProducts.Photo);
            photoBox.Load(imagesPath);

        }
    }
}
