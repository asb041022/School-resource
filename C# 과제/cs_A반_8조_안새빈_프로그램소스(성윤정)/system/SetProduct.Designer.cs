namespace system
{
    partial class SetProduct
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
            this.saveBtn = new System.Windows.Forms.Button();
            this.setProductPrice = new System.Windows.Forms.TextBox();
            this.setProductDescription = new System.Windows.Forms.TextBox();
            this.setProductName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.setProductSell = new System.Windows.Forms.RadioButton();
            this.setProductNotSell = new System.Windows.Forms.RadioButton();
            this.setProductCategory = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // saveBtn
            // 
            this.saveBtn.Location = new System.Drawing.Point(401, 242);
            this.saveBtn.Margin = new System.Windows.Forms.Padding(2);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(93, 48);
            this.saveBtn.TabIndex = 31;
            this.saveBtn.Text = "저장";
            this.saveBtn.UseVisualStyleBackColor = true;
            this.saveBtn.Click += new System.EventHandler(this.saveBtn_Click);
            // 
            // setProductPrice
            // 
            this.setProductPrice.Location = new System.Drawing.Point(107, 205);
            this.setProductPrice.Margin = new System.Windows.Forms.Padding(2);
            this.setProductPrice.Name = "setProductPrice";
            this.setProductPrice.Size = new System.Drawing.Size(126, 25);
            this.setProductPrice.TabIndex = 28;
            // 
            // setProductDescription
            // 
            this.setProductDescription.Location = new System.Drawing.Point(107, 109);
            this.setProductDescription.Margin = new System.Windows.Forms.Padding(2);
            this.setProductDescription.Multiline = true;
            this.setProductDescription.Name = "setProductDescription";
            this.setProductDescription.Size = new System.Drawing.Size(126, 86);
            this.setProductDescription.TabIndex = 26;
            // 
            // setProductName
            // 
            this.setProductName.Location = new System.Drawing.Point(107, 70);
            this.setProductName.Margin = new System.Windows.Forms.Padding(2);
            this.setProductName.Name = "setProductName";
            this.setProductName.Size = new System.Drawing.Size(126, 25);
            this.setProductName.TabIndex = 25;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 208);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 15);
            this.label5.TabIndex = 21;
            this.label5.Text = "단가";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 109);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 15);
            this.label3.TabIndex = 19;
            this.label3.Text = "상품설명";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 72);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 18;
            this.label2.Text = "상품명";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 35);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 17;
            this.label1.Text = "상품분류";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(297, 35);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 15);
            this.label6.TabIndex = 22;
            this.label6.Text = "판매여부";
            // 
            // setProductSell
            // 
            this.setProductSell.AutoSize = true;
            this.setProductSell.Location = new System.Drawing.Point(299, 66);
            this.setProductSell.Margin = new System.Windows.Forms.Padding(2);
            this.setProductSell.Name = "setProductSell";
            this.setProductSell.Size = new System.Drawing.Size(73, 19);
            this.setProductSell.TabIndex = 32;
            this.setProductSell.TabStop = true;
            this.setProductSell.Text = "판매중";
            this.setProductSell.UseVisualStyleBackColor = true;
            // 
            // setProductNotSell
            // 
            this.setProductNotSell.AutoSize = true;
            this.setProductNotSell.Location = new System.Drawing.Point(399, 66);
            this.setProductNotSell.Margin = new System.Windows.Forms.Padding(2);
            this.setProductNotSell.Name = "setProductNotSell";
            this.setProductNotSell.Size = new System.Drawing.Size(58, 19);
            this.setProductNotSell.TabIndex = 33;
            this.setProductNotSell.TabStop = true;
            this.setProductNotSell.Text = "품절";
            this.setProductNotSell.UseVisualStyleBackColor = true;
            // 
            // setProductCategory
            // 
            this.setProductCategory.FormattingEnabled = true;
            this.setProductCategory.Location = new System.Drawing.Point(107, 32);
            this.setProductCategory.Name = "setProductCategory";
            this.setProductCategory.Size = new System.Drawing.Size(126, 23);
            this.setProductCategory.TabIndex = 53;
            // 
            // SetProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 308);
            this.Controls.Add(this.setProductCategory);
            this.Controls.Add(this.setProductNotSell);
            this.Controls.Add(this.setProductSell);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this.setProductPrice);
            this.Controls.Add(this.setProductDescription);
            this.Controls.Add(this.setProductName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "SetProduct";
            this.Text = "상품정보 수정";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button saveBtn;
        private System.Windows.Forms.TextBox setProductPrice;
        private System.Windows.Forms.TextBox setProductDescription;
        private System.Windows.Forms.TextBox setProductName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton setProductSell;
        private System.Windows.Forms.RadioButton setProductNotSell;
        private System.Windows.Forms.ComboBox setProductCategory;
    }
}