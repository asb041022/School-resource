using Oracle.DataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace system
{
    public partial class NewProduct : Form
    {
        public NewProduct()
        {
            InitializeComponent();
            InitializeCategoryComboBox();
        }

        //ComboBox
        private void InitializeCategoryComboBox()
        {
            // 카테고리 콤보박스 항목 추가
            newProductCategory.Items.AddRange(new string[] { "식사", "라면", "분식", "음료", "과자", "기타" });

            // 기본 선택 항목 설정 (선택을 하지 않은 상태로 두거나 기본값 설정 가능)
            newProductCategory.SelectedIndex = 0;  // 기본값: "식사"
        }

        //Click Event
        private void saveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // 입력값
                string productName = newProductName.Text.Trim();
                string productDescription = newProductDescription.Text.Trim();
                decimal productPrice = Convert.ToDecimal(newProductPrice.Text.Trim());
                string productSell = newProductSell.Checked ? "Y" : "N";
                string productCategory = newProductCategory.SelectedItem.ToString();  // 카테고리 값 가져오기

                // DB 연결
                string connectionString = "User Id=pcProject; Password=1111; Data Source=(DESCRIPTION = (ADDRESS = (PROTOCOL = TCP)(HOST = Wonderland)(PORT = 1521))" +
                    "(CONNECT_DATA = (SERVER = DEDICATED) (SERVICE_NAME = xe) ) );";
                using (OracleConnection connection = new OracleConnection(connectionString))
                {
                    connection.Open();

                    // 상품 ID는 자동으로 시퀀스를 통해 생성되므로 직접 생성하지 않음

                    // 상품명 중복 확인
                    string checkProductNameQuery = "SELECT COUNT(*) FROM Product WHERE product_name = :product_name";
                    using (OracleCommand checkProductNameCommand = new OracleCommand(checkProductNameQuery, connection))
                    {
                        checkProductNameCommand.Parameters.Add(":product_name", productName);
                        int productNameCount = Convert.ToInt32(checkProductNameCommand.ExecuteScalar());

                        if (productNameCount > 0)
                        {
                            MessageBox.Show("이미 존재하는 상품명입니다.");
                            return;
                        }
                    }

                    // 상품 정보 저장
                    string insertProductQuery = @"
                INSERT INTO Product (product_name, product_description, product_price, product_selling, product_category)
                VALUES (:product_name, :product_description, :product_price, :product_selling, :product_category)";

                    using (OracleCommand insertProductCommand = new OracleCommand(insertProductQuery, connection))
                    {
                        insertProductCommand.Parameters.Add(":product_name", productName);
                        insertProductCommand.Parameters.Add(":product_description", productDescription);
                        insertProductCommand.Parameters.Add(":product_price", productPrice);
                        insertProductCommand.Parameters.Add(":product_selling", productSell);
                        insertProductCommand.Parameters.Add(":product_category", productCategory);  // 카테고리 값 저장

                        insertProductCommand.ExecuteNonQuery();
                        MessageBox.Show("상품이 저장되었습니다.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"오류 발생: {ex.Message}");
            }
        }

    }
}
