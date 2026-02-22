namespace demka1.Views
{
    partial class EditProductForm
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
            SaveBtn = new Button();
            DeleteBtn = new Button();
            ProductGrid = new DataGridView();
            IdColumn = new DataGridViewTextBoxColumn();
            NameColumn = new DataGridViewTextBoxColumn();
            UnitColumn = new DataGridViewTextBoxColumn();
            PriceColumn = new DataGridViewTextBoxColumn();
            DiscountColumn = new DataGridViewTextBoxColumn();
            CountColumn = new DataGridViewTextBoxColumn();
            DescriptionColumn = new DataGridViewTextBoxColumn();
            ProviderColumn = new DataGridViewComboBoxColumn();
            CategoryColumn = new DataGridViewComboBoxColumn();
            PhotoNameTB = new TextBox();
            PhotoBox = new PictureBox();
            ChousePhotoBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)ProductGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PhotoBox).BeginInit();
            SuspendLayout();
            // 
            // SaveBtn
            // 
            SaveBtn.Cursor = Cursors.Hand;
            SaveBtn.Location = new Point(1036, 256);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(163, 29);
            SaveBtn.TabIndex = 0;
            SaveBtn.Text = "Сохранить";
            SaveBtn.UseVisualStyleBackColor = true;
            SaveBtn.Click += SaveBtnClick;
            // 
            // DeleteBtn
            // 
            DeleteBtn.Cursor = Cursors.Hand;
            DeleteBtn.Location = new Point(816, 256);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(214, 29);
            DeleteBtn.TabIndex = 1;
            DeleteBtn.Text = "Удалить товар";
            DeleteBtn.UseVisualStyleBackColor = true;
            DeleteBtn.Click += DeleteBtnClick;
            // 
            // ProductGrid
            // 
            ProductGrid.AllowUserToAddRows = false;
            ProductGrid.AllowUserToDeleteRows = false;
            ProductGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ProductGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ProductGrid.Columns.AddRange(new DataGridViewColumn[] { IdColumn, NameColumn, UnitColumn, PriceColumn, DiscountColumn, CountColumn, DescriptionColumn, ProviderColumn, CategoryColumn });
            ProductGrid.Location = new Point(12, 12);
            ProductGrid.Name = "ProductGrid";
            ProductGrid.RowHeadersWidth = 51;
            ProductGrid.Size = new Size(1187, 216);
            ProductGrid.TabIndex = 2;
            // 
            // IdColumn
            // 
            IdColumn.HeaderText = "Номер товара";
            IdColumn.MinimumWidth = 6;
            IdColumn.Name = "IdColumn";
            IdColumn.ReadOnly = true;
            IdColumn.Width = 125;
            // 
            // NameColumn
            // 
            NameColumn.HeaderText = "Название";
            NameColumn.MinimumWidth = 6;
            NameColumn.Name = "NameColumn";
            NameColumn.Width = 125;
            // 
            // UnitColumn
            // 
            UnitColumn.HeaderText = "Единица измерения";
            UnitColumn.MinimumWidth = 6;
            UnitColumn.Name = "UnitColumn";
            UnitColumn.ReadOnly = true;
            UnitColumn.Width = 125;
            // 
            // PriceColumn
            // 
            PriceColumn.HeaderText = "Цена";
            PriceColumn.MinimumWidth = 6;
            PriceColumn.Name = "PriceColumn";
            PriceColumn.Width = 125;
            // 
            // DiscountColumn
            // 
            DiscountColumn.HeaderText = "Скидка";
            DiscountColumn.MinimumWidth = 6;
            DiscountColumn.Name = "DiscountColumn";
            DiscountColumn.Width = 125;
            // 
            // CountColumn
            // 
            CountColumn.HeaderText = "Количество";
            CountColumn.MinimumWidth = 6;
            CountColumn.Name = "CountColumn";
            CountColumn.Width = 125;
            // 
            // DescriptionColumn
            // 
            DescriptionColumn.HeaderText = "Описание";
            DescriptionColumn.MinimumWidth = 6;
            DescriptionColumn.Name = "DescriptionColumn";
            DescriptionColumn.Width = 125;
            // 
            // ProviderColumn
            // 
            ProviderColumn.HeaderText = "Поставщик";
            ProviderColumn.MinimumWidth = 6;
            ProviderColumn.Name = "ProviderColumn";
            ProviderColumn.Width = 125;
            // 
            // CategoryColumn
            // 
            CategoryColumn.HeaderText = "Категория";
            CategoryColumn.MinimumWidth = 6;
            CategoryColumn.Name = "CategoryColumn";
            CategoryColumn.Width = 125;
            // 
            // PhotoNameTB
            // 
            PhotoNameTB.Location = new Point(291, 234);
            PhotoNameTB.Name = "PhotoNameTB";
            PhotoNameTB.Size = new Size(214, 30);
            PhotoNameTB.TabIndex = 3;
            // 
            // PhotoBox
            // 
            PhotoBox.Location = new Point(12, 234);
            PhotoBox.Name = "PhotoBox";
            PhotoBox.Size = new Size(273, 249);
            PhotoBox.SizeMode = PictureBoxSizeMode.Zoom;
            PhotoBox.TabIndex = 4;
            PhotoBox.TabStop = false;
            // 
            // ChousePhotoBtn
            // 
            ChousePhotoBtn.Cursor = Cursors.Hand;
            ChousePhotoBtn.Location = new Point(291, 270);
            ChousePhotoBtn.Name = "ChousePhotoBtn";
            ChousePhotoBtn.Size = new Size(214, 29);
            ChousePhotoBtn.TabIndex = 5;
            ChousePhotoBtn.Text = "Выбрать фото";
            ChousePhotoBtn.UseVisualStyleBackColor = true;
            ChousePhotoBtn.Click += ChousePhotoBtnClick;
            // 
            // EditProductForm
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1211, 495);
            Controls.Add(ChousePhotoBtn);
            Controls.Add(PhotoBox);
            Controls.Add(PhotoNameTB);
            Controls.Add(ProductGrid);
            Controls.Add(DeleteBtn);
            Controls.Add(SaveBtn);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "EditProductForm";
            Text = "EditProductForm";
            ((System.ComponentModel.ISupportInitialize)ProductGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)PhotoBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button SaveBtn;
        private Button DeleteBtn;
        private DataGridView ProductGrid;
        private TextBox PhotoNameTB;
        private PictureBox PhotoBox;
        private Button ChousePhotoBtn;
        private DataGridViewTextBoxColumn IdColumn;
        private DataGridViewTextBoxColumn NameColumn;
        private DataGridViewTextBoxColumn UnitColumn;
        private DataGridViewTextBoxColumn PriceColumn;
        private DataGridViewTextBoxColumn DiscountColumn;
        private DataGridViewTextBoxColumn CountColumn;
        private DataGridViewTextBoxColumn DescriptionColumn;
        private DataGridViewComboBoxColumn ProviderColumn;
        private DataGridViewComboBoxColumn CategoryColumn;
    }
}