namespace system
{
    partial class NewProduct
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
            this.newProductNotSell = new System.Windows.Forms.RadioButton();
            this.newProductSell = new System.Windows.Forms.RadioButton();
            this.saveBtn = new System.Windows.Forms.Button();
            this.newProductPrice = new System.Windows.Forms.TextBox();
            this.newProductDescription = new System.Windows.Forms.TextBox();
            this.newProductName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.newProductCategory = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // newProductNotSell
            // 
            this.newProductNotSell.AutoSize = true;
            this.newProductNotSell.Location = new System.Drawing.Point(399, 65);
            this.newProductNotSell.Margin = new System.Windows.Forms.Padding(2);
            this.newProductNotSell.Name = "newProductNotSell";
            this.newProductNotSell.Size = new System.Drawing.Size(58, 19);
            this.newProductNotSell.TabIndex = 47;
            this.newProductNotSell.Text = "품절";
            this.newProductNotSell.UseVisualStyleBackColor = true;
            // 
            // newProductSell
            // 
            this.newProductSell.AutoSize = true;
            this.newProductSell.Checked = true;
            this.newProductSell.Location = new System.Drawing.Point(299, 65);
            this.newProductSell.Margin = new System.Windows.Forms.Padding(2);
            this.newProductSell.Name = "newProductSell";
            this.newProductSell.Size = new System.Drawing.Size(73, 19);
            this.newProductSell.TabIndex = 46;
            this.newProductSell.TabStop = true;
            this.newProductSell.Text = "판매중";
            this.newProductSell.UseVisualStyleBackColor = true;
            // 
            // saveBtn
            // 
            this.saveBtn.Location = new System.Drawing.Point(401, 242);
            this.saveBtn.Margin = new System.Windows.Forms.Padding(2);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(93, 48);
            this.saveBtn.TabIndex = 45;
            this.saveBtn.Text = "저장";
            this.saveBtn.UseVisualStyleBackColor = true;
            this.saveBtn.Click += new System.EventHandler(this.saveBtn_Click);
            // 
            // newProductPrice
            // 
            this.newProductPrice.Location = new System.Drawing.Point(107, 205);
            this.newProductPrice.Margin = new System.Windows.Forms.Padding(2);
            this.newProductPrice.Name = "newProductPrice";
            this.newProductPrice.Size = new System.Drawing.Size(126, 25);
            this.newProductPrice.TabIndex = 43;
            // 
            // newProductDescription
            // 
            this.newProductDescription.Location = new System.Drawing.Point(107, 109);
            this.newProductDescription.Margin = new System.Windows.Forms.Padding(2);
            this.newProductDescription.Multiline = true;
            this.newProductDescription.Name = "newProductDescription";
            this.newProductDescription.Size = new System.Drawing.Size(126, 86);
            this.newProductDescription.TabIndex = 42;
            // 
            // newProductName
            // 
            this.newProductName.Location = new System.Drawing.Point(107, 70);
            this.newProductName.Margin = new System.Windows.Forms.Padding(2);
            this.newProductName.Name = "newProductName";
            this.newProductName.Size = new System.Drawing.Size(126, 25);
            this.newProductName.TabIndex = 41;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(297, 35);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 15);
            this.label6.TabIndex = 39;
            this.label6.Text = "판매여부";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 208);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 15);
            this.label5.TabIndex = 38;
            this.label5.Text = "단가";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 109);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 15);
            this.label3.TabIndex = 37;
            this.label3.Text = "상품설명";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 72);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 36;
            this.label2.Text = "상품명";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 35);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 35;
            this.label1.Text = "상품분류";
            // 
            // newProductCategory
            // 
            this.newProductCategory.FormattingEnabled = true;
            this.newProductCategory.Location = new System.Drawing.Point(107, 32);
            this.newProductCategory.Name = "newProductCategory";
            this.newProductCategory.Size = new System.Drawing.Size(121, 23);
            this.newProductCategory.TabIndex = 50;
            // 
            // NewProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 308);
            this.Controls.Add(this.newProductCategory);
            this.Controls.Add(this.newProductNotSell);
            this.Controls.Add(this.newProductSell);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this.newProductPrice);
            this.Controls.Add(this.newProductDescription);
            this.Controls.Add(this.newProductName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "NewProduct";
            this.Text = "상품 등록";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.RadioButton newProductNotSell;
        private System.Windows.Forms.RadioButton newProductSell;
        private System.Windows.Forms.Button saveBtn;
        private System.Windows.Forms.TextBox newProductPrice;
        private System.Windows.Forms.TextBox newProductDescription;
        private System.Windows.Forms.TextBox newProductName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox newProductCategory;
    }
}