using Oracle.DataAccess.Client;
using System;
using System.Windows.Forms;

namespace system
{
    public partial class SetProduct : Form
    {
        //DB
        private string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
            "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
        private string productId;


        //생성자
        public SetProduct(string productId)
        {
            InitializeComponent();
            this.productId = productId;  // 상품 ID 저장
            LoadProductData();           // 상품 데이터 로드 메소드 호출
            LoadCategories();            // 상품분류를 콤보박스에 추가하는 메소드 호출
        }


        //Function
        private void LoadProductData()
        {
            try
            {
                // OracleConnection 객체 생성
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // 상품 ID로 조회하는 쿼리
                    string query = "SELECT product_name, product_price, product_description, product_selling, product_category " +
                                   "FROM Product WHERE product_id = :productId";

                    // 객체 생성
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        // 파라미터 설정
                        cmd.Parameters.Add(new OracleParameter(":productId", OracleDbType.Varchar2)).Value = productId;

                        // 조회
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // 조회된 데이터를 폼에 표시
                                setProductName.Text = reader["product_name"].ToString();
                                setProductPrice.Text = reader["product_price"].ToString();
                                setProductDescription.Text = reader["product_description"].ToString();

                                // 상품분류 콤보박스에 설정
                                string category = reader["product_category"].ToString();

                                // 카테고리가 콤보박스의 항목에 없는 경우, 항목에 추가
                                if (!setProductCategory.Items.Contains(category))
                                {
                                    setProductCategory.Items.Add(category);
                                }

                                // 카테고리를 콤보박스에서 선택
                                setProductCategory.SelectedItem = category;

                                // 판매 상태 체크
                                if (reader["product_selling"].ToString() == "Y")
                                {
                                    setProductSell.Checked = true;  // 판매중
                                    setProductNotSell.Checked = false;  // 판매중지
                                }
                                else
                                {
                                    setProductSell.Checked = false;  // 판매중
                                    setProductNotSell.Checked = true;  // 판매중지
                                }
                            }
                            else
                            {
                                MessageBox.Show("제품을 찾을 수 없습니다.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB 조회 중 오류가 발생했습니다: " + ex.Message);
            }
        }

        private void LoadCategories()
        {
            // 상품분류 항목을 콤보박스에 추가
            setProductCategory.Items.Add("식사");
            setProductCategory.Items.Add("라면");
            setProductCategory.Items.Add("분식");
            setProductCategory.Items.Add("음료");
            setProductCategory.Items.Add("과자");
            setProductCategory.Items.Add("기타");
        }


        //Click Event
        private void saveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string updatedProductName = setProductName.Text;
                decimal updatedProductPrice = decimal.Parse(setProductPrice.Text);
                string updatedProductDescription = setProductDescription.Text;
                string updatedProductSelling = setProductSell.Checked ? "Y" : "N";  // RadioButton 상태에 따라 판매중/판매중지 값 설정
                string updatedProductCategory = setProductCategory.SelectedItem.ToString(); // 콤보박스에서 선택된 카테고리 값 가져오기

                // 업데이트 쿼리
                string updateQuery = "UPDATE Product SET " +
                                     "product_name = :productName, " +
                                     "product_price = :productPrice, " +
                                     "product_description = :productDescription, " +
                                     "product_selling = :productSelling, " +
                                     "product_category = :productCategory " +  // 카테고리 추가
                                     "WHERE product_id = :productId";  // 상품 ID로 업데이트

                // OracleConnection 객체 생성
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    using (OracleCommand cmd = new OracleCommand(updateQuery, conn))
                    {
                        // 파라미터 설정
                        cmd.Parameters.Add(new OracleParameter(":productName", OracleDbType.Varchar2)).Value = updatedProductName;
                        cmd.Parameters.Add(new OracleParameter(":productPrice", OracleDbType.Decimal)).Value = updatedProductPrice;
                        cmd.Parameters.Add(new OracleParameter(":productDescription", OracleDbType.Varchar2)).Value = updatedProductDescription;
                        cmd.Parameters.Add(new OracleParameter(":productSelling", OracleDbType.Char)).Value = updatedProductSelling;
                        cmd.Parameters.Add(new OracleParameter(":productCategory", OracleDbType.Varchar2)).Value = updatedProductCategory; // 카테고리 바인딩
                        cmd.Parameters.Add(new OracleParameter(":productId", OracleDbType.Varchar2)).Value = productId;  // 상품 ID 바인딩

                        // 쿼리 실행
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("성공적으로 업데이트되었습니다.");
                            
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("업데이트에 실패했습니다. 다시 시도해주세요.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB 업데이트 중 오류가 발생했습니다: " + ex.Message);
            }
        }
    }
}
