using System;
using Npgsql;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace responsi_junpro_517643
{
    public partial class Form1 : Form
    {
        private NpgsqlConnection conn;
        private string connString = "Host=localhost;Port=5433;Username=Postgres;Password=soobinie;Database=responsi-junpro";
        private string sql = "";
        private NpgsqlCommand cmd;
        private DataTable dt;

        public Form1()
        {
            InitializeComponent();
        }

        private void EstablishConn(string connString)
        {
            try
            {
                this.connString = connString;
                conn = new NpgsqlConnection(connString);
                conn.Open();
                MessageBox.Show("Connection to PostgreSQL is success!", "Connection Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to PostgreSQL! Error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EshtablishConn()
        {
            MessageBox.Show("Connection to PostgreSQL is success!", "Initialing Connection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadProyek()
        {
            try
            {
                using (var con = new NpgsqlConnection(connString))
                {
                    con.Open();
                    sql = "SELECT proyek_id, nama_proyek, client, budget FROM proyek";
                    using (var cmd = new NpgsqlCommand(sql, con))
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        cb_proyek.DisplayMember = "nama_proyek";
                        cb_proyek.ValueMember = "proyek_id";
                        cb_proyek.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                using (var con = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT * FROM dev_select()";
                    using (var cmd = new NpgsqlCommand(sql, con))
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgv_dev.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error"+ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void bt_insert_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT dev_insert(@nama_dev, @status_kontrak, @fitur_selesai, @jumlah_bug, @id_proyek)";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nama_dev", tb_NamaDev.Text);
                        cmd.Parameters.AddWithValue("@status_kontrak", cb_kontrak.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@fitur_selesai", tb_fitur.Text);
                        cmd.Parameters.AddWithValue("@jumlah_bug", tb_bug.Text);
                        cmd.Parameters.AddWithValue("@id_proyek", cb_proyek.SelectedValue.ToString());

                        cmd.ExecuteNonQuery(); 

                        MessageBox.Show("Data Developer berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData(); 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Insert: Pastikan semua data terisi dan sesuai. Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bt_update_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT dev_update(@id_dev, @nama_dev, @status_kontrak, @fitur_selesai, @jumlah_bug, @id_proyek)";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_dev", tb_idDev.Text);
                        cmd.Parameters.AddWithValue("@nama_dev", tb_NamaDev.Text);
                        cmd.Parameters.AddWithValue("@status_kontrak", cb_kontrak.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@fitur_selesai", int.Parse(tb_fitur.Text));
                        cmd.Parameters.AddWithValue("@jumlah_bug", int.Parse(tb_bug.Text));
                        cmd.Parameters.AddWithValue("@id_proyek", cb_proyek.SelectedValue.ToString());

                        cmd.ExecuteNonQuery(); 

                        MessageBox.Show("Data Developer berhasil diperbarui!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData(); 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Update. Pastikan ID Dev benar dan data angka (Fitur/Bug) valid. Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bt_delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tb_idDev.Text))
            {
                MessageBox.Show("Silakan pilih baris data atau masukkan ID Developer yang akan dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Apakah Anda yakin ingin menghapus Developer ID: {tb_idDev.Text}?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();
                        sql = "SELECT dev_delete(@id_dev)";
                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id_dev", tb_idDev.Text);

                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Data Developer berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData(); 
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal Delete. Error: " + ex.Message, "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void bt_loadData_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}

