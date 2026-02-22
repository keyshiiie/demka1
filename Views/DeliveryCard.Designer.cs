namespace demka1.Views
{
    partial class DeliveryCard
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
            idLabel = new Label();
            statusLabel = new Label();
            deliveryLabel = new Label();
            SuspendLayout();
            // 
            // idLabel
            // 
            idLabel.AutoSize = true;
            idLabel.Location = new Point(22, 19);
            idLabel.Margin = new Padding(4, 0, 4, 0);
            idLabel.Name = "idLabel";
            idLabel.Size = new Size(60, 22);
            idLabel.TabIndex = 0;
            idLabel.Text = "label1";
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(22, 57);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(60, 22);
            statusLabel.TabIndex = 1;
            statusLabel.Text = "label1";
            // 
            // deliveryLabel
            // 
            deliveryLabel.AutoSize = true;
            deliveryLabel.Location = new Point(892, 37);
            deliveryLabel.Name = "deliveryLabel";
            deliveryLabel.Size = new Size(60, 22);
            deliveryLabel.TabIndex = 2;
            deliveryLabel.Text = "label1";
            // 
            // DeliveryCard
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(deliveryLabel);
            Controls.Add(statusLabel);
            Controls.Add(idLabel);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 3, 4, 3);
            Name = "DeliveryCard";
            Size = new Size(1030, 102);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label idLabel;
        private Label statusLabel;
        private Label deliveryLabel;
    }
}
