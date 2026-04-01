using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace system
{
    public partial class PcControl : Form
    {
        private Main_inside main;

        //db 오픈
        private void clientDB_Open()
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                string clientCommandString = "select Client_id, Client_name from Client";
                OracleDataAdapter clientAdapter = new OracleDataAdapter(clientCommandString, connectionString);
                DataSet clientDS = new DataSet();
                clientAdapter.Fill(clientDS, "Client");
                clientGrid.DataSource = clientDS.Tables["Client"].DefaultView;
            }
            catch (DataException DE)
            {
                MessageBox.Show(DE.Message);
            }
            catch (Exception DE)
            {
                MessageBox.Show(DE.Message);
            }

        }
        
        public PcControl(Main_inside mainInstance)
        {
            InitializeComponent();
            clientDB_Open();
            main = mainInstance;
        }

        // 클릭 시 포커싱+라벨 업뎃
        private void clientGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                string clientCommandString = "select Client_id, Client_name from Client";
                OracleDataAdapter clientAdapter = new OracleDataAdapter(clientCommandString, connectionString);
                DataSet clientDS = new DataSet();
                clientAdapter.Fill(clientDS, "Client");
                DataTable ClientTable = clientDS.Tables["Client"];

                if (e.RowIndex < 0)
                {
                    return;
                }
                else if (e.RowIndex > ClientTable.Rows.Count - 1)
                {
                    MessageBox.Show("해당하는 데이터가 존재하지 않습니다.");
                    return;
                }
                DataRow currRow = ClientTable.Rows[e.RowIndex];
                clientName.Text = currRow["Client_name"].ToString();
                selectName.Text = currRow["Client_name"].ToString();
            }
            catch (DataException DE)
            {
                MessageBox.Show(DE.Message);
            }
            catch (Exception DE)
            {
                MessageBox.Show(DE.Message);
            }
        }

        // 이름 검색
        private void nameSetBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                string clientCommandString = "select Client_id, Client_name from Client";

                OracleDataAdapter clientAdapter = new OracleDataAdapter(clientCommandString, connectionString);
                DataSet clientDS = new DataSet();
                clientAdapter.Fill(clientDS, "Client");
                DataTable ClientTable = clientDS.Tables["Client"];

                string searchName = clientName.Text.Trim(); // 검색할 이름
                if (string.IsNullOrEmpty(searchName))
                {
                    MessageBox.Show("이름을 입력해주세요.");
                    return;
                }

                //테이블에서 이름 검색
                DataRow foundRow = ClientTable.AsEnumerable()
                    .FirstOrDefault(row => row.Field<string>("Client_name").Equals(searchName, StringComparison.OrdinalIgnoreCase));

                if (foundRow != null)
                {
                    int rowIndex = ClientTable.Rows.IndexOf(foundRow);
                    clientGrid.CurrentCell = clientGrid.Rows[rowIndex].Cells[0]; //포커싱
                    clientGrid.Rows[rowIndex].Selected = true; // 행 선택
                }
                else
                { MessageBox.Show("사용자가 존재하지 않습니다.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
            catch (DataException DE)
            {MessageBox.Show(DE.Message);}
            catch (Exception ex)
            {MessageBox.Show(ex.Message);}
        }

        //좌석 번호 지정
        private void seatSetBtn_Click(object sender, EventArgs e)
        {
            string selectNum = seatNum.Text.Trim();
            int seatNumber;

            if (int.TryParse(selectNum, out seatNumber))
            {
                if (seatNumber >= 1 && seatNumber <= 15)
                {
                    selectSeat.Text = seatNumber.ToString() + "번";
                }
                else { MessageBox.Show("1번부터 15번 사이의 번호를 넣어주세요. ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else
            {
                MessageBox.Show("올바른 입력이 아닙니다.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //pc 실행 시키기
        private void startBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();

                    //값 불러오기
                    string clientName = selectName.Text.Trim();
                    int seatNumber = Convert.ToInt32(selectSeat.Text.Replace("번", "").Trim());

                    //이름을 기반으로 사용자 id 불러오기
                    string clientIdQuery = "SELECT client_id FROM Client WHERE client_name = :clientName";
                    string clientId = null;
                    using (OracleCommand cmd = new OracleCommand(clientIdQuery, connection))
                    {
                        cmd.Parameters.Add("clientName", clientName);
                        clientId = cmd.ExecuteScalar()?.ToString();
                    }

                    //pc가 이미 사용 중인지 확인
                    string checkStateQuery = "SELECT COUNT(*) FROM PC_State WHERE client_id = :clientId OR pc_number = :pcNumber";
                    using (OracleCommand cmd = new OracleCommand(checkStateQuery, connection))
                    {
                        cmd.Parameters.Add("clientId", clientId);
                        cmd.Parameters.Add("pcNumber", seatNumber);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("이미 사용 중인 회원이거나 좌석입니다.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    //문제가 없다면 pc_State에 저장
                    string insertStateQuery = "INSERT INTO PC_State (pc_number, client_id, start_time, end_time) VALUES (:pcNumber, :clientId, SYSTIMESTAMP, NULL)";
                    using (OracleCommand cmd = new OracleCommand(insertStateQuery, connection))
                    {
                        cmd.Parameters.Add("pcNumber", seatNumber);
                        cmd.Parameters.Add("clientId", clientId);
                        cmd.ExecuteNonQuery();
                    }

                    //메인화면에 표시
                    if (this.Owner is Main_inside mainForm)
                    {
                        string groupBoxName = $"seat{seatNumber}";
                        string labelName = $"name{seatNumber}";
                        string btnName = $"offBtn{seatNumber}";

                        GroupBox targetGroupBox = this.Controls.Find(groupBoxName, true).FirstOrDefault() as GroupBox;

                        Label targetLabel = this.Controls.Find(labelName, true).FirstOrDefault() as Label;

                        if (targetGroupBox != null) //그룹 박스가 존재하면
                        {
                            targetLabel.Visible = true; //보이도록 설정
                        }

                        main.RefreshForm();
                    };
                    this.Close();
                }
            }
            catch (DataException DE)
            { MessageBox.Show(DE.Message); }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
        }

        //로그인 중인 회원 조회
        private void searchBtn_Click(object sender, EventArgs e)
        {
            string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
            OracleConnection myConnection = new OracleConnection(connectionString);

            string commandString = "select pc_number, client_id, start_time from PC_State";

            OracleCommand myCommand = new OracleCommand();
            myCommand.Connection = myConnection;
            myCommand.CommandText = commandString;
            myConnection.Open();

            OracleDataReader MR;
            MR = myCommand.ExecuteReader();
            PCListView.Items.Clear();

            while (MR.Read())
            {
                ListViewItem item = new ListViewItem(MR[0].ToString());
                item.SubItems.Add(MR[1].ToString());
                item.SubItems.Add(MR[2].ToString());
                PCListView.Items.Add(item);
            }
            MR.Close();
            myConnection.Close();
        }
    }
}
