using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace system
{
    public partial class Main_inside : Form
    {
        private Timer timer;
        public static Main_inside instance;  //Product: static으로 인스턴스 변수 추가

        public Main_inside()
        {
            InitializeComponent();
            UpdateUsedPCText();
            UpdatePcState();

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();

            instance = this;  //Product: 폼 생성 시 static 변수에 저장
        }

        //사용자 수 재조회
        public void RefreshForm()
        {
            UpdateUsedPCText();
            UpdatePcState();
        }

        //사용자 수 계산
        public void UpdateUsedPCText()
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                OracleConnection myConnection = new OracleConnection(connectionString);
                string commandString = "select count(*) from PC_State";

                OracleCommand myCommand = new OracleCommand(commandString, myConnection);
                myConnection.Open();
                int usedPCCount = Convert.ToInt32(myCommand.ExecuteScalar());

                if (usedPCCount < 10)
                {
                    usedPC.Text = "0" + usedPCCount + " / 15";
                }
                else { usedPC.Text = usedPCCount + " / 15"; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
        }

        //pc 로그인 정보
        public void UpdatePcState()
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();

                    // PC_State 조회
                    string queryPCState = "SELECT pc_number, client_id FROM PC_State";
                    OracleCommand commandPCState = new OracleCommand(queryPCState, connection);
                    OracleDataReader readerPCState = commandPCState.ExecuteReader();
                    
                    while (readerPCState.Read())
                    {
                        int pcNumber = Convert.ToInt32(readerPCState[0]); // pc_number 가져오기
                        string clientId = Convert.ToString(readerPCState[1]); // client_id 가져오기

                        // seat 그룹박스 및 name 텍스트박스 이름 생성
                        string groupBoxName = $"seat{pcNumber}";
                        string textBoxName = $"name{pcNumber}";

                        // 그룹박스 찾기
                        GroupBox targetGroupBox = this.Controls.Find(groupBoxName, true).FirstOrDefault() as GroupBox;

                        if (targetGroupBox != null)
                        {
                            // name 텍스트박스 찾기
                            TextBox targetTextBox = targetGroupBox.Controls.Find(textBoxName, true).FirstOrDefault() as TextBox;

                            if (targetTextBox != null)
                            {
                                // Client 테이블에서 client_name 조회
                                string queryClientName = "SELECT client_name FROM Client WHERE client_id = :clientId";
                                OracleCommand commandClientName = new OracleCommand(queryClientName, connection);
                                commandClientName.Parameters.Add(":clientId", clientId);

                                object result = commandClientName.ExecuteScalar();

                                if (result != null)
                                {
                                    string clientName = result.ToString();
                                    targetTextBox.Text = clientName; // 텍스트박스에 사용자 이름 설정
                                    targetTextBox.Visible = true;   // 텍스트박스 표시
                                }
                            }
                        }
                    }
                    readerPCState.Close();
                }

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
        }

        //현재 시간 표시
        private void Timer_Tick(object sender, EventArgs e)
        {
            todayLabel.Text = DateTime.Now.ToString("yyyy년 MM월 dd일");
            timeLabel.Text = DateTime.Now.ToString("tt hh:mm:ss");
        }

        //상품 판매 버튼 클릭 이벤트
        private void sellBtn_Click(object sender, EventArgs e)
        {
            SellProduct sellClient = new SellProduct();
            sellClient.Show();
        }

        //pc제어 버튼 클릭 이벤트
        private void pcControlBtn_Click(object sender, EventArgs e)
        {
            PcControl pcControl = new PcControl(this);
            pcControl.Owner = this;
            pcControl.Show();
        }
        
        //컨텐츠메뉴스트립: 사용자 정보
        private void 사용자정보확인ToolStripMenuItem_Click(object sender, EventArgs e)
            {
                try
                {
                if (contextMenuStrip1.SourceControl is TextBox clickedTextBox)
                {
                        int seatNumber = Convert.ToInt32(clickedTextBox.Tag);

                        string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                            "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                        OracleConnection myConnection = new OracleConnection(connectionString);
                        string commandString = "SELECT client_id, client_pw, client_birth, client_name FROM Client WHERE client_id = (SELECT client_id FROM PC_State WHERE pc_number = :pcNumber)";

                        OracleCommand myCommand = new OracleCommand(commandString, myConnection);
                        myConnection.Open();

                        //일치하는 PC 번호
                        myCommand.Parameters.Add(":pcNumber", seatNumber);

                        OracleDataReader reader = myCommand.ExecuteReader();

                        if (reader.Read())
                        {
                            string clientId = reader["client_id"].ToString();
                            string clientName = reader["client_name"].ToString();
                            string clientBirth = reader["client_birth"].ToString();

                            string timeQuery = "SELECT start_time FROM PC_State WHERE pc_number = :pcNumber";
                            OracleCommand timeCommand = new OracleCommand(timeQuery, myConnection);
                            timeCommand.Parameters.Add(":pcNumber", seatNumber);
                            object startTimeObj = timeCommand.ExecuteScalar();

                            if (startTimeObj != null && DateTime.TryParse(startTimeObj.ToString(), out DateTime startTime))
                            {
                                TimeSpan usageDuration = DateTime.Now - startTime;
                                string formattedTime = usageDuration.ToString(@"hh\:mm\:ss");

                                // 라벨 업데이트
                                cliPc.Text = seatNumber + "번";
                                cliId.Text = clientId;
                                cliName.Text = clientName;
                                cliBirth.Text = clientBirth;
                                cliTime.Text = formattedTime;
                            }
                        }
                        reader.Close();
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        //컨텐츠메뉴스트립: 로그아웃
        private void 로그아웃ToolStripMenuItem_Click(object sender, EventArgs e)
        { 
            try
            {
                if (contextMenuStrip1.SourceControl is TextBox clickedTextBox)
                {
                    int seatNumber = Convert.ToInt32(clickedTextBox.Tag);

                    string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                        "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

                    using (OracleConnection connection = new OracleConnection(connectionString))
                    {
                        connection.Open();

                        // PC_State에서 정보 조회
                        string selectQuery = "SELECT pc_number, client_id, start_time FROM PC_State WHERE pc_number = :pcNumber";
                        OracleCommand selectCommand = new OracleCommand(selectQuery, connection);
                        selectCommand.Parameters.Add(":pcNumber", seatNumber);

                        OracleDataReader reader = selectCommand.ExecuteReader();

                        if (reader.Read())
                        {
                            int pcNumber = Convert.ToInt32(reader[0]);
                            string clientId = Convert.ToString(reader[1]);
                            DateTime startTime = Convert.ToDateTime(reader[2]);

                            // 종료 시간 업데이트
                            DateTime endTime = DateTime.Now;

                            //pc_log_id 생성 (종료 시간 + 3)
                            long pcLogStamp = DateTimeOffset.Now.ToUnixTimeMilliseconds() + 3;

                            // PC_Log에 기록
                            string insertLogQuery = "INSERT INTO PC_Log (pc_log_id, client_id, pc_number, start_time, end_time) VALUES (:pcLogId, :clientId, :pcNumber, :startTime, :endTime)";
                            OracleCommand insertCommand = new OracleCommand(insertLogQuery, connection);
                            insertCommand.Parameters.Add(":pcLogId", pcLogStamp);
                            insertCommand.Parameters.Add(":clientId", clientId);
                            insertCommand.Parameters.Add(":pcNumber", pcNumber);
                            insertCommand.Parameters.Add(":startTime", startTime);
                            insertCommand.Parameters.Add(":endTime", endTime);
                            insertCommand.ExecuteNonQuery();

                            // PC_State에서 삭제
                            string deleteStateQuery = "DELETE FROM PC_State WHERE pc_number = :pcNumber";
                            OracleCommand deleteCommand = new OracleCommand(deleteStateQuery, connection);
                            deleteCommand.Parameters.Add(":pcNumber", pcNumber);
                            deleteCommand.ExecuteNonQuery();

                            // 텍스트박스 및 UI 업데이트
                            string textBoxName = $"name{pcNumber}";
                            TextBox targetTextBox = this.Controls.Find(textBoxName, true).FirstOrDefault() as TextBox;

                            if (targetTextBox != null)
                            {
                                targetTextBox.Visible = false;
                                targetTextBox.Text = string.Empty;
                            }
                        }
                        reader.Close();
                    }
                }
                RefreshForm();
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
        }

        //판매 로그 갱신
        public void AddToSellLogBox(DateTime sellDate, string sellId, string clientId)
        {//판매 btn 클릭시 추가를 위해 public으로
            // sellLogBox에 항목 추가
            ListViewItem item = new ListViewItem(sellDate.ToString("yyyy-MM-dd HH:mm:ss")); // Sell Date
            item.SubItems.Add(sellId);                                                     // Sell ID
            item.SubItems.Add(clientId);                                                   // Client ID

            // 최상단에 추가
            sellLogBox.Items.Insert(0, item);
        }
    }
}