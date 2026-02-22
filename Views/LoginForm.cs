using demka1.DataAccess;
using demka1.Models;

namespace demka1
{
    public partial class LoginForm : Form
    {
        private readonly DBHelper DbHelper;
        public LoginForm()
        {
            InitializeComponent();
            DbHelper = new DBHelper();
            LoginButton.BackColor = ColorTranslator.FromHtml("#00FA9A");
            GuestButton.BackColor = ColorTranslator.FromHtml("#00FA9A");
        }

        private void GuestButtonClick(object sender, EventArgs e)
        {
            this.Hide();
            new ProductsCatalogForm(null).ShowDialog();
            this.Close();
        }

        private void LoginButtonClick(object sender, EventArgs e)
        {
            string login = LoginTextBox.Text;
            string password = PasswordTextBox.Text;

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show($"Введите логин!", 
                    "Предупреждение", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information);

            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show($"Введите пароль!",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }

            var user = LoginUser(login, password);
            if (user != null)
            {
                MessageBox.Show($"Добро пожаловать, {user.Surname} {user.Name}!");
                this.Hide();
                new ProductsCatalogForm(user).ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }

        private Users LoginUser(string login, string password)
        {
            var parameters = new Dictionary<string, object>
            {
                { "@login", login },
                { "@password", password}
            };
            string query = @"SELECT 
                u.Id,
                u.IdRole,
                r.Role AS RoleName,
                u.Name, 
                u.Surname, 
                u.LastName
                FROM Users u
                LEFT JOIN Roles r ON u.IdRole = r.Id
                WHERE Login = @login AND Password = @password";
            try
            {
                var data = DbHelper.ExecuteQuery(query, parameters);
                if(data.Rows.Count == 1)
                {
                    var row = data.Rows[0];
                    return new Users
                    {
                        Id = Convert.ToInt32(row["Id"]),
                        Name = row["Name"].ToString(),
                        Lastname = row["LastName"].ToString(),
                        Surname = row["Surname"].ToString(),
                        Roles = new Roles
                        {
                            Id = Convert.ToInt32(row["Id"]),
                            Name = row["RoleName"].ToString(),
                        }
                    };
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Неудалось получить данные о пользователе: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }
    }
}
