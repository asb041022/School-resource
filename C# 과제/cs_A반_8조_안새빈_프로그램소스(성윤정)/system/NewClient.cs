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
    public partial class NewClient : Form
    {
        public NewClient()
        {
            InitializeComponent();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            string clientId = idTxt.Text.Trim();
            string clientName = nameTxt.Text.Trim();
            string clientPassword = passTxt.Text.Trim();
            string clientBirth = birthTxt.Text.Trim();
            string clientPhoneNum = numTxt.Text.Trim();
            string clientEmail = mailTxt.Text.Trim();
            string clientNote = memoTxt.Text.Trim();
            string clientAgeVerification = adultCheck.Checked ? "Y" : "N";

            //not null 확인
            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientName) || string.IsNullOrEmpty(clientPassword) || string.IsNullOrEmpty(clientBirth))
            {
                MessageBox.Show("아이디, 이름, 비밀번호, 생일은 필수로 채워주세요.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

            try
            {
                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();

                    // SQL INSERT 명령
                    string query = @"INSERT INTO Client (client_id, client_name, client_pw, client_birth, client_phone_num, client_email, client_age_verification, client_note) 
                             VALUES (:clientId, :clientName, :clientPassword, :clientBirth, :clientPhoneNum, :clientEmail, :clientAgeVerification, :clientNote)";

                    using (OracleCommand command = new OracleCommand(query, connection))
                    {
                        // 파라미터 바인딩
                        command.Parameters.Add(":clientId", clientId);
                        command.Parameters.Add(":clientName", clientName);
                        command.Parameters.Add(":clientPassword", clientPassword);
                        command.Parameters.Add(":clientBirth", int.Parse(clientBirth)); // 생년월일 숫자 변환
                        command.Parameters.Add(":clientPhoneNum", string.IsNullOrEmpty(clientPhoneNum) ? DBNull.Value : (object)clientPhoneNum);
                        command.Parameters.Add(":clientEmail", string.IsNullOrEmpty(clientEmail) ? DBNull.Value : (object)clientEmail);
                        command.Parameters.Add(":clientAgeVerification", clientAgeVerification);
                        command.Parameters.Add(":clientNote", string.IsNullOrEmpty(clientNote) ? DBNull.Value : (object)clientNote);

                        // 실행
                        int rowsAffected = command.ExecuteNonQuery();
                        this.Close();
                    }
                }
            }
            catch (DataException DE)
            { MessageBox.Show(DE.Message); }
            catch (Exception DE)
            { MessageBox.Show(DE.Message); }
        }
    }
}
