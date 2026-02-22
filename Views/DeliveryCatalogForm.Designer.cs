namespace demka1.Views
{
    partial class DeliveryCatalogForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DeliveryPanel = new FlowLayoutPanel();
            roleLabel = new Label();
            fioLabel = new Label();
            ExitBtn = new Button();
            ProductBtn = new Button();
            AddDeliveryBtn = new Button();
            BackBtn = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // DeliveryPanel
            // 
            DeliveryPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DeliveryPanel.AutoScroll = true;
            DeliveryPanel.Cursor = Cursors.Hand;
            DeliveryPanel.Location = new Point(12, 113);
            DeliveryPanel.Name = "DeliveryPanel";
            DeliveryPanel.Size = new Size(1076, 408);
            DeliveryPanel.TabIndex = 0;
            // 
            // roleLabel
            // 
            roleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleLabel.AutoSize = true;
            roleLabel.Location = new Point(1028, 9);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(50, 22);
            roleLabel.TabIndex = 1;
            roleLabel.Text = "Роль";
            // 
            // fioLabel
            // 
            fioLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fioLabel.AutoSize = true;
            fioLabel.Location = new Point(1028, 41);
            fioLabel.Name = "fioLabel";
            fioLabel.Size = new Size(54, 22);
            fioLabel.TabIndex = 2;
            fioLabel.Text = "ФИО";
            // 
            // ExitBtn
            // 
            ExitBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ExitBtn.Cursor = Cursors.Hand;
            ExitBtn.Location = new Point(994, 73);
            ExitBtn.Name = "ExitBtn";
            ExitBtn.Size = new Size(94, 29);
            ExitBtn.TabIndex = 3;
            ExitBtn.Text = "Выйти";
            ExitBtn.UseVisualStyleBackColor = true;
            ExitBtn.Click += ExitBtnClick;
            // 
            // ProductBtn
            // 
            ProductBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ProductBtn.Cursor = Cursors.Hand;
            ProductBtn.Location = new Point(200, 12);
            ProductBtn.Name = "ProductBtn";
            ProductBtn.Size = new Size(200, 29);
            ProductBtn.TabIndex = 4;
            ProductBtn.Text = "Товары";
            ProductBtn.UseVisualStyleBackColor = true;
            ProductBtn.Click += ProductBtnClick;
            // 
            // AddDeliveryBtn
            // 
            AddDeliveryBtn.Cursor = Cursors.Hand;
            AddDeliveryBtn.Location = new Point(12, 12);
            AddDeliveryBtn.Name = "AddDeliveryBtn";
            AddDeliveryBtn.Size = new Size(182, 29);
            AddDeliveryBtn.TabIndex = 5;
            AddDeliveryBtn.Text = "Добавить заказ";
            AddDeliveryBtn.UseVisualStyleBackColor = true;
            AddDeliveryBtn.Click += AddDeliveryBtnClick;
            // 
            // BackBtn
            // 
            BackBtn.Cursor = Cursors.Hand;
            BackBtn.Location = new Point(894, 73);
            BackBtn.Name = "BackBtn";
            BackBtn.Size = new Size(94, 29);
            BackBtn.TabIndex = 6;
            BackBtn.Text = "Назад";
            BackBtn.UseVisualStyleBackColor = true;
            BackBtn.Click += BackBtnClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Silver;
            label1.Location = new Point(12, 80);
            label1.Name = "label1";
            label1.Size = new Size(547, 22);
            label1.TabIndex = 7;
            label1.Text = "*Для редактирования поставки нажмите на карточку поставки";
            // 
            // DeliveryCatalogForm
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1100, 533);
            Controls.Add(label1);
            Controls.Add(BackBtn);
            Controls.Add(AddDeliveryBtn);
            Controls.Add(ProductBtn);
            Controls.Add(ExitBtn);
            Controls.Add(fioLabel);
            Controls.Add(roleLabel);
            Controls.Add(DeliveryPanel);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "DeliveryCatalogForm";
            Text = "Поставки";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel DeliveryPanel;
        private Label roleLabel;
        private Label fioLabel;
        private Button ExitBtn;
        private Button ProductBtn;
        private Button AddDeliveryBtn;
        private Button BackBtn;
        private Label label1;
    }
}