using demka1.DataAccess;
using demka1.Models;
using demka1.Views;
using System.Data;

namespace demka1
{
    public partial class ProductsCatalogForm : Form
    {
        private readonly Users CurrentUser;
        private readonly DBHelper DbHelper;
        public ProductsCatalogForm(Users user)
        {
            InitializeComponent();
            DbHelper = new DBHelper();
            CurrentUser = user;
            LoadUserData();
            GivePermissionByRole();
            DisplayData();
            LoadProvidersToComboBox();
            LoadCountFiltersToComboBox();

            SearchBox.TextChanged += (s, e) => DisplayData();
            FilterBox.SelectedIndexChanged += (s, e) => DisplayData();
            SortByCountBox.SelectedIndexChanged += (s, e) => DisplayData();

            AddProduct.BackColor = ColorTranslator.FromHtml("#00FA9A");
            ExitButton.BackColor = ColorTranslator.FromHtml("#00FA9A");
            DeliveryBtn.BackColor = ColorTranslator.FromHtml("#00FA9A");
        }

        private void LoadUserData()
        {
            if (CurrentUser == null)
            {
                roleLabel.Text = "Гость";
            }
            else
            {
                roleLabel.Text = CurrentUser.Roles.Name;
                string fio = string.Join(" ", new[] { CurrentUser.Surname, CurrentUser.Name, CurrentUser.Lastname });
                fioLabel.Text = fio;
            }
        }

        private void GivePermissionByRole()
        {
            if (CurrentUser == null || CurrentUser.Roles == null)
            {
                GiveQuestPermission();
                return;
            }
            switch (CurrentUser.Roles.Id)
            {
                case 2:
                    GiveAuthUserPermission();
                    break;
                case 3:
                    GiveManagerPermission();
                    break;
            }
        }

        private void GiveAuthUserPermission()
        {
            DeliveryBtn.Visible = false;
            AddProduct.Visible = false;
            FilterPanel.Visible = false;
            HintLabel.Visible = false;
        }

        private void GiveManagerPermission()
        {
            AddProduct.Visible = false;

        }


        private void GiveQuestPermission()
        {
            FilterPanel.Visible = false;
            AddProduct.Visible = false;
            DeliveryBtn.Visible = false;
            HintLabel.Visible = false;
        }

        private void ExitButtonClick(object sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            this.Hide();
            loginForm.ShowDialog();
            this.Close();
        }

        private void DisplayData()
        {
            ProductsPanel.Controls.Clear();
            var products = GetAllProductsWithFilters();
            int roleId = CurrentUser?.Roles?.Id ?? 0;
            foreach (var product in products)
            {
                var productCard = new ProductCard();
                productCard.LoadData(product);
                productCard.Click += (s, e) => ProductCardClick(product, roleId);
                ProductsPanel.Controls.Add(productCard);
            }
        }

        private void ProductCardClick(Products product, int roleId)
        {
            if (roleId == 1)
            {
                var editForm = new EditProductForm(product);
                editForm.FormClosed += (s, e) => DisplayData();
                editForm.ShowDialog();
            }
            else
            {
                MessageBox.Show($"Недостаточно прав доступа. Авторизуйтесь как администратор", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }


        private List<Products> GetAllProductsWithFilters()
        {
            var products = new List<Products>();

            string searchBox = SearchBox.Text.ToLower() ?? "";
            string filterBox = FilterBox.SelectedItem?.ToString() ?? "Все поставщики";
            string sortBox = SortByCountBox.SelectedItem?.ToString() ?? "По возрастанию";

            string filterStr = "";
            if (filterBox == "Все поставщики")
            {
                filterStr = "";
            }
            else
            {
                filterStr = $"AND prov.Name = '{filterBox}'";
            }
            string sortStr = "ASC";
            if (sortBox == "По убыванию")
            {
                sortStr = "DESC";
            }
            var query = $@"
            SELECT 
                prod.Id,
                prod.Name AS ProductName,
                prod.Unit,
                prod.Price,
                prod.IdProvider,
                prov.Name AS ProviderName,
                prod.IdCategory,
                cat.Name AS CategoryName,
                prod.Discount,
                prod.Count,
                prod.Description,
                prod.Photo
            FROM Products prod
            LEFT JOIN Providers prov ON prod.IdProvider = prov.Id
            LEFT JOIN Categories cat ON prod.IdCategory = cat.Id
            WHERE (LOWER(prod.Name) LIKE '%{searchBox}%' OR LOWER(prod.Description) LIKE '%{searchBox}%' OR LOWER(cat.Name) LIKE '%{searchBox}%') {filterStr} ORDER BY Count {sortStr};";

            try
            {
                var data = DbHelper.ExecuteQuery(query);
                if (data == null || data.Rows.Count == 0)
                {
                    return products;
                }
                foreach (DataRow row in data.Rows)
                {
                    var product = new Products()
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = Convert.ToString(row["ProductName"]),
                        Unit = Convert.ToString(row["Unit"]),
                        Price = Convert.ToInt32(row["Price"]),
                        Provider = new Providers
                        {
                            Id = Convert.ToInt32(row["IdProvider"]),
                            Name = Convert.ToString(row["ProviderName"]),
                        },
                        Category = new Categories
                        {
                            Id = Convert.ToInt32(row["IdCategory"]),
                            Name = Convert.ToString(row["CategoryName"]),
                        },
                        Discount = Convert.ToInt32(row["Discount"]),
                        Count = Convert.ToInt32(row["Count"]),
                        Description = Convert.ToString(row["Description"]),
                        Photo = Convert.ToString(row["Photo"])
                    };
                    products.Add(product);
                }
                return products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров в каталог: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return products;
            }
        }

        private void LoadProvidersToComboBox()
        {
            try
            {
                FilterBox.Items.Clear();
                FilterBox.Items.Add("Все поставщики");
                var providers = GetAllProviders();
                foreach (var provider in providers)
                {
                    FilterBox.Items.Add(provider.Name);
                }
                FilterBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков в комбо бокс: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void LoadCountFiltersToComboBox()
        {
            try
            {
                SortByCountBox.Items.Clear();
                SortByCountBox.Items.Add("По возрастанию");
                SortByCountBox.Items.Add("По убыванию");
                SortByCountBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров по количеству на складе: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Providers> GetAllProviders()
        {
            var providers = new List<Providers>();
            string query = @"SELECT * FROM Providers";
            try
            {
                var data = DbHelper.ExecuteQuery(query);
                if (data == null || data.Rows.Count == 0)
                {
                    return providers;
                }
                foreach (DataRow row in data.Rows)
                {
                    var provider = new Providers
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = Convert.ToString(row["Name"])
                    };
                    providers.Add(provider);
                }
                return providers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения данных о поставщиках: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return providers;
            }
        }

        private void DeliveryBtnClick(object sender, EventArgs e)
        {
            var deliveryForm = new DeliveryCatalogForm(CurrentUser);
            this.Hide();
            deliveryForm.ShowDialog();
            this.Close();
        }

        private void AddProductClick(object sender, EventArgs e)
        {
            var addForm = new EditProductForm(null);
            addForm.FormClosed += (s, e) => DisplayData();
            addForm.ShowDialog();
        }
    }
}
