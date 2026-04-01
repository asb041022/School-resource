namespace system
{
    partial class SellProduct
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
            this.productGrid = new System.Windows.Forms.DataGridView();
            this.clientGrid = new System.Windows.Forms.DataGridView();
            this.clientName = new System.Windows.Forms.TextBox();
            this.clientSelectBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.sellBtn = new System.Windows.Forms.Button();
            this.productTxt = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.productCount = new System.Windows.Forms.TextBox();
            this.delBtn = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.selectedPrice = new System.Windows.Forms.Label();
            this.insertBtn = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.selectedClientName = new System.Windows.Forms.Label();
            this.shoppingGrid = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.sellClientSearch = new System.Windows.Forms.TextBox();
            this.sellClientSearchBtn = new System.Windows.Forms.Button();
            this.sellProductSearchBtn = new System.Windows.Forms.Button();
            this.sellProductSearch = new System.Windows.Forms.TextBox();
            this.sellProductCategory = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.productGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientGrid)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.shoppingGrid)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // productGrid
            // 
            this.productGrid.AllowUserToAddRows = false;
            this.productGrid.AllowUserToResizeColumns = false;
            this.productGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.productGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.productGrid.Location = new System.Drawing.Point(392, 101);
            this.productGrid.Margin = new System.Windows.Forms.Padding(2);
            this.productGrid.Name = "productGrid";
            this.productGrid.ReadOnly = true;
            this.productGrid.RowHeadersWidth = 82;
            this.productGrid.RowTemplate.Height = 37;
            this.productGrid.Size = new System.Drawing.Size(345, 500);
            this.productGrid.TabIndex = 3;
            this.productGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.productGrid_CellClick);
            // 
            // clientGrid
            // 
            this.clientGrid.AllowUserToAddRows = false;
            this.clientGrid.AllowUserToResizeColumns = false;
            this.clientGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.clientGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.clientGrid.Location = new System.Drawing.Point(27, 101);
            this.clientGrid.Margin = new System.Windows.Forms.Padding(2);
            this.clientGrid.Name = "clientGrid";
            this.clientGrid.ReadOnly = true;
            this.clientGrid.RowHeadersWidth = 82;
            this.clientGrid.RowTemplate.Height = 37;
            this.clientGrid.Size = new System.Drawing.Size(326, 500);
            this.clientGrid.TabIndex = 4;
            this.clientGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.clientGrid_CellClick);
            // 
            // clientName
            // 
            this.clientName.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.clientName.Location = new System.Drawing.Point(35, 33);
            this.clientName.Margin = new System.Windows.Forms.Padding(2);
            this.clientName.Name = "clientName";
            this.clientName.ReadOnly = true;
            this.clientName.Size = new System.Drawing.Size(169, 25);
            this.clientName.TabIndex = 5;
            // 
            // clientSelectBtn
            // 
            this.clientSelectBtn.Location = new System.Drawing.Point(228, 26);
            this.clientSelectBtn.Margin = new System.Windows.Forms.Padding(2);
            this.clientSelectBtn.Name = "clientSelectBtn";
            this.clientSelectBtn.Size = new System.Drawing.Size(62, 34);
            this.clientSelectBtn.TabIndex = 6;
            this.clientSelectBtn.Text = "선택";
            this.clientSelectBtn.UseVisualStyleBackColor = true;
            this.clientSelectBtn.Click += new System.EventHandler(this.selectBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 12F);
            this.label1.Location = new System.Drawing.Point(25, 38);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "회원";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("굴림", 12F);
            this.label2.Location = new System.Drawing.Point(391, 38);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "상품";
            // 
            // sellBtn
            // 
            this.sellBtn.Font = new System.Drawing.Font("굴림", 11F);
            this.sellBtn.Location = new System.Drawing.Point(910, 631);
            this.sellBtn.Margin = new System.Windows.Forms.Padding(2);
            this.sellBtn.Name = "sellBtn";
            this.sellBtn.Size = new System.Drawing.Size(105, 54);
            this.sellBtn.TabIndex = 10;
            this.sellBtn.Text = "판매";
            this.sellBtn.UseVisualStyleBackColor = true;
            this.sellBtn.Click += new System.EventHandler(this.sellBtn_Click);
            // 
            // productTxt
            // 
            this.productTxt.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.productTxt.Location = new System.Drawing.Point(11, 60);
            this.productTxt.Margin = new System.Windows.Forms.Padding(2);
            this.productTxt.Name = "productTxt";
            this.productTxt.ReadOnly = true;
            this.productTxt.Size = new System.Drawing.Size(190, 25);
            this.productTxt.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 27);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 15);
            this.label3.TabIndex = 11;
            this.label3.Text = "상품 이름";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(230, 27);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(37, 15);
            this.label4.TabIndex = 13;
            this.label4.Text = "개수";
            // 
            // productCount
            // 
            this.productCount.Location = new System.Drawing.Point(233, 60);
            this.productCount.Margin = new System.Windows.Forms.Padding(2);
            this.productCount.Name = "productCount";
            this.productCount.Size = new System.Drawing.Size(84, 25);
            this.productCount.TabIndex = 12;
            // 
            // delBtn
            // 
            this.delBtn.Font = new System.Drawing.Font("굴림", 11F);
            this.delBtn.Location = new System.Drawing.Point(1049, 631);
            this.delBtn.Margin = new System.Windows.Forms.Padding(2);
            this.delBtn.Name = "delBtn";
            this.delBtn.Size = new System.Drawing.Size(105, 54);
            this.delBtn.TabIndex = 14;
            this.delBtn.Text = "취소";
            this.delBtn.UseVisualStyleBackColor = true;
            this.delBtn.Click += new System.EventHandler(this.delBtn_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.clientSelectBtn);
            this.groupBox1.Controls.Add(this.clientName);
            this.groupBox1.Location = new System.Drawing.Point(27, 615);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(326, 80);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "주문자 선택";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("굴림", 9.5F);
            this.label6.Location = new System.Drawing.Point(183, 27);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 16);
            this.label6.TabIndex = 20;
            this.label6.Text = "총 주문 금액";
            // 
            // selectedPrice
            // 
            this.selectedPrice.AutoSize = true;
            this.selectedPrice.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.selectedPrice.Font = new System.Drawing.Font("굴림", 11F);
            this.selectedPrice.Location = new System.Drawing.Point(182, 56);
            this.selectedPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.selectedPrice.Name = "selectedPrice";
            this.selectedPrice.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.selectedPrice.Size = new System.Drawing.Size(58, 27);
            this.selectedPrice.TabIndex = 19;
            this.selectedPrice.Text = "\\ 0";
            // 
            // insertBtn
            // 
            this.insertBtn.Font = new System.Drawing.Font("굴림", 11F);
            this.insertBtn.Location = new System.Drawing.Point(750, 222);
            this.insertBtn.Margin = new System.Windows.Forms.Padding(2);
            this.insertBtn.Name = "insertBtn";
            this.insertBtn.Size = new System.Drawing.Size(70, 44);
            this.insertBtn.TabIndex = 7;
            this.insertBtn.Text = "추가";
            this.insertBtn.UseVisualStyleBackColor = true;
            this.insertBtn.Click += new System.EventHandler(this.insertBtn_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("굴림", 9.5F);
            this.label7.Location = new System.Drawing.Point(40, 27);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 16);
            this.label7.TabIndex = 21;
            this.label7.Text = "주문자";
            // 
            // selectedClientName
            // 
            this.selectedClientName.AutoSize = true;
            this.selectedClientName.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.selectedClientName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.selectedClientName.Font = new System.Drawing.Font("굴림", 11F);
            this.selectedClientName.Location = new System.Drawing.Point(39, 56);
            this.selectedClientName.Margin = new System.Windows.Forms.Padding(0);
            this.selectedClientName.Name = "selectedClientName";
            this.selectedClientName.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.selectedClientName.Size = new System.Drawing.Size(101, 27);
            this.selectedClientName.TabIndex = 22;
            this.selectedClientName.Text = "사용자명";
            this.selectedClientName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // shoppingGrid
            // 
            this.shoppingGrid.AllowUserToAddRows = false;
            this.shoppingGrid.AllowUserToResizeColumns = false;
            this.shoppingGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.shoppingGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.shoppingGrid.Location = new System.Drawing.Point(834, 101);
            this.shoppingGrid.Name = "shoppingGrid";
            this.shoppingGrid.ReadOnly = true;
            this.shoppingGrid.RowHeadersWidth = 51;
            this.shoppingGrid.RowTemplate.Height = 27;
            this.shoppingGrid.Size = new System.Drawing.Size(387, 384);
            this.shoppingGrid.TabIndex = 23;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.productCount);
            this.groupBox2.Controls.Add(this.productTxt);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Location = new System.Drawing.Point(393, 615);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(345, 100);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "상품 선택";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.selectedPrice);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.selectedClientName);
            this.groupBox3.Location = new System.Drawing.Point(834, 501);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(387, 100);
            this.groupBox3.TabIndex = 24;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "주문 확인";
            // 
            // deleteBtn
            // 
            this.deleteBtn.Font = new System.Drawing.Font("굴림", 11F);
            this.deleteBtn.Location = new System.Drawing.Point(750, 304);
            this.deleteBtn.Margin = new System.Windows.Forms.Padding(2);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(70, 44);
            this.deleteBtn.TabIndex = 25;
            this.deleteBtn.Text = "취소";
            this.deleteBtn.UseVisualStyleBackColor = true;
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("굴림", 12F);
            this.label5.Location = new System.Drawing.Point(830, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 20);
            this.label5.TabIndex = 26;
            this.label5.Text = "주문 목록";
            // 
            // sellClientSearch
            // 
            this.sellClientSearch.Location = new System.Drawing.Point(29, 63);
            this.sellClientSearch.Name = "sellClientSearch";
            this.sellClientSearch.Size = new System.Drawing.Size(261, 25);
            this.sellClientSearch.TabIndex = 27;
            // 
            // sellClientSearchBtn
            // 
            this.sellClientSearchBtn.Location = new System.Drawing.Point(295, 61);
            this.sellClientSearchBtn.Margin = new System.Windows.Forms.Padding(2);
            this.sellClientSearchBtn.Name = "sellClientSearchBtn";
            this.sellClientSearchBtn.Size = new System.Drawing.Size(62, 29);
            this.sellClientSearchBtn.TabIndex = 7;
            this.sellClientSearchBtn.Text = "검색";
            this.sellClientSearchBtn.UseVisualStyleBackColor = true;
            this.sellClientSearchBtn.Click += new System.EventHandler(this.sellClientSearchBtn_Click);
            // 
            // sellProductSearchBtn
            // 
            this.sellProductSearchBtn.Location = new System.Drawing.Point(675, 63);
            this.sellProductSearchBtn.Margin = new System.Windows.Forms.Padding(2);
            this.sellProductSearchBtn.Name = "sellProductSearchBtn";
            this.sellProductSearchBtn.Size = new System.Drawing.Size(62, 29);
            this.sellProductSearchBtn.TabIndex = 28;
            this.sellProductSearchBtn.Text = "검색";
            this.sellProductSearchBtn.UseVisualStyleBackColor = true;
            this.sellProductSearchBtn.Click += new System.EventHandler(this.sellProductSearchBtn_Click);
            // 
            // sellProductSearch
            // 
            this.sellProductSearch.Location = new System.Drawing.Point(479, 65);
            this.sellProductSearch.Name = "sellProductSearch";
            this.sellProductSearch.Size = new System.Drawing.Size(191, 25);
            this.sellProductSearch.TabIndex = 29;
            // 
            // sellProductCategory
            // 
            this.sellProductCategory.FormattingEnabled = true;
            this.sellProductCategory.Location = new System.Drawing.Point(392, 67);
            this.sellProductCategory.Name = "sellProductCategory";
            this.sellProductCategory.Size = new System.Drawing.Size(81, 23);
            this.sellProductCategory.TabIndex = 51;
            this.sellProductCategory.SelectedIndexChanged += new System.EventHandler(this.sellProductCategory_SelectedIndexChanged);
            // 
            // SellProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1242, 740);
            this.Controls.Add(this.sellProductCategory);
            this.Controls.Add(this.sellProductSearchBtn);
            this.Controls.Add(this.sellProductSearch);
            this.Controls.Add(this.sellClientSearchBtn);
            this.Controls.Add(this.sellClientSearch);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.shoppingGrid);
            this.Controls.Add(this.insertBtn);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.delBtn);
            this.Controls.Add(this.sellBtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.clientGrid);
            this.Controls.Add(this.productGrid);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "SellProduct";
            this.Text = "sellProduct";
            this.Load += new System.EventHandler(this.SellProduct_Load);
            ((System.ComponentModel.ISupportInitialize)(this.productGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientGrid)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.shoppingGrid)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView productGrid;
        private System.Windows.Forms.DataGridView clientGrid;
        private System.Windows.Forms.TextBox clientName;
        private System.Windows.Forms.Button clientSelectBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button sellBtn;
        private System.Windows.Forms.TextBox productTxt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox productCount;
        private System.Windows.Forms.Button delBtn;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label selectedPrice;
        private System.Windows.Forms.Button insertBtn;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label selectedClientName;
        private System.Windows.Forms.DataGridView shoppingGrid;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox sellClientSearch;
        private System.Windows.Forms.Button sellClientSearchBtn;
        private System.Windows.Forms.Button sellProductSearchBtn;
        private System.Windows.Forms.TextBox sellProductSearch;
        private System.Windows.Forms.ComboBox sellProductCategory;
    }
}