namespace system
{
    partial class PcControl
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
            this.label2 = new System.Windows.Forms.Label();
            this.clientGrid = new System.Windows.Forms.DataGridView();
            this.nameSetBtn = new System.Windows.Forms.Button();
            this.clientName = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.seatNum = new System.Windows.Forms.TextBox();
            this.seatSetBtn = new System.Windows.Forms.Button();
            this.startBtn = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.selectSeat = new System.Windows.Forms.Label();
            this.selectName = new System.Windows.Forms.Label();
            this.PCListView = new System.Windows.Forms.ListView();
            this.pcNum = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.playerName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.startTime = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.searchBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.clientGrid)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("굴림", 12F);
            this.label2.Location = new System.Drawing.Point(35, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(142, 32);
            this.label2.TabIndex = 9;
            this.label2.Text = "회원목록";
            // 
            // clientGrid
            // 
            this.clientGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.clientGrid.Location = new System.Drawing.Point(41, 87);
            this.clientGrid.Name = "clientGrid";
            this.clientGrid.RowHeadersWidth = 82;
            this.clientGrid.RowTemplate.Height = 37;
            this.clientGrid.Size = new System.Drawing.Size(371, 512);
            this.clientGrid.TabIndex = 10;
            this.clientGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.clientGrid_CellClick);
            // 
            // nameSetBtn
            // 
            this.nameSetBtn.Location = new System.Drawing.Point(258, 31);
            this.nameSetBtn.Name = "nameSetBtn";
            this.nameSetBtn.Size = new System.Drawing.Size(88, 55);
            this.nameSetBtn.TabIndex = 6;
            this.nameSetBtn.Text = "검색";
            this.nameSetBtn.UseVisualStyleBackColor = true;
            this.nameSetBtn.Click += new System.EventHandler(this.nameSetBtn_Click);
            // 
            // clientName
            // 
            this.clientName.Location = new System.Drawing.Point(21, 43);
            this.clientName.Name = "clientName";
            this.clientName.Size = new System.Drawing.Size(219, 35);
            this.clientName.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.clientName);
            this.groupBox1.Controls.Add(this.nameSetBtn);
            this.groupBox1.Location = new System.Drawing.Point(444, 87);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(371, 100);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "이름으로 검색";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.seatNum);
            this.groupBox3.Controls.Add(this.seatSetBtn);
            this.groupBox3.Location = new System.Drawing.Point(444, 206);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(371, 100);
            this.groupBox3.TabIndex = 17;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "좌석 지정";
            // 
            // seatNum
            // 
            this.seatNum.Location = new System.Drawing.Point(21, 43);
            this.seatNum.Name = "seatNum";
            this.seatNum.Size = new System.Drawing.Size(219, 35);
            this.seatNum.TabIndex = 5;
            // 
            // seatSetBtn
            // 
            this.seatSetBtn.Location = new System.Drawing.Point(258, 31);
            this.seatSetBtn.Name = "seatSetBtn";
            this.seatSetBtn.Size = new System.Drawing.Size(88, 55);
            this.seatSetBtn.TabIndex = 6;
            this.seatSetBtn.Text = "지정";
            this.seatSetBtn.UseVisualStyleBackColor = true;
            this.seatSetBtn.Click += new System.EventHandler(this.seatSetBtn_Click);
            // 
            // startBtn
            // 
            this.startBtn.Location = new System.Drawing.Point(633, 533);
            this.startBtn.Name = "startBtn";
            this.startBtn.Size = new System.Drawing.Size(178, 66);
            this.startBtn.TabIndex = 18;
            this.startBtn.Text = "PC 시작";
            this.startBtn.UseVisualStyleBackColor = true;
            this.startBtn.Click += new System.EventHandler(this.startBtn_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.selectSeat);
            this.groupBox4.Controls.Add(this.selectName);
            this.groupBox4.Location = new System.Drawing.Point(444, 330);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(367, 171);
            this.groupBox4.TabIndex = 19;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "PC 시작 정보 확인";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("굴림", 12F);
            this.label7.Location = new System.Drawing.Point(21, 52);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(110, 32);
            this.label7.TabIndex = 17;
            this.label7.Text = "회원명";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("굴림", 12F);
            this.label8.Location = new System.Drawing.Point(21, 113);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(142, 32);
            this.label8.TabIndex = 11;
            this.label8.Text = "좌석번호";
            // 
            // selectSeat
            // 
            this.selectSeat.AutoSize = true;
            this.selectSeat.Location = new System.Drawing.Point(223, 119);
            this.selectSeat.Name = "selectSeat";
            this.selectSeat.Size = new System.Drawing.Size(47, 24);
            this.selectSeat.TabIndex = 18;
            this.selectSeat.Text = "0번";
            // 
            // selectName
            // 
            this.selectName.AutoSize = true;
            this.selectName.Location = new System.Drawing.Point(223, 58);
            this.selectName.Name = "selectName";
            this.selectName.Size = new System.Drawing.Size(82, 24);
            this.selectName.TabIndex = 15;
            this.selectName.Text = "미선택";
            // 
            // PCListView
            // 
            this.PCListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.pcNum,
            this.playerName,
            this.startTime});
            this.PCListView.HideSelection = false;
            this.PCListView.Location = new System.Drawing.Point(24, 57);
            this.PCListView.Name = "PCListView";
            this.PCListView.Size = new System.Drawing.Size(708, 257);
            this.PCListView.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.PCListView.TabIndex = 20;
            this.PCListView.UseCompatibleStateImageBehavior = false;
            this.PCListView.View = System.Windows.Forms.View.Details;
            // 
            // pcNum
            // 
            this.pcNum.Text = "좌석 번호";
            this.pcNum.Width = 100;
            // 
            // playerName
            // 
            this.playerName.Text = "사용자 ID";
            this.playerName.Width = 110;
            // 
            // startTime
            // 
            this.startTime.Text = "시작 시간";
            this.startTime.Width = 160;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.searchBtn);
            this.groupBox2.Controls.Add(this.PCListView);
            this.groupBox2.Location = new System.Drawing.Point(41, 636);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(770, 417);
            this.groupBox2.TabIndex = 21;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "현재 로그인 중인 회원";
            // 
            // searchBtn
            // 
            this.searchBtn.Location = new System.Drawing.Point(601, 334);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new System.Drawing.Size(131, 66);
            this.searchBtn.TabIndex = 22;
            this.searchBtn.Text = "조회";
            this.searchBtn.UseVisualStyleBackColor = true;
            this.searchBtn.Click += new System.EventHandler(this.searchBtn_Click);
            // 
            // PcControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 1097);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.startBtn);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.clientGrid);
            this.Controls.Add(this.label2);
            this.Name = "PcControl";
            this.Text = "pcControl";
            ((System.ComponentModel.ISupportInitialize)(this.clientGrid)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView clientGrid;
        private System.Windows.Forms.Button nameSetBtn;
        private System.Windows.Forms.TextBox clientName;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox seatNum;
        private System.Windows.Forms.Button seatSetBtn;
        private System.Windows.Forms.Button startBtn;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label selectSeat;
        private System.Windows.Forms.Label selectName;
        private System.Windows.Forms.ListView PCListView;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button searchBtn;
        private System.Windows.Forms.ColumnHeader pcNum;
        private System.Windows.Forms.ColumnHeader playerName;
        private System.Windows.Forms.ColumnHeader startTime;
    }
}