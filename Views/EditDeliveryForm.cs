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
    public partial class EditDeliveryForm : Form
    {
        private readonly DBHelper DbHelper;
        private Statuses Statuses;
        private Deliveries CurrentDelivery;

        public EditDeliveryForm(Deliveries currentDelivery)
        {
            InitializeComponent();
            DbHelper = new DBHelper();
            CurrentDelivery = currentDelivery;

            if (CurrentDelivery != null)
            {
                this.Text = "Редактирование поставки";
                LoadDeliveryData();
            }
            else
            {
                this.Text = "Добавление поставки";
                DeleteBtn.Visible = false;
                DeliveryGrid.Rows.Add();
            }
            ConfigureGridColumns();

            SaveButton.BackColor = ColorTranslator.FromHtml("#00FA9A");
            DeleteBtn.BackColor = ColorTranslator.FromHtml("#00FA9A");
            DeliveryGrid.BackgroundColor = ColorTranslator.FromHtml("#7FFF00");
        }

        private void LoadDeliveryData()
        {
            DeliveryGrid.Rows.Add();
            var rows = DeliveryGrid.Rows[0];
            rows.Cells["IdColumn"].Value = CurrentDelivery.Id;
            rows.Cells["DeliveryDateColumn"].Value = CurrentDelivery.DateDelivery.ToString("yyyy-MM-dd");
            if (CurrentDelivery.Status != null)
            {
                rows.Cells["IdStatusColumn"].Value = CurrentDelivery.Status.Id;
            }
        }

        private List<Statuses> GetAllStatuses()
        {
            var statuses = new List<Statuses>();
            var query = @"SELECT * FROM Statuses ORDER BY Id";

            try
            {
                var data = DbHelper.ExecuteQuery(query);
                if (data == null || data.Rows.Count == 0)
                {
                    return statuses;
                }

                foreach (DataRow row in data.Rows)
                {
                    var status = new Statuses
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = row["Name"].ToString()
                    };
                    statuses.Add(status);
                }
                return statuses;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статусов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return statuses;
            }
        }

        private void ConfigureGridColumns()
        {
            var statuses = GetAllStatuses();
            // Статус
            var statusColumn = (DataGridViewComboBoxColumn)DeliveryGrid.Columns["IdStatusColumn"];
            statusColumn.DataSource = statuses;
            statusColumn.DisplayMember = "Name";
            statusColumn.ValueMember = "Id";
            statusColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;

        }

        private int AddDelivery(DateTime dateDelivery, int statusId)
        {
            DeliveryGrid.Rows.Add();
            var parameters = new Dictionary<string, object>()
            {
                {"@deliveryDate", dateDelivery },
                {"@statusId", statusId }
            };
            string query = @"INSERT INTO Deliveries (DeliveryDate, IdStatus)
            VALUES (@deliveryDate, @statusId)";
            int affectedRow = DbHelper.ExecuteNonQuery(query, parameters);
            if (affectedRow > 0)
            {
                MessageBox.Show($"Поставка добавлен!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Поставка не добавлен!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return affectedRow;
        }

        private int EditDelivery(int id, DateTime dateDelivery, int statusId)
        {
            var parameters = new Dictionary<string, object>()
            {
                {"@id", id },
                {"@deliveryDate", dateDelivery },
                {"@statusId", statusId }
            };
            string query = @"UPDATE Deliveries
	            SET deliverydate=@deliveryDate, idstatus=@statusId
	            WHERE id=@id;";
            int affectedRow = DbHelper.ExecuteNonQuery(query, parameters);
            if (affectedRow > 0)
            {
                MessageBox.Show($"Поставка обновлена!", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Поставка не обновлена!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return affectedRow;
        }

        private void SaveBtnClick(object sender, EventArgs e)
        {
            var row = DeliveryGrid.Rows[0];
            if (row.Cells["IdStatusColumn"].Value == null)
            {
                MessageBox.Show($"Выберите статус поставки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (row.Cells["DeliveryDateColumn"].Value == null || !DateTime.TryParse(row.Cells["DeliveryDateColumn"].Value?.ToString(), out DateTime dateDelivery))
            {
                MessageBox.Show($"Введите корректную дату в формате ГГГГ-мм-ДД", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int statusId = Convert.ToInt32(row.Cells["IdStatusColumn"].Value);

            try
            {
                if (CurrentDelivery != null)
                {
                    EditDelivery(CurrentDelivery.Id, dateDelivery, statusId);
                }
                else
                {
                    AddDelivery(dateDelivery, statusId);
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteBtnClick(object sender, EventArgs e)
        {

            var result = MessageBox.Show($"Вы точно хотите удалить эту поставку?", "Предупреждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if(result == DialogResult.Yes)
            {
                DeleteDelivery();
                this.Close();
            }
        }

        private int DeleteDelivery()
        {
            var id = CurrentDelivery.Id;
            var parameters = new Dictionary<string, object>()
            {
                { "@id", id}
            };
            string query = @"DELETE FROM Deliveries WHERE Id = @id";
            var affectedRow = DbHelper.ExecuteNonQuery(query, parameters);
            if(affectedRow > 0)
            {
                MessageBox.Show($"Поставка удалена", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Поставка не удалена", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return affectedRow;
        }
    }
}
