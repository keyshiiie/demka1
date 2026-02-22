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
    public partial class DeliveryCard : UserControl
    {
        private Deliveries CurrentDelivery;
        public DeliveryCard()
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml("#7FFF00");
        }

        public void LoadData(Deliveries delivery)
        {
            if (delivery == null) return;
            CurrentDelivery = delivery;

            idLabel.Text = delivery.Id.ToString();
            statusLabel.Text = delivery.Status.Name.ToString();
            deliveryLabel.Text = delivery.DateDelivery.ToString("yyyy-MM-dd");
        }
    }
}
