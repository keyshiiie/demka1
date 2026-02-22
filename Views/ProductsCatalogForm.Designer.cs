namespace demka1
{
    partial class ProductsCatalogForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            fioLabel = new Label();
            roleLabel = new Label();
            ExitButton = new Button();
            ProductsPanel = new FlowLayoutPanel();
            SearchBox = new TextBox();
            FilterBox = new ComboBox();
            SortByCountBox = new ComboBox();
            DeliveryBtn = new Button();
            AddProduct = new Button();
            label1 = new Label();
            HintLabel = new Label();
            label3 = new Label();
            label4 = new Label();
            FilterPanel = new Panel();
            FilterPanel.SuspendLayout();
            SuspendLayout();
            // 
            // fioLabel
            // 
            fioLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fioLabel.AutoSize = true;
            fioLabel.Location = new Point(1120, 34);
            fioLabel.Margin = new Padding(4, 0, 4, 0);
            fioLabel.Name = "fioLabel";
            fioLabel.Size = new Size(54, 22);
            fioLabel.TabIndex = 0;
            fioLabel.Text = "ФИО";
            // 
            // roleLabel
            // 
            roleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            roleLabel.AutoSize = true;
            roleLabel.Location = new Point(1124, 9);
            roleLabel.Margin = new Padding(4, 0, 4, 0);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(50, 22);
            roleLabel.TabIndex = 1;
            roleLabel.Text = "Роль";
            // 
            // ExitButton
            // 
            ExitButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ExitButton.Cursor = Cursors.Hand;
            ExitButton.Location = new Point(1081, 59);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(94, 29);
            ExitButton.TabIndex = 2;
            ExitButton.Text = "Выход";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButtonClick;
            // 
            // ProductsPanel
            // 
            ProductsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ProductsPanel.AutoScroll = true;
            ProductsPanel.Cursor = Cursors.Hand;
            ProductsPanel.Location = new Point(12, 165);
            ProductsPanel.Name = "ProductsPanel";
            ProductsPanel.Size = new Size(1163, 394);
            ProductsPanel.TabIndex = 3;
            // 
            // SearchBox
            // 
            SearchBox.Location = new Point(14, 38);
            SearchBox.Name = "SearchBox";
            SearchBox.Size = new Size(214, 30);
            SearchBox.TabIndex = 4;
            // 
            // FilterBox
            // 
            FilterBox.Cursor = Cursors.Hand;
            FilterBox.DropDownStyle = ComboBoxStyle.DropDownList;
            FilterBox.FormattingEnabled = true;
            FilterBox.Location = new Point(234, 38);
            FilterBox.Name = "FilterBox";
            FilterBox.Size = new Size(214, 30);
            FilterBox.TabIndex = 5;
            // 
            // SortByCountBox
            // 
            SortByCountBox.Cursor = Cursors.Hand;
            SortByCountBox.DropDownStyle = ComboBoxStyle.DropDownList;
            SortByCountBox.FormattingEnabled = true;
            SortByCountBox.Location = new Point(459, 38);
            SortByCountBox.Name = "SortByCountBox";
            SortByCountBox.Size = new Size(214, 30);
            SortByCountBox.TabIndex = 6;
            // 
            // DeliveryBtn
            // 
            DeliveryBtn.Cursor = Cursors.Hand;
            DeliveryBtn.Location = new Point(229, 12);
            DeliveryBtn.Name = "DeliveryBtn";
            DeliveryBtn.Size = new Size(190, 29);
            DeliveryBtn.TabIndex = 7;
            DeliveryBtn.Text = "Поставки";
            DeliveryBtn.UseVisualStyleBackColor = true;
            DeliveryBtn.Click += DeliveryBtnClick;
            // 
            // AddProduct
            // 
            AddProduct.Cursor = Cursors.Hand;
            AddProduct.Location = new Point(12, 13);
            AddProduct.Name = "AddProduct";
            AddProduct.Size = new Size(211, 29);
            AddProduct.TabIndex = 8;
            AddProduct.Text = "Добавить товар";
            AddProduct.UseVisualStyleBackColor = true;
            AddProduct.Click += AddProductClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 13);
            label1.Name = "label1";
            label1.Size = new Size(70, 22);
            label1.TabIndex = 9;
            label1.Text = "Поиск:";
            // 
            // HintLabel
            // 
            HintLabel.AutoSize = true;
            HintLabel.ForeColor = Color.Silver;
            HintLabel.Location = new Point(12, 140);
            HintLabel.Name = "HintLabel";
            HintLabel.Size = new Size(442, 22);
            HintLabel.TabIndex = 10;
            HintLabel.Text = "*Для редактирования товара нажмите на карточку";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(235, 12);
            label3.Name = "label3";
            label3.Size = new Size(146, 22);
            label3.TabIndex = 12;
            label3.Text = "По поставщику:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(458, 11);
            label4.Name = "label4";
            label4.Size = new Size(226, 22);
            label4.TabIndex = 13;
            label4.Text = "По количеству на складе:";
            // 
            // FilterPanel
            // 
            FilterPanel.Controls.Add(label1);
            FilterPanel.Controls.Add(FilterBox);
            FilterPanel.Controls.Add(SortByCountBox);
            FilterPanel.Controls.Add(label3);
            FilterPanel.Controls.Add(SearchBox);
            FilterPanel.Controls.Add(label4);
            FilterPanel.Location = new Point(11, 59);
            FilterPanel.Name = "FilterPanel";
            FilterPanel.Size = new Size(692, 78);
            FilterPanel.TabIndex = 15;
            // 
            // ProductsCatalogForm
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1187, 571);
            Controls.Add(FilterPanel);
            Controls.Add(HintLabel);
            Controls.Add(AddProduct);
            Controls.Add(DeliveryBtn);
            Controls.Add(ProductsPanel);
            Controls.Add(ExitButton);
            Controls.Add(roleLabel);
            Controls.Add(fioLabel);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "ProductsCatalogForm";
            Text = "Каталог товаров";
            FilterPanel.ResumeLayout(false);
            FilterPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label fioLabel;
        private Label roleLabel;
        private Button ExitButton;
        private FlowLayoutPanel ProductsPanel;
        private TextBox SearchBox;
        private ComboBox FilterBox;
        private ComboBox SortByCountBox;
        private Button DeliveryBtn;
        private Button AddProduct;
        private Label label1;
        private Label HintLabel;
        private Label label3;
        private Label label4;
        private Panel FilterPanel;
    }
}
