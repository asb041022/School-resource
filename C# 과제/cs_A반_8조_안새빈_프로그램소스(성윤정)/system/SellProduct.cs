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
using Oracle.DataAccess.Client;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace system
{
    public partial class SellProduct : Form
    {

        //DB OPEN
        private void productDB_Open()
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

                // 수정 > 판매중인 상품만 가져오기
                string productCommandString = "SELECT Product_name, product_price FROM Product WHERE product_selling = 'Y'";
                OracleDataAdapter productAdapter = new OracleDataAdapter(productCommandString, connectionString);
                DataSet productDS = new DataSet();
                productAdapter.Fill(productDS, "Product");
                productGrid.DataSource = productDS.Tables["Product"].DefaultView;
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


        //Function
        private void LoadAllProducts()
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

                // 상품명과 상품 가격만 조회하는 쿼리
                string query = "SELECT product_name, product_price FROM Product"; // 상품명과 가격만 조회

                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();
                    using (OracleCommand command = new OracleCommand(query, connection))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(command))
                        {
                            DataSet ds = new DataSet();
                            adapter.Fill(ds, "AllProducts");

                            if (ds.Tables["AllProducts"].Rows.Count > 0)
                            {
                                // 상품명과 가격만 표시되도록 DataGrid에 설정
                                productGrid.DataSource = ds.Tables["AllProducts"].DefaultView;
                            }
                            else
                            {
                                MessageBox.Show("상품이 없습니다.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }

        public SellProduct()
        {
            InitializeComponent();
            productDB_Open();
            clientDB_Open();

            // 콤보박스에 항목 추가
            sellProductCategory.Items.AddRange(new string[] { "전체", "식사", "라면", "분식", "음료", "과자", "기타" });

            // 기본 선택 항목 설정
            sellProductCategory.SelectedIndex = 0;

            this.Load += new EventHandler(SellProduct_Load);  // Form_Load 이벤트 연결

        }


        //DB 추가 > GET
        private string GetSellId(OracleConnection connection)
        {
            string query = "SELECT LPAD(seq_sell_id.NEXTVAL, 4, '0') AS sell_id FROM dual";
            using (OracleCommand command = new OracleCommand(query, connection))
            {
                return command.ExecuteScalar().ToString();
            }
        }

        private string GetDetailId(OracleConnection connection)
        {
            string currentDate = DateTime.Now.ToString("yyMMdd");
            string query = $"SELECT '{currentDate}' || LPAD(seq_detail_id.NEXTVAL, 3, '0') AS detail_id FROM dual";
            using (OracleCommand command = new OracleCommand(query, connection))
            {
                return command.ExecuteScalar().ToString();
            }
        }

        private int GetProductIdByName(OracleConnection connection, string productName)
        {
            string query = "SELECT product_id FROM Product WHERE product_name = :product_name";
            using (OracleCommand command = new OracleCommand(query, connection))
            {
                command.Parameters.Add(":product_name", productName);
                object result = command.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        private string GetClientIdByName(OracleConnection connection, string clientName)
        {
            string query = "SELECT client_id FROM Client WHERE client_name = :client_name";
            using (OracleCommand command = new OracleCommand(query, connection))
            {
                command.Parameters.Add(":client_name", clientName);
                object result = command.ExecuteScalar();
                return result != null ? result.ToString() : null;
            }
        }


        //Load
        private void SellProduct_Load(object sender, EventArgs e)
        {
            // DropDownStyle 설정 (필수는 아님, 입력 방지)
            sellProductCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            // 카테고리 목록에 대한 초기 설정 (예: 첫 번째 항목으로 설정)
            if (sellProductCategory.Items.Count > 0)
            {
                sellProductCategory.SelectedIndex = 0; // 첫 번째 항목을 "전체"로 설정
            }
            else
            {
            }
        }


        //Click Event
        private void delBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sellBtn_Click(object sender, EventArgs e)
        {
            if (shoppingGrid.Rows.Count == 0)
            {
                MessageBox.Show("판매할 상품이 없습니다.");
                return;
            }

            if (string.IsNullOrEmpty(clientName.Text))
            {
                MessageBox.Show("회원을 선택해주세요.");
                return;
            }

            string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

            using (OracleConnection connection = new OracleConnection(connectionString))
            {
                connection.Open();
                OracleTransaction transaction = connection.BeginTransaction();

                try
                {
                    // Sell에 추가
                    string sellInsertQuery = @"
                INSERT INTO Sell (sell_id, client_id, sell_date)
                VALUES (:sell_id, :client_id, :sell_date)";

                    string sellId = GetSellId(connection);
                    string clientId = GetClientIdByName(connection, clientName.Text);
                    DateTime sellDate = DateTime.Now;

                    using (OracleCommand sellCommand = new OracleCommand(sellInsertQuery, connection))
                    {
                        sellCommand.Transaction = transaction;
                        sellCommand.Parameters.Add(":sell_id", sellId);
                        sellCommand.Parameters.Add(":client_id", clientId);
                        sellCommand.Parameters.Add(":sell_date", sellDate);
                        sellCommand.ExecuteNonQuery();
                    }

                    // Sell_Detail에 추가
                    string detailInsertQuery = @"
                INSERT INTO Sell_Detail (sell_id, detail_id, client_id, product_id, sell_quantity, sell_amount)
                VALUES (:sell_id, :detail_id, :client_id, :product_id, :sell_quantity, :sell_amount)";

                    foreach (DataGridViewRow row in shoppingGrid.Rows)
                    {
                        if (row.Cells["ProductName"].Value == null || row.Cells["Count"].Value == null || row.Cells["TotalPrice"].Value == null)
                            continue;

                        string productName = row.Cells["ProductName"].Value.ToString();
                        int quantity = int.Parse(row.Cells["Count"].Value.ToString());
                        decimal totalPrice = decimal.Parse(row.Cells["TotalPrice"].Value.ToString());

                        int productId = GetProductIdByName(connection, productName);
                        string detailId = GetDetailId(connection);

                        using (OracleCommand detailCommand = new OracleCommand(detailInsertQuery, connection))
                        {
                            detailCommand.Transaction = transaction;
                            detailCommand.Parameters.Add(":sell_id", sellId);
                            detailCommand.Parameters.Add(":detail_id", detailId);
                            detailCommand.Parameters.Add(":client_id", clientId);
                            detailCommand.Parameters.Add(":product_id", productId);
                            detailCommand.Parameters.Add(":sell_quantity", quantity);
                            detailCommand.Parameters.Add(":sell_amount", totalPrice);
                            detailCommand.ExecuteNonQuery();
                        }
                    }

                    // 트랜잭션 커밋
                    transaction.Commit();

                    // MainInside 폼의 AddToSellLogBox 호출
                    Main_inside.instance?.AddToSellLogBox(sellDate, sellId, clientId); // static으로 접근

                    MessageBox.Show("판매 데이터가 저장되었습니다.");

                    // UI 초기화
                    shoppingGrid.Rows.Clear();
                    selectedPrice.Text = "총 합계: 0";
                    clientName.Clear();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"판매 처리 중 오류 발생: {ex.Message}");
                }
            }
        }

        private void selectBtn_Click(object sender, EventArgs e)
        {
            try
            {
                selectedClientName.Text = clientName.Text;
                if (string.IsNullOrEmpty(clientName.Text))
                {
                    MessageBox.Show("회원을 선택해주세요.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (shoppingGrid.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow row in shoppingGrid.SelectedRows)
                    {
                        if (!row.IsNewRow)
                        {
                            shoppingGrid.Rows.Remove(row);
                        }
                    }
                    RecalculateTotalPrice();
                }
                else
                {
                    MessageBox.Show("삭제할 항목을 선택해주세요.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"삭제 중 오류 발생: {ex.Message}");
            }
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // 선택된 상품명 가져오기
                string selectedProductName = productTxt.Text;
                if (string.IsNullOrEmpty(selectedProductName))
                {
                    MessageBox.Show("상품을 선택하세요.");
                    return;
                }

                // 입력된 개수 가져오기
                int productCountValue;
                if (!int.TryParse(productCount.Text, out productCountValue) || productCountValue <= 0)
                {
                    MessageBox.Show("올바른 개수를 입력하세요.");
                    return;
                }

                // 상품 가격 가져오기
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                string priceCommandString = "select product_price from Product where product_name = :productName";
                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();
                    using (OracleCommand command = new OracleCommand(priceCommandString, connection))
                    {
                        command.Parameters.Add(":productName", selectedProductName);
                        object result = command.ExecuteScalar();

                        if (result != null && decimal.TryParse(result.ToString(), out decimal productPrice))
                        {
                            //가격 계산
                            decimal totalPrice = productPrice * productCountValue;

                            AddToShoppingGrid(selectedProductName, productCountValue, totalPrice);

                            productTxt.Clear();
                            productCount.Clear();
                        }
                        else
                        {
                            MessageBox.Show("상품의 가격 정보를 가져올 수 없습니다.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }


        //Grid
        private void AddToShoppingGrid(string productName, int count, decimal totalPrice)
        {
            // DataGridView 초기화 / 추가 (처음 한 번만 실행)
            if (shoppingGrid.Columns.Count == 0)
            {
                shoppingGrid.Columns.Add("ProductName", "상품명");
                shoppingGrid.Columns.Add("Count", "개수");
                shoppingGrid.Columns.Add("TotalPrice", "총 가격");
            }
            shoppingGrid.Rows.Add(productName, count, totalPrice);

            // 가격 계산
            decimal totalAmount = 0;
            foreach (DataGridViewRow row in shoppingGrid.Rows)
            {
                if (row.Cells["TotalPrice"].Value != null)
                {
                    decimal rowTotalPrice;
                    if (decimal.TryParse(row.Cells["TotalPrice"].Value.ToString(), out rowTotalPrice))
                    {
                        totalAmount += rowTotalPrice;
                    }
                }
            }
            //label에 가격 업데이트
            selectedPrice.Text = $"{totalAmount:C}";
        }

        private void clientGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                string commandString = "select * from Client";
                OracleDataAdapter productAdapter = new OracleDataAdapter(commandString, connectionString);
                DataSet DS = new DataSet();
                productAdapter.Fill(DS, "Client");
                DataTable ClientTable = DS.Tables["Client"];
                if (e.RowIndex < 0)
                {
                    return;
                }
                else if (e.RowIndex > ClientTable.Rows.Count - 1)
                {
                    MessageBox.Show("데이터가 존재하지 않습니다.");
                    return;
                }
                DataRow currRow = ClientTable.Rows[e.RowIndex];
                clientName.Text = currRow["client_name"].ToString();
            }
            catch (DataException DE)
            { MessageBox.Show(DE.Message); }
            catch (Exception DE)
            { MessageBox.Show(DE.Message); }
        }

        private void productGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" + "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                string commandString = "select * from Product";
                OracleDataAdapter productAdapter = new OracleDataAdapter(commandString, connectionString);
                DataSet DS = new DataSet();
                productAdapter.Fill(DS, "Product");
                DataTable ProductTable = DS.Tables["Product"];
                if (e.RowIndex < 0)
                {
                    return;
                }
                else if (e.RowIndex > ProductTable.Rows.Count - 1)
                {
                    MessageBox.Show("데이터가 존재하지 않습니다.");
                    return;
                }
                DataRow currRow = ProductTable.Rows[e.RowIndex];
                productTxt.Text = currRow["product_name"].ToString();
                //productCount.Text = currRow[""].ToString();
            }
            catch (DataException DE)
            { MessageBox.Show(DE.Message); }
            catch (Exception DE)
            { MessageBox.Show(DE.Message); }
        }


        //Price Calculate
        private void RecalculateTotalPrice()
        {
            try
            {
                //가격 계산
                decimal totalAmount = 0;
                foreach (DataGridViewRow row in shoppingGrid.Rows)
                {
                    if (row.Cells["TotalPrice"].Value != null)
                    {
                        decimal rowTotalPrice;
                        if (decimal.TryParse(row.Cells["TotalPrice"].Value.ToString(), out rowTotalPrice))
                        {
                            totalAmount += rowTotalPrice;
                        }
                    }
                }
                //label에 가격 업데이트
                selectedPrice.Text = $"{totalAmount:C}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"합계 재계산 중 오류 발생: {ex.Message}");
            }
        }


        //Search Client & Product
        private void sellClientSearchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string searchValue = sellClientSearch.Text.Trim();
                bool found = false;

                // 사용자명 또는 사용자아이디로 검색
                foreach (DataGridViewRow row in clientGrid.Rows)
                {
                    if (row.Cells["Client_name"].Value != null && row.Cells["Client_name"].Value.ToString().Contains(searchValue))
                    {
                        clientGrid.ClearSelection();
                        row.Selected = true;
                        found = true;
                        break;
                    }
                    else if (row.Cells["Client_id"].Value != null && row.Cells["Client_id"].Value.ToString().Contains(searchValue))
                    {
                        clientGrid.ClearSelection();
                        row.Selected = true;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    MessageBox.Show("존재하지 않는 회원입니다.");
                    sellClientSearch.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }

        private void sellProductSearchBtn_Click(object sender, EventArgs e)
        {
            string searchValue = sellProductSearch.Text.Trim();

            if (string.IsNullOrEmpty(searchValue))
            {
                MessageBox.Show("상품명을 입력해주세요.");
                return;
            }

            bool found = false;
            foreach (DataGridViewRow row in productGrid.Rows)
            {
                if (row.Cells["Product_name"].Value != null && row.Cells["Product_name"].Value.ToString().Equals(searchValue, StringComparison.OrdinalIgnoreCase))
                {
                    productGrid.ClearSelection();
                    row.Selected = true;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                MessageBox.Show("존재하지 않는 상품입니다.");
                sellProductSearch.Clear();
            }
        }


        //ComboBox
        private void sellProductCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                                          "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";

                // 선택된 카테고리 값
                string selectedCategory = sellProductCategory.SelectedItem.ToString();

                if (selectedCategory == "전체")
                {
                    // "전체" 선택 시 모든 상품 조회
                    LoadAllProducts();
                }
                else
                {
                    // 카테고리에 맞는 상품명과 가격만 조회하는 쿼리
                    string query = "SELECT product_name, product_price FROM Product WHERE product_category = :category";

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
                                    // 상품명과 가격만 표시되도록 DataGrid에 설정
                                    productGrid.DataSource = ds.Tables["CategoryResult"].DefaultView;
                                }
                                else
                                {
                                    // 카테고리에 맞는 상품이 없으면 아무것도 표시하지 않음
                                    productGrid.DataSource = null; // 아무것도 띄우지 않음
                                }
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

    }
}