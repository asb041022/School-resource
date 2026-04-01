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

namespace system
{
    public partial class Client : Form
    {
        ClientDBClass dbc = new ClientDBClass();

        public Client()
        {
            InitializeComponent();
            dbc.Client_DB_ObjCreate(); //*****
            dbc.Client_DB_Open();//*****
        }

        private void ClearTextBoxes()
        {
            selectId.Clear();
            selectName.Clear();
            searchTxt.Clear();
        }

        private void setClientBtn_Click(object sender, EventArgs e)
        {
            string selectedId = selectId.Text;
            string selectedName = selectName.Text;

            SetClient setClient = new SetClient
            {
                ClientId = selectedId,
                ClientName = selectedName
            };
            setClient.Owner = this;
            setClient.ShowDialog();
        }

        private void newClientBtn_Click(object sender, EventArgs e)
        {
            NewClient newClient = new NewClient();
            newClient.ShowDialog();
        }

        private void DBOpenBtn_Click(object sender, EventArgs e)
        {
            try
            {
                dbc.DS.Clear();
                dbc.DBAdapter.Fill(dbc.DS, "Client");
                DBGrid.DataSource = dbc.DS.Tables["Client"].DefaultView;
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

        private void DBGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataTable clientTable = dbc.DS.Tables["Client"];

                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    DBGrid.CurrentCell = DBGrid.Rows[e.RowIndex].Cells[e.ColumnIndex];
                }

                if (e.RowIndex < 0)
                {
                    return;
                }
                else if (e.RowIndex > clientTable.Rows.Count - 1)
                {
                    MessageBox.Show("해당하는 데이터가 존재하지 않습니다.");
                    return;
                }

                DataRow currRow = clientTable.Rows[e.RowIndex];
                selectId.Text = currRow["client_id"].ToString();
                selectName.Text = currRow["client_name"].ToString();
            }
            catch (DataException DE)
            {MessageBox.Show(DE.Message);}
            catch (Exception DE)
            {MessageBox.Show(DE.Message);}
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable clientTable = dbc.DS.Tables["Client"];
                string searchText = searchTxt.Text.Trim();

                if (string.IsNullOrWhiteSpace(searchText))
                {
                    MessageBox.Show("검색어를 입력하세요.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRow[] foundRows;

                if (radioButton1.Checked) //아이디 검색
                {
                    foundRows = clientTable.Select($"client_id = '{searchText}'");

                    if (foundRows.Length > 0) //포커싱
                    {
                        DataRow foundRow = foundRows[0];
                        int rowIndex = clientTable.Rows.IndexOf(foundRow);

                        DBGrid.CurrentCell = DBGrid.Rows[rowIndex].Cells[0]; // 첫 번째 열 기준으로 포커스 설정
                        DBGrid.Rows[rowIndex].Selected = true;

                        selectId.Text = foundRow["client_id"].ToString();
                        selectName.Text = foundRow["client_name"].ToString();
                    }
                }
                else if (radioButton2.Checked) //이름 검색
                {
                    foundRows = clientTable.Select($"client_name = '{searchText}'");

                    if (foundRows.Length > 0) //포커싱
                    {
                        DataRow foundRow = foundRows[0];
                        int rowIndex = clientTable.Rows.IndexOf(foundRow);

                        DBGrid.CurrentCell = DBGrid.Rows[rowIndex].Cells[0]; // 첫 번째 열 기준으로 포커스 설정
                        DBGrid.Rows[rowIndex].Selected = true;

                        selectId.Text = foundRow["client_id"].ToString();
                        selectName.Text = foundRow["client_name"].ToString();
                    }
                }
                else
                { MessageBox.Show("검색 조건을 선택하지 않았습니다.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
            catch (DataException DE)
            { MessageBox.Show(DE.Message); }
            catch (Exception ex)
            { MessageBox.Show(ex.Message); }
        }
    }
}
