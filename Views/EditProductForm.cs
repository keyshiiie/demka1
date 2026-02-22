using demka1.DataAccess;
using demka1.Models;
using System.Data;

namespace demka1.Views
{
    public partial class EditProductForm : Form
    {
        private readonly DBHelper DbHelper;
        private Products Product;
        public EditProductForm(Products product)
        {
            InitializeComponent();
            DbHelper = new DBHelper();
            Product = product;
            if (product != null)
            {
                this.Text = "Редактирование товара";
                LoadProductData();
            }
            else
            {
                this.Text = "Добавление товара";
                DeleteBtn.Visible = false;
                ProductGrid.Rows.Add();
            }
            ConfigureGridColumns();

            SaveBtn.BackColor = ColorTranslator.FromHtml("#00FA9A");
            DeleteBtn.BackColor = ColorTranslator.FromHtml("#00FA9A");
            ChousePhotoBtn.BackColor = ColorTranslator.FromHtml("#00FA9A");
            ProductGrid.BackgroundColor = ColorTranslator.FromHtml("#7FFF00");
        }

        private void ConfigureGridColumns()
        {
            var providers = GetAllProvider();
            var providerColumn = (DataGridViewComboBoxColumn)ProductGrid.Columns["ProviderColumn"];
            providerColumn.DataSource = providers;
            providerColumn.DisplayMember = "Name";
            providerColumn.ValueMember = "Id";
            providerColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;

            var categories = GetAllCategory();
            var categoryColumn = (DataGridViewComboBoxColumn)ProductGrid.Columns["CategoryColumn"];
            categoryColumn.DataSource = categories;
            categoryColumn.DisplayMember = "Name";
            categoryColumn.ValueMember = "Id";
            categoryColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
        }

        private void LoadProductData()
        {
            ProductGrid.Rows.Add();
            var rows = ProductGrid.Rows[0];
            rows.Cells["IdColumn"].Value = Product.Id;
            rows.Cells["NameColumn"].Value = Product.Name;
            rows.Cells["UnitColumn"].Value = Product.Unit;
            rows.Cells["PriceColumn"].Value = Product.Price;
            if (Product.Provider != null)
            {
                rows.Cells["ProviderColumn"].Value = Product.Provider.Id;
            }

            if (Product.Category != null)
            {
                rows.Cells["CategoryColumn"].Value = Product.Category.Id;
            }
            rows.Cells["DiscountColumn"].Value = Product.Discount;
            rows.Cells["CountColumn"].Value = Product.Count;
            rows.Cells["DescriptionColumn"].Value = Product.Description;

            string pathPhoto = Path.Combine(Application.StartupPath, "Image", Product.Photo);
            PhotoBox.Image = Image.FromFile(pathPhoto);
        }

        private List<Providers> GetAllProvider()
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
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка",
                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                return providers;
            }
        }

        private List<Categories> GetAllCategory()
        {
            var categories = new List<Categories>();
            string query = @"SELECT * FROM Categories";
            try
            {
                var data = DbHelper.ExecuteQuery(query);
                if (data == null || data.Rows.Count == 0)
                {
                    return categories;
                }
                foreach (DataRow row in data.Rows)
                {
                    var category = new Categories
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = Convert.ToString(row["Name"])
                    };
                    categories.Add(category);
                }
                return categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                return categories;
            }
        }

        private void DeleteBtnClick(object sender, EventArgs e)
        {
            var result = MessageBox.Show($"Вы точно хотите удалить этот товар?", "Предупреждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result == DialogResult.Yes)
            {
                DeleteDelivery();
                this.Close();
            }
        }

        private int DeleteDelivery()
        {
            var id = Product.Id;
            var parameters = new Dictionary<string, object>()
            {
                { "@id", id}
            };
            string query = @"DELETE FROM Products WHERE Id = @id";
            var affectedRow = DbHelper.ExecuteNonQuery(query, parameters);
            if (affectedRow > 0)
            {
                MessageBox.Show($"Товар удален", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Товар не удален", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return affectedRow;
        }

        private void SaveBtnClick(object sender, EventArgs e)
        {
            if (ProductGrid.Rows.Count == 0) return;

            var row = ProductGrid.Rows[0];

            // Проверяем обязательные поля
            if (string.IsNullOrEmpty(row.Cells["NameColumn"].Value?.ToString()))
            {
                MessageBox.Show("Введите наименование товара!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (row.Cells["CategoryColumn"].Value == null)
            {
                MessageBox.Show("Выберите категорию товара!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Получаем значения из DataGridView
            string name = row.Cells["NameColumn"].Value?.ToString() ?? "";
            string description = row.Cells["DescriptionColumn"].Value?.ToString() ?? "";
            string unit = row.Cells["UnitColumn"].Value?.ToString() ?? "";

            // Парсим числовые значения
            if (!int.TryParse(row.Cells["PriceColumn"].Value?.ToString(), out int price))
            {
                MessageBox.Show("Введите корректную цену!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(row.Cells["CountColumn"].Value?.ToString(), out int count))
            {
                MessageBox.Show("Введите корректное количество!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(row.Cells["DiscountColumn"].Value?.ToString(), out int discount))
            {
                discount = 0;
            }

            // Получаем ID выбранных значений
            int categoryId = Convert.ToInt32(row.Cells["CategoryColumn"].Value);
            int providerId = Convert.ToInt32(row.Cells["ProviderColumn"].Value);
            string photo = PhotoNameTB.Text;

            // Проверяем валидность
            if (price < 0)
            {
                MessageBox.Show("Цена не может быть отрицательной!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (count < 0)
            {
                MessageBox.Show("Количество не может быть отрицательным!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (Product != null)
                {
                    // Редактирование существующего товара
                    EditProduct(Product.Id, name, categoryId, description,
                               providerId, price, unit, count, discount, photo);
                }
                else
                {
                    // Добавление нового товара
                    AddProduct( name, categoryId, description, providerId, price, unit, count, discount, photo);
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int AddProduct(
            string name,
            int categoryId,
            string description,
            int providerId,
            int price,
            string unit,
            int count,
            int discount,
            string photo)
        {
            var parameters = new Dictionary<string, object>()
            {
                { "@name", name},
                { "@description", description},
                { "@provider", providerId},
                { "@price", price},
                { "@unit", unit},
                { "@count", count},
                { "@discount", discount},
                { "@photo", photo},
                { "@category", categoryId}
            };

            var query = @"
            INSERT INTO Products ( name, unit, price, idprovider, idcategory, discount, count, description, photo) 
            VALUES (@name, @unit, @price, @provider, @category, @discount, @count, @description, @photo)";

            int affectedRow = DbHelper.ExecuteNonQuery(query, parameters);
            if (affectedRow > 0)
            {
                MessageBox.Show($"Запись добавлена!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Запись не добавлена!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return affectedRow;
        }

        private int EditProduct(
            int id,
            string name,
            int categoryId,
            string description,
            int providerId,
            int price,
            string unit,
            int count,
            int discount,
            string photo)
        {
            var parameters = new Dictionary<string, object>()
            {
                { "@id", id},
                { "@name", name},
                { "@description", description},
                { "@provider", providerId},
                { "@price", price},
                { "@unit", unit},
                { "@count", count},
                { "@discount", discount},
                { "@photo", photo},
                { "@category", categoryId}
            };

            var query = @"
            UPDATE Products 
            SET
                name = @name, 
                unit = @unit, 
                price = @price, 
                idprovider = @provider,
                idcategory = @category, 
                discount = @discount, 
                count = @count, 
                description = @description, 
                photo = @photo
            WHERE Id = @id";

            int affectedRow = DbHelper.ExecuteNonQuery(query, parameters);
            if (affectedRow > 0)
            {
                MessageBox.Show($"Запись обновлена!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Запись не обновлена!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return affectedRow;
        }

        private void ChousePhotoBtnClick(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите фото";

            if (dialog.ShowDialog() == DialogResult.OK) // Если пользователь нажал "Открыть"
            {
                string sourcePath = dialog.FileName; // Путь к выбранному файлу
                string fileName = System.IO.Path.GetFileName(sourcePath); // Имя файла (например, "photo.png")
                string targetPath = Path.Combine(Application.StartupPath, "Image", fileName); // Путь для сохранения в папке Image

                // Копируем файл в папку Image
                System.IO.File.Copy(sourcePath, targetPath, true); // true - перезаписываем, если файл уже существует

                // Записываем имя файла в текстовое поле
                PhotoNameTB.Text = fileName;
                PhotoBox.Image = Image.FromFile(targetPath);
            }
        }

    }
}
