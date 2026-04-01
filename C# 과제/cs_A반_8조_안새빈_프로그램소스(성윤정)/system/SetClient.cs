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

namespace system
{
    public partial class SetClient : Form
    {
        //client.cs에서 전달받기
        public string ClientId { get; set; } 
        public string ClientName { get; set; }

        public SetClient()
        {
            InitializeComponent();
        }
        private void SetClient_Load(object sender, EventArgs e)
        {
            string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

            using (OracleConnection connection = new OracleConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT client_id, client_name, client_pw, client_birth, client_phone_num, client_email, client_age_verification, client_note " +
                               "FROM Client WHERE client_id = :clientId";

                OracleCommand command = new OracleCommand(query, connection);
                command.Parameters.Add(":clientId", ClientId);

                OracleDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // 데이터 읽어서 텍스트박스에 표시
                    idTxt.Text = reader["client_id"].ToString();
                    nameTxt.Text = reader["client_name"].ToString();
                    passTxt.Text = reader["client_pw"].ToString();
                    birthTxt.Text = reader["client_birth"].ToString();
                    numTxt.Text = reader["client_phone_num"].ToString();
                    mailTxt.Text = reader["client_email"].ToString();
                    adultCheck.Checked = reader["client_age_verification"].ToString() == "1";
                    memoTxt.Text = reader["client_note"].ToString();
                }

                reader.Close();
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            string clientId = idTxt.Text;  // idTxt는 수정 불가
            string clientName = nameTxt.Text;  // nameTxt도 수정 불가
            string clientPw = passTxt.Text;
            string clientBirth = birthTxt.Text;
            string clientPhone = numTxt.Text;
            string clientEmail = mailTxt.Text;
            string ageVerification = adultCheck.Checked ? "Y" : "N";  // 체크박스 값에 따른 처리
            string clientNote = memoTxt.Text;

            string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

            using (OracleConnection connection = new OracleConnection(connectionString))
            {
                connection.Open();

                // UPDATE 쿼리 작성
                string query = "UPDATE Client SET " +
                               "client_pw = :clientPw, " +
                               "client_birth = :clientBirth, " +
                               "client_phone_num = :clientPhone, " +
                               "client_email = :clientEmail, " +
                               "client_age_verification = :ageVerification, " +
                               "client_note = :clientNote " +
                               "WHERE client_id = :clientId";

                OracleCommand command = new OracleCommand(query, connection);

                // 파라미터 추가
                command.Parameters.Add(":clientPw", clientPw);
                command.Parameters.Add(":clientBirth", clientBirth);
                command.Parameters.Add(":clientPhone", clientPhone);
                command.Parameters.Add(":clientEmail", clientEmail);
                command.Parameters.Add(":ageVerification", ageVerification);
                command.Parameters.Add(":clientNote", clientNote);
                command.Parameters.Add(":clientId", clientId);  // client_id는 수정할 수 없으므로 WHERE 조건에 사용

                // 쿼리 실행
                int rowsAffected = command.ExecuteNonQuery();
                this.Close();
            }
        }
    }
}
