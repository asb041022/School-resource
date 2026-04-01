using System;
using System.Data;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace system
{
    public partial class Product : Form
    {
        private string SelectedRowIndex;

        public Product()
        {
            InitializeComponent();
        }

        //Function
        private void ClearTextBoxes()
        {
            selectName.Clear();
            searchTxt.Clear();
        }


        //Button Click Event
        private void newProductBtn_Click(object sender, EventArgs e)
        {
            NewProduct newProduct = new NewProduct();
            newProduct.ShowDialog();
        }

        private void searchBtn_Click_1(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

                // 검색어
                string searchValue = searchTxt.Text.Trim();
                if (string.IsNullOrWhiteSpace(searchValue))
                {
                    MessageBox.Show("검색어를 입력하세요.");
                    return;
                }

                // 상품명 검색만 수행
                string query = "SELECT * FROM Product WHERE product_name LIKE :searchValue";

                // DB 연결 + 데이터 검색
                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();
                    using (OracleCommand command = new OracleCommand(query, connection))
                    {
                        command.Parameters.Add(":searchValue", "%" + searchValue + "%");

                        using (OracleDataAdapter adapter = new OracleDataAdapter(command))
                        {
                            DataSet ds = new DataSet();
                            adapter.Fill(ds, "SearchResult");

                            // 검색 결과 처리
                            if (ds.Tables["SearchResult"].Rows.Count > 0)
                            {
                                DBGrid.DataSource = ds.Tables["SearchResult"].DefaultView;
                            }
                            else
                            {
                                MessageBox.Show("존재하지 않는 상품명입니다.");
                            }
                        }
                    }
                }
            }
            catch (DataException de)
            {
                MessageBox.Show($"데이터 오류: {de.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }

        private void setProductBtn_Click(object sender, EventArgs e)
        {
            // 선택된 상품의 상품 ID 가져오기
            string selectedProductId = SelectedRowIndex;

            // SetProduct 폼으로 상품 ID 전달
            SetProduct setProductForm = new SetProduct(selectedProductId);
            setProductForm.ShowDialog();
        }

        private void DBOpenBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                string commandString = "select * from Product";
                OracleDataAdapter DBAdapter = new OracleDataAdapter(commandString, connectionString);
                DataSet DS = new DataSet();
                DBAdapter.Fill(DS, "Product");
                DBGrid.DataSource = DS.Tables["Product"].DefaultView;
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


        //ComboBox
        private void searchCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                                          "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

                // 선택된 카테고리 값
                string selectedCategory = searchCategory.SelectedItem.ToString();

                // 카테고리에 맞는 상품만 조회
                string query = "SELECT * FROM Product WHERE product_category = :category";

                // DB 연결 + 데이터 검색
                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();
                    using (OracleCommand command = new OracleCommand(query, connection))
                    {
                        command.Parameters.Add(":category", selectedCategory);

                        using (OracleDataAdapter adapter = new OracleDataAdapter(command))
                        {
                            DataSet ds = new DataSet();
                            adapter.Fill(ds, "CategoryResult");

                            // 검색 결과 처리
                            if (ds.Tables["CategoryResult"].Rows.Count > 0)
                            {
                                DBGrid.DataSource = ds.Tables["CategoryResult"].DefaultView;
                            }
                            else
                            {
                                MessageBox.Show("해당 카테고리에 맞는 상품이 없습니다.");
                            }
                        }
                    }
                }
            }
            catch (DataException de)
            {
                MessageBox.Show($"데이터 오류: {de.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }


        //Grid
        private void DBGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // 현재 스크롤 위치를 기억
                int scrollIndex = DBGrid.FirstDisplayedScrollingRowIndex;

                // 데이터 갱신 작업
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                                          "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                string commandString = "select * from Product";
                OracleDataAdapter DBAdapter = new OracleDataAdapter(commandString, connectionString);
                DataSet DS = new DataSet();
                DBAdapter.Fill(DS, "Product");
                DBGrid.DataSource = DS.Tables["Product"].DefaultView;
                DataTable productTable = DS.Tables["Product"];

                // 선택된 행의 데이터
                if (e.RowIndex < 0 || e.RowIndex >= productTable.Rows.Count)
                {
                    return;
                }

                DataRow currRow = productTable.Rows[e.RowIndex];

                // selectName과 selectCategory에 값을 넣음
                selectName.Text = currRow["product_name"].ToString();
                selectCategory.Text = currRow["product_category"].ToString();

                SelectedRowIndex = currRow["product_id"].ToString();

                // 스크롤 위치를 다시 설정
                DBGrid.FirstDisplayedScrollingRowIndex = scrollIndex;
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
    }
}
