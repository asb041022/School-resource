namespace system
{
    partial class Client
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
            this.label1 = new System.Windows.Forms.Label();
            this.DBGrid = new System.Windows.Forms.DataGridView();
            this.DBOpenBtn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.searchTxt = new System.Windows.Forms.TextBox();
            this.searchBtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.selectId = new System.Windows.Forms.TextBox();
            this.selectName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.setClientBtn = new System.Windows.Forms.Button();
            this.newClientBtn = new System.Windows.Forms.Button();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.DBGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 10F);
            this.label1.Location = new System.Drawing.Point(97, 231);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "전체 회원";
            // 
            // DBGrid
            // 
            this.DBGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DBGrid.Location = new System.Drawing.Point(72, 292);
            this.DBGrid.Name = "DBGrid";
            this.DBGrid.RowHeadersWidth = 82;
            this.DBGrid.RowTemplate.Height = 37;
            this.DBGrid.Size = new System.Drawing.Size(984, 381);
            this.DBGrid.TabIndex = 1;
            this.DBGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DBGrid_CellClick);
            // 
            // DBOpenBtn
            // 
            this.DBOpenBtn.Location = new System.Drawing.Point(280, 224);
            this.DBOpenBtn.Name = "DBOpenBtn";
            this.DBOpenBtn.Size = new System.Drawing.Size(158, 43);
            this.DBOpenBtn.TabIndex = 2;
            this.DBOpenBtn.Text = "조회";
            this.DBOpenBtn.UseVisualStyleBackColor = true;
            this.DBOpenBtn.Click += new System.EventHandler(this.DBOpenBtn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("굴림", 10F);
            this.label2.Location = new System.Drawing.Point(67, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 27);
            this.label2.TabIndex = 3;
            this.label2.Text = "회원 검색";
            // 
            // searchTxt
            // 
            this.searchTxt.Location = new System.Drawing.Point(83, 136);
            this.searchTxt.Name = "searchTxt";
            this.searchTxt.Size = new System.Drawing.Size(213, 35);
            this.searchTxt.TabIndex = 4;
            // 
            // searchBtn
            // 
            this.searchBtn.Location = new System.Drawing.Point(338, 131);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new System.Drawing.Size(100, 53);
            this.searchBtn.TabIndex = 5;
            this.searchBtn.Text = "검색";
            this.searchBtn.UseVisualStyleBackColor = true;
            this.searchBtn.Click += new System.EventHandler(this.searchBtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("굴림", 10F);
            this.label3.Location = new System.Drawing.Point(677, 90);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 27);
            this.label3.TabIndex = 6;
            this.label3.Text = "아이디";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("굴림", 10F);
            this.label4.Location = new System.Drawing.Point(677, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 27);
            this.label4.TabIndex = 7;
            this.label4.Text = "사용자명";
            // 
            // selectId
            // 
            this.selectId.Enabled = false;
            this.selectId.Location = new System.Drawing.Point(818, 82);
            this.selectId.Name = "selectId";
            this.selectId.ReadOnly = true;
            this.selectId.Size = new System.Drawing.Size(213, 35);
            this.selectId.TabIndex = 8;
            // 
            // selectName
            // 
            this.selectName.Enabled = false;
            this.selectName.Location = new System.Drawing.Point(818, 147);
            this.selectName.Name = "selectName";
            this.selectName.ReadOnly = true;
            this.selectName.Size = new System.Drawing.Size(213, 35);
            this.selectName.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("굴림", 10F);
            this.label5.Location = new System.Drawing.Point(677, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(156, 27);
            this.label5.TabIndex = 10;
            this.label5.Text = "선택된 회원";
            // 
            // setClientBtn
            // 
            this.setClientBtn.Location = new System.Drawing.Point(675, 224);
            this.setClientBtn.Name = "setClientBtn";
            this.setClientBtn.Size = new System.Drawing.Size(158, 43);
            this.setClientBtn.TabIndex = 11;
            this.setClientBtn.Text = "정보 수정";
            this.setClientBtn.UseVisualStyleBackColor = true;
            this.setClientBtn.Click += new System.EventHandler(this.setClientBtn_Click);
            // 
            // newClientBtn
            // 
            this.newClientBtn.Location = new System.Drawing.Point(862, 224);
            this.newClientBtn.Name = "newClientBtn";
            this.newClientBtn.Size = new System.Drawing.Size(158, 43);
            this.newClientBtn.TabIndex = 12;
            this.newClientBtn.Text = "신규 생성";
            this.newClientBtn.UseVisualStyleBackColor = true;
            this.newClientBtn.Click += new System.EventHandler(this.newClientBtn_Click);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(83, 84);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(113, 28);
            this.radioButton1.TabIndex = 13;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "아이디";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(221, 84);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(89, 28);
            this.radioButton2.TabIndex = 14;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "이름";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // Client
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1125, 716);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.newClientBtn);
            this.Controls.Add(this.setClientBtn);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.selectName);
            this.Controls.Add(this.selectId);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.searchBtn);
            this.Controls.Add(this.searchTxt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DBOpenBtn);
            this.Controls.Add(this.DBGrid);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Client";
            this.Text = "Client";
            ((System.ComponentModel.ISupportInitialize)(this.DBGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DBGrid;
        private System.Windows.Forms.Button DBOpenBtn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox searchTxt;
        private System.Windows.Forms.Button searchBtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox selectId;
        private System.Windows.Forms.TextBox selectName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button setClientBtn;
        private System.Windows.Forms.Button newClientBtn;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
    }
}