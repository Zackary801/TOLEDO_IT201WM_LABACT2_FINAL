using MySql.Data.MySqlClient;
using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace TOLEDO_IT201WM_LABACT2_FINAL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lbl_lostItems_Click(object sender, EventArgs e)
        {

        }

        private void txtQRItemCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }


        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                var conn = DatabaseConnection.GetConnection();
                conn.Open();

                string query = @"INSERT INTO LostItems 
                (ItemCode, ItemName, Description, LocationFound, DateReported, Status, QRCodeData)
                VALUES (@ItemCode, @ItemName, @Description, @LocationFound, @DateReported, @Status, @QRCodeData)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ItemCode", txtItemCode.Text);
                cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text);
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                cmd.Parameters.AddWithValue("@LocationFound", txtLocFound.Text);
                cmd.Parameters.AddWithValue("@DateReported", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@Status", cbStatus.Text);
                cmd.Parameters.AddWithValue("@QRCodeData", txtItemCode.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Item Added!");

                LoadData(); // refresh table
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            LoadDashboard();

        }

        void LoadData()
        {
            var conn = DatabaseConnection.GetConnection();

            MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM LostItems", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            txtItemCode.Text = "ITEM-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            LoadData();
            LoadDashboard();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                string qrText = txtItemCode.Text;

                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);

                Bitmap qrImage = qrCode.GetGraphic(5);

                pictureBox1.Image = qrImage;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "PNG Image|*.png";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image.Save(save.FileName, System.Drawing.Imaging.ImageFormat.Png);
                    MessageBox.Show("QR Saved!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                var conn = DatabaseConnection.GetConnection();
                conn.Open();

                string query = @"UPDATE LostItems SET
                ItemName=@ItemName,
                Description=@Description,
                LocationFound=@LocationFound,
                DateReported=@DateReported,
                Status=@Status,
                QRCodeData=@QRCodeData
                WHERE ItemCode=@ItemCode";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ItemCode", txtItemCode.Text);
                cmd.Parameters.AddWithValue("@ItemName", txtItemName.Text);
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                cmd.Parameters.AddWithValue("@LocationFound", txtLocFound.Text);
                cmd.Parameters.AddWithValue("@DateReported", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@Status", cbStatus.Text);
                cmd.Parameters.AddWithValue("@QRCodeData", txtItemCode.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Item Updated!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            LoadDashboard();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                var conn = DatabaseConnection.GetConnection();
                conn.Open();

                string query = "DELETE FROM LostItems WHERE ItemCode=@ItemCode";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ItemCode", txtItemCode.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Item Deleted!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            LoadDashboard();
        }

        private void txtSearchBar_TextChanged(object sender, EventArgs e)
        {
            var conn = DatabaseConnection.GetConnection();

            string query = @"SELECT * FROM LostItems 
            WHERE ItemName LIKE @search OR ItemCode LIKE @search";

            MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
            da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearchBar.Text + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtItemCode.Text = row.Cells["ItemCode"].Value.ToString();
                txtItemName.Text = row.Cells["ItemName"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value.ToString();
                txtLocFound.Text = row.Cells["LocationFound"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["DateReported"].Value);
                cbStatus.Text = row.Cells["Status"].Value.ToString();
            }
        }
        void LoadDashboard()
        {
            var conn = DatabaseConnection.GetConnection();
            conn.Open();

            // Lost counter
            MySqlCommand cmdLost = new MySqlCommand(
                "SELECT COUNT(*) FROM LostItems WHERE Status='Lost'", conn);
            lbllost.Text = cmdLost.ExecuteScalar().ToString();

            // Found counter
            MySqlCommand cmdFound = new MySqlCommand(
                "SELECT COUNT(*) FROM LostItems WHERE Status='Found'", conn);
            lblfound.Text = cmdFound.ExecuteScalar().ToString();

            // Claimed counter
            MySqlCommand cmdClaimed = new MySqlCommand(
                "SELECT COUNT(*) FROM LostItems WHERE Status='Claimed'", conn);
            lblclaimed.Text = cmdClaimed.ExecuteScalar().ToString();

            conn.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }
    }
}
