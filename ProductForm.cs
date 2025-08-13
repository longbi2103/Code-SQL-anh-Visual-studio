using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.Extensions.Configuration;

namespace Register_and_Login_Function
{
    public partial class ProductForm: Form
    {
        private DataTable _dtProducts;
        public ProductForm()
        {
            InitializeComponent();
        }


        private void ProductForm_Load(object sender, EventArgs e)
        {
            txtSearch.Text = "Search by name...";
            LoadCombos();
            LoadProducts();
            ClearInputs();
        }

        // 1) Load danh mục & nhà cung cấp vào ComboBox
        private void LoadCombos()
        {
            using (var conn = new DatabaseHelper().GetConnection())
            {
                conn.Open();

                // Categories
                using (var daCat = new SqlDataAdapter("SELECT CategoryID, CategoryLabel FROM ProductCategories ORDER BY CategoryLabel", conn))
                {
                    var dtCat = new DataTable();
                    daCat.Fill(dtCat);
                    //cbCategory.DataSource = dtCat;
                    //cbCategory.DisplayMember = "CategoryLabel";
                    //cbCategory.ValueMember = "CategoryID";
                }

                // Vendors
                using (var daVen = new SqlDataAdapter("SELECT VendorID, VendorName FROM Vendors ORDER BY VendorName", conn))
                {
                    var dtVen = new DataTable();
                    daVen.Fill(dtVen);
                    //cbVendor.DataSource = dtVen;
                    //cbVendor.DisplayMember = "VendorName";
                    //cbVendor.ValueMember = "VendorID";
                }
            }
        }

        // 2) Load danh sách sản phẩm (JOIN để hiển thị tên danh mục/nhà cung cấp)
        private void LoadProducts()
        {
            using (var conn = new DatabaseHelper().GetConnection())
            using (var da = new SqlDataAdapter(
                @"SELECT 
                p.ProductID,
                p.ItemName,
                p.RetailPrice,
                p.InventoryCount,
                c.CategoryLabel,
                v.VendorName,
                p.CategoryID,
                p.VendorID,
                p.ProductDetails
              FROM Products p
              JOIN ProductCategories c ON p.CategoryID = c.CategoryID
              JOIN Vendors v ON p.VendorID = v.VendorID
              ORDER BY p.ProductID", conn))
            {
                _dtProducts = new DataTable();
                da.Fill(_dtProducts);
                dgvProducts.DataSource = _dtProducts;

                // Ẩn cột khoá ngoại để không rối UI
                if (dgvProducts.Columns["CategoryID"] != null) dgvProducts.Columns["CategoryID"].Visible = false;
                if (dgvProducts.Columns["VendorID"] != null) dgvProducts.Columns["VendorID"].Visible = false;
                if (dgvProducts.Columns["ProductDetails"] != null) dgvProducts.Columns["ProductDetails"].Visible = false;
            }
        }

        // 3) Reset input
        private void ClearInputs()
        {
            //txtID.Clear();
            //txtName.Clear();
            //nudPrice.Value = 0.01M;
            //nudStock.Value = 0;
            //if (cbCategory.Items.Count > 0) cbCategory.SelectedIndex = 0;
            //if (cbVendor.Items.Count > 0) cbVendor.SelectedIndex = 0;
            //txtDetails.Clear();
            //txtName.Focus();
        }

        // 4) Đổ dữ liệu khi chọn dòng
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];

            //txtID.Text = row.Cells["ProductID"].Value?.ToString();
            //txtName.Text = row.Cells["ItemName"].Value?.ToString();

            //if (decimal.TryParse(row.Cells["RetailPrice"].Value?.ToString(), out var price))
            //    nudPrice.Value = Math.Min(nudPrice.Maximum, Math.Max(nudPrice.Minimum, price));

            //if (int.TryParse(row.Cells["InventoryCount"].Value?.ToString(), out var stock))
            //    nudStock.Value = Math.Min(nudStock.Maximum, Math.Max(nudStock.Minimum, stock));

            //// set SelectedValue theo ID (đã lấy sẵn trong grid)
            //if (int.TryParse(row.Cells["CategoryID"].Value?.ToString(), out var catId))
            //    cbCategory.SelectedValue = catId;

            //if (int.TryParse(row.Cells["VendorID"].Value?.ToString(), out var venId))
            //    cbVendor.SelectedValue = venId;

            //txtDetails.Text = row.Cells["ProductDetails"].Value?.ToString();
        }

        // 5) Validate input
        private bool ValidateInput(out string error)
        {
            //if (string.IsNullOrWhiteSpace(txtName.Text))
            //{
            //    error = "Item Name is required.";
            //    return false;
            //}
            //if (nudPrice.Value <= 0)
            //{
            //    error = "Retail Price must be > 0.";
            //    return false;
            //}
            //if (nudStock.Value < 0)
            //{
            //    error = "Inventory Count must be >= 0.";
            //    return false;
            //}
            //if (cbCategory.SelectedValue == null)
            //{
            //    error = "Please select a Category.";
            //    return false;
            //}
            //if (cbVendor.SelectedValue == null)
            //{
            //    error = "Please select a Vendor.";
            //    return false;
            //}

            //error = null;
            //return true;

            error = null;
            return true;

        }

        // 6) Thêm
        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        // 7) Cập nhật
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrWhiteSpace(txtID.Text))
            //{
            //    MessageBox.Show("Please select a product to update."); return;
            //}
            //if (!ValidateInput(out var error))
            //{
            //    MessageBox.Show(error); return;
            //}

            //using (var conn = new DatabaseHelper().GetConnection())
            //using (var cmd = new SqlCommand(
            //    @"UPDATE Products
            //  SET ItemName=@name, RetailPrice=@price, CategoryID=@cat, VendorID=@ven, 
            //      InventoryCount=@stock, ProductDetails=@details
            //  WHERE ProductID=@id", conn))
            //{
            //    cmd.Parameters.Add("@id", SqlDbType.Int).Value = int.Parse(txtID.Text);
            //    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = txtName.Text.Trim();
            //    var pPrice = cmd.Parameters.Add("@price", SqlDbType.Decimal);
            //    pPrice.Precision = 12; pPrice.Scale = 2; pPrice.Value = nudPrice.Value;

            //    cmd.Parameters.Add("@cat", SqlDbType.Int).Value = (int)cbCategory.SelectedValue;
            //    cmd.Parameters.Add("@ven", SqlDbType.Int).Value = (int)cbVendor.SelectedValue;
            //    cmd.Parameters.Add("@stock", SqlDbType.Int).Value = Convert.ToInt32(nudStock.Value);
            //    cmd.Parameters.Add("@details", SqlDbType.NVarChar).Value = (object)txtDetails.Text ?? DBNull.Value;

            //    conn.Open();
            //    cmd.ExecuteNonQuery();
            //}

            //LoadProducts();
            //ClearInputs();
        }

        // 8) Xoá
        private void btnDelete_Click(object sender, EventArgs e)
        {
            //if (string.IsNullOrWhiteSpace(txtID.Text))
            //{
            //    MessageBox.Show("Please select a product to delete."); return;
            //}

            //if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            //    return;

            //try
            //{
            //    using (var conn = new DatabaseHelper().GetConnection())
            //    using (var cmd = new SqlCommand("DELETE FROM Products WHERE ProductID=@id", conn))
            //    {
            //        cmd.Parameters.Add("@id", SqlDbType.Int).Value = int.Parse(txtID.Text);
            //        conn.Open();
            //        cmd.ExecuteNonQuery();
            //    }

            //    LoadProducts();
            //    ClearInputs();
            //}
            //catch (SqlException ex)
            //{
            //    // Có thể bị ràng buộc FK nếu sản phẩm đã xuất hiện trong OrderLineItems
            //    MessageBox.Show("Cannot delete this product. It may be referenced by orders.\n\n" + ex.Message);
            //}
        }

        // 9) Clear và Refresh
        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
            txtSearch.Clear();
        }

        // 10) Tìm kiếm theo tên (lọc tại client)
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

