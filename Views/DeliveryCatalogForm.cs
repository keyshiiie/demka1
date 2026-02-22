using demka1.DataAccess;
using demka1.Models;
using System.Data;

namespace demka1.Views
{
    public partial class DeliveryCatalogForm : Form
    {
        private readonly Users CurrentUser;
        private readonly DBHelper DbHelper;
        public DeliveryCatalogForm(Users user)
        {
            InitializeComponent();
            DbHelper = new DBHelper();
            CurrentUser = user;
            LoadUserData();
            GivePermissionByRole();
            DisplayData();

            BackBtn.BackColor = ColorTranslator.FromHtml("#00FA9A");
            ExitBtn.BackColor = ColorTranslator.FromHtml("#00FA9A");
            ProductBtn.BackColor = ColorTranslator.FromHtml("#00FA9A");
            AddDeliveryBtn.BackColor = ColorTranslator.FromHtml("#00FA9A");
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
            switch (CurrentUser.Roles.Id)
            {
                case 3:
                    GiveManagerPermission();
                    break;
            }
        }

        private void GiveManagerPermission()
        {
            AddDeliveryBtn.Visible = false;
        }

        private void DisplayData()
        {
            DeliveryPanel.Controls.Clear();
            var deliveries = GetAllDeliveries();
            int roleId = CurrentUser?.Roles?.Id ?? 0;
            foreach (var delivery in deliveries)
            {
                var deliveryCard = new DeliveryCard();
                deliveryCard.LoadData(delivery);
                deliveryCard.Click += (s, e) => DeliveryCardClick(delivery, roleId);
                DeliveryPanel.Controls.Add(deliveryCard);
            }
        }

        private void DeliveryCardClick(Deliveries delivery, int roleId)
        {
            if (roleId == 1)
            {
                var editForm = new EditDeliveryForm(delivery);
                editForm.FormClosed += (s, e) => DisplayData();
                editForm.ShowDialog();
            }
            else
            {
                MessageBox.Show($"Недостаточно прав доступа. Авторизуйтесь как администратор", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Deliveries> GetAllDeliveries()
        {
            var deliveries = new List<Deliveries>();
            var query = $@"
            SELECT 
                dev.Id,
                dev.DeliveryDate,
                dev.IdStatus,
                dev.IdUser,
                st.Name AS StatusName
            FROM Deliveries dev
            LEFT JOIN Statuses st ON dev.IdStatus = st.Id";

            try
            {
                var data = DbHelper.ExecuteQuery(query);
                if (data == null || data.Rows.Count == 0)
                {
                    return deliveries;
                }
                foreach (DataRow row in data.Rows)
                {
                    var delivery = new Deliveries()
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        DateDelivery = Convert.ToDateTime(row["DeliveryDate"].ToString()),
                        Status = new Statuses
                        {
                            Id = Convert.ToInt32(row["IdStatus"]),
                            Name = Convert.ToString(row["StatusName"]),
                        }
                    };
                    deliveries.Add(delivery);
                }
                return deliveries;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставок в каталог: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return deliveries;
            }
        }

        private void ProductBtnClick(object sender, EventArgs e)
        {
            var productCatalog = new ProductsCatalogForm(CurrentUser);
            this.Hide();
            productCatalog.ShowDialog();
            this.Close();

        }

        private void ExitBtnClick(object sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            this.Hide();
            loginForm.ShowDialog();
            this.Close();
        }

        private void AddDeliveryBtnClick(object sender, EventArgs e)
        {
            var addDeliveryForm = new EditDeliveryForm(null);
            addDeliveryForm.FormClosed += (s, e) => DisplayData();
            addDeliveryForm.ShowDialog();

        }

        private void BackBtnClick(object sender, EventArgs e)
        {
            var catalogForm = new ProductsCatalogForm(CurrentUser);
            this.Hide();
            catalogForm.ShowDialog();
            this.Close();
        }
    }
}
