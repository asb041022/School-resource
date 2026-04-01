namespace system
{
    partial class Product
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
            this.DBGrid = new System.Windows.Forms.DataGridView();
            this.newProductBtn = new System.Windows.Forms.Button();
            this.setProductBtn = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.selectName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.searchBtn = new System.Windows.Forms.Button();
            this.searchTxt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.DBOpenBtn = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.searchCategory = new System.Windows.Forms.ComboBox();
            this.selectCategory = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DBGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // DBGrid
            // 
            this.DBGrid.AllowUserToAddRows = false;
            this.DBGrid.AllowUserToResizeColumns = false;
            this.DBGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DBGrid.Location = new System.Drawing.Point(44, 182);
            this.DBGrid.Margin = new System.Windows.Forms.Padding(2);
            this.DBGrid.Name = "DBGrid";
            this.DBGrid.ReadOnly = true;
            this.DBGrid.RowHeadersWidth = 82;
            this.DBGrid.RowTemplate.Height = 37;
            this.DBGrid.Size = new System.Drawing.Size(606, 238);
            this.DBGrid.TabIndex = 2;
            this.DBGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DBGrid_CellClick);
            // 
            // newProductBtn
            // 
            this.newProductBtn.Location = new System.Drawing.Point(530, 140);
            this.newProductBtn.Margin = new System.Windows.Forms.Padding(2);
            this.newProductBtn.Name = "newProductBtn";
            this.newProductBtn.Size = new System.Drawing.Size(97, 27);
            this.newProductBtn.TabIndex = 26;
            this.newProductBtn.Text = "신규 생성";
            this.newProductBtn.UseVisualStyleBackColor = true;
            this.newProductBtn.Click += new System.EventHandler(this.newProductBtn_Click);
            // 
            // setProductBtn
            // 
            this.setProductBtn.Location = new System.Drawing.Point(415, 140);
            this.setProductBtn.Margin = new System.Windows.Forms.Padding(2);
            this.setProductBtn.Name = "setProductBtn";
            this.setProductBtn.Size = new System.Drawing.Size(97, 27);
            this.setProductBtn.TabIndex = 25;
            this.setProductBtn.Text = "정보 수정";
            this.setProductBtn.UseVisualStyleBackColor = true;
            this.setProductBtn.Click += new System.EventHandler(this.setProductBtn_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("굴림", 10F);
            this.label5.Location = new System.Drawing.Point(417, 22);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 17);
            this.label5.TabIndex = 24;
            this.label5.Text = "선택된 상품";
            // 
            // selectName
            // 
            this.selectName.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.selectName.Location = new System.Drawing.Point(503, 55);
            this.selectName.Margin = new System.Windows.Forms.Padding(2);
            this.selectName.Name = "selectName";
            this.selectName.ReadOnly = true;
            this.selectName.Size = new System.Drawing.Size(133, 25);
            this.selectName.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("굴림", 10F);
            this.label4.Location = new System.Drawing.Point(417, 60);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 17);
            this.label4.TabIndex = 21;
            this.label4.Text = "상품명";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("굴림", 10F);
            this.label3.Location = new System.Drawing.Point(417, 97);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 17);
            this.label3.TabIndex = 20;
            this.label3.Text = "상품분류";
            // 
            // searchBtn
            // 
            this.searchBtn.Location = new System.Drawing.Point(285, 53);
            this.searchBtn.Margin = new System.Windows.Forms.Padding(2);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new System.Drawing.Size(62, 33);
            this.searchBtn.TabIndex = 19;
            this.searchBtn.Text = "검색";
            this.searchBtn.UseVisualStyleBackColor = true;
            this.searchBtn.Click += new System.EventHandler(this.searchBtn_Click_1);
            // 
            // searchTxt
            // 
            this.searchTxt.Location = new System.Drawing.Point(146, 56);
            this.searchTxt.Margin = new System.Windows.Forms.Padding(2);
            this.searchTxt.Name = "searchTxt";
            this.searchTxt.Size = new System.Drawing.Size(133, 25);
            this.searchTxt.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("굴림", 10F);
            this.label2.Location = new System.Drawing.Point(48, 22);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 17);
            this.label2.TabIndex = 17;
            this.label2.Text = "상품 검색";
            // 
            // DBOpenBtn
            // 
            this.DBOpenBtn.Location = new System.Drawing.Point(172, 140);
            this.DBOpenBtn.Margin = new System.Windows.Forms.Padding(2);
            this.DBOpenBtn.Name = "DBOpenBtn";
            this.DBOpenBtn.Size = new System.Drawing.Size(97, 27);
            this.DBOpenBtn.TabIndex = 16;
            this.DBOpenBtn.Text = "조회";
            this.DBOpenBtn.UseVisualStyleBackColor = true;
            this.DBOpenBtn.Click += new System.EventHandler(this.DBOpenBtn_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("굴림", 10F);
            this.label6.Location = new System.Drawing.Point(60, 144);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 17);
            this.label6.TabIndex = 15;
            this.label6.Text = "전체 상품";
            // 
            // searchCategory
            // 
            this.searchCategory.FormattingEnabled = true;
            this.searchCategory.Items.AddRange(new object[] {
            "식사",
            "라면",
            "분식",
            "음료",
            "과자",
            "기타"});
            this.searchCategory.Location = new System.Drawing.Point(146, 96);
            this.searchCategory.Name = "searchCategory";
            this.searchCategory.Size = new System.Drawing.Size(133, 23);
            this.searchCategory.TabIndex = 52;
            this.searchCategory.SelectedIndexChanged += new System.EventHandler(this.searchCategory_SelectedIndexChanged);
            // 
            // selectCategory
            // 
            this.selectCategory.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.selectCategory.Location = new System.Drawing.Point(503, 95);
            this.selectCategory.Margin = new System.Windows.Forms.Padding(2);
            this.selectCategory.Name = "selectCategory";
            this.selectCategory.ReadOnly = true;
            this.selectCategory.Size = new System.Drawing.Size(133, 25);
            this.selectCategory.TabIndex = 53;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 10F);
            this.label1.Location = new System.Drawing.Point(48, 60);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 17);
            this.label1.TabIndex = 55;
            this.label1.Text = "상품명";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("굴림", 10F);
            this.label7.Location = new System.Drawing.Point(48, 97);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 17);
            this.label7.TabIndex = 54;
            this.label7.Text = "상품분류";
            // 
            // Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 448);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.selectCategory);
            this.Controls.Add(this.searchCategory);
            this.Controls.Add(this.newProductBtn);
            this.Controls.Add(this.setProductBtn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.selectName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.searchBtn);
            this.Controls.Add(this.searchTxt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DBOpenBtn);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.DBGrid);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Product";
            this.Text = "Product";
            ((System.ComponentModel.ISupportInitialize)(this.DBGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView DBGrid;
        private System.Windows.Forms.Button newProductBtn;
        private System.Windows.Forms.Button setProductBtn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox selectName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button searchBtn;
        private System.Windows.Forms.TextBox searchTxt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button DBOpenBtn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox searchCategory;
        private System.Windows.Forms.TextBox selectCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
    }
}