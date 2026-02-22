namespace demka1.Views
{
    partial class EditDeliveryForm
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
            SaveButton = new Button();
            DeliveryGrid = new DataGridView();
            IdColumn = new DataGridViewTextBoxColumn();
            DeliveryDateColumn = new DataGridViewTextBoxColumn();
            IdStatusColumn = new DataGridViewComboBoxColumn();
            DeleteBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)DeliveryGrid).BeginInit();
            SuspendLayout();
            // 
            // SaveButton
            // 
            SaveButton.Cursor = Cursors.Hand;
            SaveButton.Location = new Point(319, 278);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(130, 29);
            SaveButton.TabIndex = 0;
            SaveButton.Text = "Сохранить";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveBtnClick;
            // 
            // DeliveryGrid
            // 
            DeliveryGrid.AllowUserToAddRows = false;
            DeliveryGrid.AllowUserToDeleteRows = false;
            DeliveryGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DeliveryGrid.Columns.AddRange(new DataGridViewColumn[] { IdColumn, DeliveryDateColumn, IdStatusColumn });
            DeliveryGrid.Location = new Point(12, 12);
            DeliveryGrid.Name = "DeliveryGrid";
            DeliveryGrid.RowHeadersWidth = 51;
            DeliveryGrid.Size = new Size(437, 229);
            DeliveryGrid.TabIndex = 1;
            // 
            // IdColumn
            // 
            IdColumn.HeaderText = "Номер поставки";
            IdColumn.MinimumWidth = 6;
            IdColumn.Name = "IdColumn";
            IdColumn.ReadOnly = true;
            IdColumn.Width = 125;
            // 
            // DeliveryDateColumn
            // 
            DeliveryDateColumn.HeaderText = "Дата поставки";
            DeliveryDateColumn.MinimumWidth = 6;
            DeliveryDateColumn.Name = "DeliveryDateColumn";
            DeliveryDateColumn.Width = 125;
            // 
            // IdStatusColumn
            // 
            IdStatusColumn.HeaderText = "Статус";
            IdStatusColumn.MinimumWidth = 6;
            IdStatusColumn.Name = "IdStatusColumn";
            IdStatusColumn.Width = 125;
            // 
            // DeleteBtn
            // 
            DeleteBtn.Cursor = Cursors.Hand;
            DeleteBtn.Location = new Point(175, 278);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(138, 29);
            DeleteBtn.TabIndex = 2;
            DeleteBtn.Text = "Удалить";
            DeleteBtn.UseVisualStyleBackColor = true;
            DeleteBtn.Click += DeleteBtnClick;
            // 
            // EditDeliveryForm
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(460, 322);
            Controls.Add(DeleteBtn);
            Controls.Add(DeliveryGrid);
            Controls.Add(SaveButton);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "EditDeliveryForm";
            Text = "EditDeliveryForm";
            ((System.ComponentModel.ISupportInitialize)DeliveryGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button SaveButton;
        private DataGridView DeliveryGrid;
        private DataGridViewTextBoxColumn IdColumn;
        private DataGridViewTextBoxColumn DeliveryDateColumn;
        private DataGridViewComboBoxColumn IdStatusColumn;
        private Button DeleteBtn;
    }
}