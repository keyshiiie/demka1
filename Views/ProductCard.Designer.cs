namespace demka1.Views
{
    partial class ProductCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            photoBox = new PictureBox();
            categoryNameLabel = new Label();
            descriptionLabel = new Label();
            providerLabel = new Label();
            priceLabel = new Label();
            priceDiscountLabel = new Label();
            unitLabel = new Label();
            countLabel = new Label();
            discountLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)photoBox).BeginInit();
            SuspendLayout();
            // 
            // photoBox
            // 
            photoBox.Location = new Point(4, 3);
            photoBox.Margin = new Padding(4, 3, 4, 3);
            photoBox.Name = "photoBox";
            photoBox.Size = new Size(282, 241);
            photoBox.SizeMode = PictureBoxSizeMode.Zoom;
            photoBox.TabIndex = 0;
            photoBox.TabStop = false;
            // 
            // categoryNameLabel
            // 
            categoryNameLabel.AutoSize = true;
            categoryNameLabel.Location = new Point(331, 18);
            categoryNameLabel.Margin = new Padding(4, 0, 4, 0);
            categoryNameLabel.Name = "categoryNameLabel";
            categoryNameLabel.Size = new Size(20, 22);
            categoryNameLabel.TabIndex = 2;
            categoryNameLabel.Text = "1";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new Point(331, 54);
            descriptionLabel.Margin = new Padding(4, 0, 4, 0);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(20, 22);
            descriptionLabel.TabIndex = 3;
            descriptionLabel.Text = "2";
            // 
            // providerLabel
            // 
            providerLabel.AutoSize = true;
            providerLabel.Location = new Point(331, 91);
            providerLabel.Margin = new Padding(4, 0, 4, 0);
            providerLabel.Name = "providerLabel";
            providerLabel.Size = new Size(20, 22);
            providerLabel.TabIndex = 4;
            providerLabel.Text = "3";
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Location = new Point(331, 130);
            priceLabel.Margin = new Padding(4, 0, 4, 0);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new Size(20, 22);
            priceLabel.TabIndex = 5;
            priceLabel.Text = "4";
            // 
            // priceDiscountLabel
            // 
            priceDiscountLabel.AutoSize = true;
            priceDiscountLabel.Location = new Point(493, 130);
            priceDiscountLabel.Margin = new Padding(4, 0, 4, 0);
            priceDiscountLabel.Name = "priceDiscountLabel";
            priceDiscountLabel.Size = new Size(20, 22);
            priceDiscountLabel.TabIndex = 6;
            priceDiscountLabel.Text = "5";
            // 
            // unitLabel
            // 
            unitLabel.AutoSize = true;
            unitLabel.Location = new Point(331, 173);
            unitLabel.Margin = new Padding(4, 0, 4, 0);
            unitLabel.Name = "unitLabel";
            unitLabel.Size = new Size(20, 22);
            unitLabel.TabIndex = 8;
            unitLabel.Text = "7";
            // 
            // countLabel
            // 
            countLabel.AutoSize = true;
            countLabel.Location = new Point(331, 213);
            countLabel.Margin = new Padding(4, 0, 4, 0);
            countLabel.Name = "countLabel";
            countLabel.Size = new Size(20, 22);
            countLabel.TabIndex = 9;
            countLabel.Text = "8";
            // 
            // discountLabel
            // 
            discountLabel.AutoSize = true;
            discountLabel.Location = new Point(1118, 116);
            discountLabel.Margin = new Padding(4, 0, 4, 0);
            discountLabel.Name = "discountLabel";
            discountLabel.Size = new Size(20, 22);
            discountLabel.TabIndex = 10;
            discountLabel.Text = "9";
            // 
            // ProductCard
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(discountLabel);
            Controls.Add(countLabel);
            Controls.Add(unitLabel);
            Controls.Add(priceDiscountLabel);
            Controls.Add(priceLabel);
            Controls.Add(providerLabel);
            Controls.Add(descriptionLabel);
            Controls.Add(categoryNameLabel);
            Controls.Add(photoBox);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "ProductCard";
            Size = new Size(1230, 248);
            ((System.ComponentModel.ISupportInitialize)photoBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox photoBox;
        private Label categoryNameLabel;
        private Label descriptionLabel;
        private Label providerLabel;
        private Label priceLabel;
        private Label priceDiscountLabel;
        private Label unitLabel;
        private Label countLabel;
        private Label discountLabel;
    }
}
