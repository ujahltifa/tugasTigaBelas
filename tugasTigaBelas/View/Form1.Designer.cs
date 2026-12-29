namespace tugasTigaBelas.View
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblJudul = new System.Windows.Forms.Label();
            this.btnUjiKoneksi = new System.Windows.Forms.Button();
            this.btnSegarkan = new System.Windows.Forms.Button();
            this.grpData = new System.Windows.Forms.GroupBox();
            this.lblKode = new System.Windows.Forms.Label();
            this.txtKodeBuku = new System.Windows.Forms.TextBox();
            this.lblJudulBuku = new System.Windows.Forms.Label();
            this.txtJudulBuku = new System.Windows.Forms.TextBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.txtKategori = new System.Windows.Forms.TextBox();
            this.lblTahun = new System.Windows.Forms.Label();
            this.txtTahunTerbit = new System.Windows.Forms.TextBox();
            this.lblPengarang = new System.Windows.Forms.Label();
            this.txtPengarang = new System.Windows.Forms.TextBox();
            this.lblStok = new System.Windows.Forms.Label();
            this.txtStokBuku = new System.Windows.Forms.TextBox();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnUbah = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnBersihkan = new System.Windows.Forms.Button();
            this.dgvBuku = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuku)).BeginInit();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(56)))), ((int)(((byte)(100)))));
            this.lblJudul.Location = new System.Drawing.Point(22, 14);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(520, 30);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Aplikasi Perpustakaan - Tugas Bab XIII (CRUD)";
            // 
            // btnUjiKoneksi
            // 
            this.btnUjiKoneksi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(56)))), ((int)(((byte)(100)))));
            this.btnUjiKoneksi.FlatAppearance.BorderSize = 0;
            this.btnUjiKoneksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUjiKoneksi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUjiKoneksi.ForeColor = System.Drawing.Color.White;
            this.btnUjiKoneksi.Location = new System.Drawing.Point(650, 14);
            this.btnUjiKoneksi.Name = "btnUjiKoneksi";
            this.btnUjiKoneksi.Size = new System.Drawing.Size(113, 30);
            this.btnUjiKoneksi.TabIndex = 1;
            this.btnUjiKoneksi.Text = "Uji Koneksi";
            this.btnUjiKoneksi.UseVisualStyleBackColor = false;
            this.btnUjiKoneksi.Click += new System.EventHandler(this.btnUjiKoneksi_Click);
            // 
            // btnSegarkan
            // 
            this.btnSegarkan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.btnSegarkan.FlatAppearance.BorderSize = 0;
            this.btnSegarkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSegarkan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSegarkan.ForeColor = System.Drawing.Color.White;
            this.btnSegarkan.Location = new System.Drawing.Point(775, 14);
            this.btnSegarkan.Name = "btnSegarkan";
            this.btnSegarkan.Size = new System.Drawing.Size(123, 30);
            this.btnSegarkan.TabIndex = 2;
            this.btnSegarkan.Text = "Segarkan Data";
            this.btnSegarkan.UseVisualStyleBackColor = false;
            this.btnSegarkan.Click += new System.EventHandler(this.btnSegarkan_Click);
            // 
            // grpData
            // 
            this.grpData.Controls.Add(this.lblKode);
            this.grpData.Controls.Add(this.txtKodeBuku);
            this.grpData.Controls.Add(this.lblJudulBuku);
            this.grpData.Controls.Add(this.txtJudulBuku);
            this.grpData.Controls.Add(this.lblKategori);
            this.grpData.Controls.Add(this.txtKategori);
            this.grpData.Controls.Add(this.lblTahun);
            this.grpData.Controls.Add(this.txtTahunTerbit);
            this.grpData.Controls.Add(this.lblPengarang);
            this.grpData.Controls.Add(this.txtPengarang);
            this.grpData.Controls.Add(this.lblStok);
            this.grpData.Controls.Add(this.txtStokBuku);
            this.grpData.Controls.Add(this.btnSimpan);
            this.grpData.Controls.Add(this.btnUbah);
            this.grpData.Controls.Add(this.btnHapus);
            this.grpData.Controls.Add(this.btnBersihkan);
            this.grpData.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpData.Location = new System.Drawing.Point(20, 55);
            this.grpData.Name = "grpData";
            this.grpData.Size = new System.Drawing.Size(880, 150);
            this.grpData.TabIndex = 3;
            this.grpData.TabStop = false;
            this.grpData.Text = "Kelola Data Buku (Klik baris pada tabel untuk Ubah / Hapus)";
            // 
            // lblKode
            // 
            this.lblKode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKode.Location = new System.Drawing.Point(18, 28);
            this.lblKode.Name = "lblKode";
            this.lblKode.Size = new System.Drawing.Size(85, 20);
            this.lblKode.TabIndex = 0;
            this.lblKode.Text = "Kode Buku";
            // 
            // txtKodeBuku
            // 
            this.txtKodeBuku.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKodeBuku.Location = new System.Drawing.Point(110, 26);
            this.txtKodeBuku.MaxLength = 20;
            this.txtKodeBuku.Name = "txtKodeBuku";
            this.txtKodeBuku.Size = new System.Drawing.Size(139, 31);
            this.txtKodeBuku.TabIndex = 1;
            // 
            // lblJudulBuku
            // 
            this.lblJudulBuku.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblJudulBuku.Location = new System.Drawing.Point(272, 28);
            this.lblJudulBuku.Name = "lblJudulBuku";
            this.lblJudulBuku.Size = new System.Drawing.Size(85, 20);
            this.lblJudulBuku.TabIndex = 2;
            this.lblJudulBuku.Text = "Judul Buku";
            // 
            // txtJudulBuku
            // 
            this.txtJudulBuku.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtJudulBuku.Location = new System.Drawing.Point(365, 26);
            this.txtJudulBuku.MaxLength = 120;
            this.txtJudulBuku.Name = "txtJudulBuku";
            this.txtJudulBuku.Size = new System.Drawing.Size(259, 31);
            this.txtJudulBuku.TabIndex = 3;
            // 
            // lblKategori
            // 
            this.lblKategori.Location = new System.Drawing.Point(639, 26);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(93, 31);
            this.lblKategori.TabIndex = 12;
            this.lblKategori.Text = "Kategori";
            // 
            // txtKategori
            // 
            this.txtKategori.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKategori.Location = new System.Drawing.Point(707, 26);
            this.txtKategori.MaxLength = 50;
            this.txtKategori.Name = "txtKategori";
            this.txtKategori.Size = new System.Drawing.Size(153, 31);
            this.txtKategori.TabIndex = 10;
            // 
            // lblTahun
            // 
            this.lblTahun.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTahun.Location = new System.Drawing.Point(18, 64);
            this.lblTahun.Name = "lblTahun";
            this.lblTahun.Size = new System.Drawing.Size(85, 20);
            this.lblTahun.TabIndex = 4;
            this.lblTahun.Text = "Tahun Terbit";
            // 
            // txtTahunTerbit
            // 
            this.txtTahunTerbit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTahunTerbit.Location = new System.Drawing.Point(110, 62);
            this.txtTahunTerbit.MaxLength = 10;
            this.txtTahunTerbit.Name = "txtTahunTerbit";
            this.txtTahunTerbit.Size = new System.Drawing.Size(139, 31);
            this.txtTahunTerbit.TabIndex = 5;
            // 
            // lblPengarang
            // 
            this.lblPengarang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPengarang.Location = new System.Drawing.Point(272, 64);
            this.lblPengarang.Name = "lblPengarang";
            this.lblPengarang.Size = new System.Drawing.Size(85, 20);
            this.lblPengarang.TabIndex = 6;
            this.lblPengarang.Text = "Pengarang";
            // 
            // txtPengarang
            // 
            this.txtPengarang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPengarang.Location = new System.Drawing.Point(365, 62);
            this.txtPengarang.MaxLength = 100;
            this.txtPengarang.Name = "txtPengarang";
            this.txtPengarang.Size = new System.Drawing.Size(159, 31);
            this.txtPengarang.TabIndex = 7;
            // 
            // lblStok
            // 
            this.lblStok.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStok.Location = new System.Drawing.Point(552, 64);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(85, 20);
            this.lblStok.TabIndex = 8;
            this.lblStok.Text = "Stok Buku";
            // 
            // txtStokBuku
            // 
            this.txtStokBuku.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStokBuku.Location = new System.Drawing.Point(640, 62);
            this.txtStokBuku.MaxLength = 10;
            this.txtStokBuku.Name = "txtStokBuku";
            this.txtStokBuku.Size = new System.Drawing.Size(119, 31);
            this.txtStokBuku.TabIndex = 9;
            // 
            // btnSimpan
            // 
            this.btnSimpan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(56)))), ((int)(((byte)(100)))));
            this.btnSimpan.FlatAppearance.BorderSize = 0;
            this.btnSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSimpan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSimpan.ForeColor = System.Drawing.Color.White;
            this.btnSimpan.Location = new System.Drawing.Point(110, 103);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(118, 30);
            this.btnSimpan.TabIndex = 14;
            this.btnSimpan.Text = "Simpan Baru";
            this.btnSimpan.UseVisualStyleBackColor = false;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnUbah
            // 
            this.btnUbah.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(99)))), ((int)(((byte)(0)))));
            this.btnUbah.FlatAppearance.BorderSize = 0;
            this.btnUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUbah.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUbah.ForeColor = System.Drawing.Color.White;
            this.btnUbah.Location = new System.Drawing.Point(240, 103);
            this.btnUbah.Name = "btnUbah";
            this.btnUbah.Size = new System.Drawing.Size(118, 30);
            this.btnUbah.TabIndex = 15;
            this.btnUbah.Text = "Ubah Data";
            this.btnUbah.UseVisualStyleBackColor = false;
            this.btnUbah.Click += new System.EventHandler(this.btnUbah_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnHapus.FlatAppearance.BorderSize = 0;
            this.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHapus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHapus.ForeColor = System.Drawing.Color.White;
            this.btnHapus.Location = new System.Drawing.Point(370, 103);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(118, 30);
            this.btnHapus.TabIndex = 16;
            this.btnHapus.Text = "Hapus Data";
            this.btnHapus.UseVisualStyleBackColor = false;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnBersihkan
            // 
            this.btnBersihkan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnBersihkan.FlatAppearance.BorderSize = 0;
            this.btnBersihkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBersihkan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBersihkan.ForeColor = System.Drawing.Color.White;
            this.btnBersihkan.Location = new System.Drawing.Point(500, 103);
            this.btnBersihkan.Name = "btnBersihkan";
            this.btnBersihkan.Size = new System.Drawing.Size(123, 30);
            this.btnBersihkan.TabIndex = 17;
            this.btnBersihkan.Text = "Bersihkan Form";
            this.btnBersihkan.UseVisualStyleBackColor = false;
            this.btnBersihkan.Click += new System.EventHandler(this.btnBersihkan_Click);
            // 
            // dgvBuku
            // 
            this.dgvBuku.AllowUserToAddRows = false;
            this.dgvBuku.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(235)))), ((int)(((byte)(247)))));
            this.dgvBuku.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBuku.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBuku.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(56)))), ((int)(((byte)(100)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBuku.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvBuku.ColumnHeadersHeight = 34;
            this.dgvBuku.EnableHeadersVisualStyles = false;
            this.dgvBuku.Location = new System.Drawing.Point(20, 220);
            this.dgvBuku.MultiSelect = false;
            this.dgvBuku.Name = "dgvBuku";
            this.dgvBuku.ReadOnly = true;
            this.dgvBuku.RowHeadersWidth = 62;
            this.dgvBuku.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBuku.Size = new System.Drawing.Size(880, 290);
            this.dgvBuku.TabIndex = 4;
            this.dgvBuku.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBuku_CellClick);
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(20, 520);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(880, 20);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Status: -";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(920, 550);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.btnUjiKoneksi);
            this.Controls.Add(this.btnSegarkan);
            this.Controls.Add(this.grpData);
            this.Controls.Add(this.dgvBuku);
            this.Controls.Add(this.lblStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Aplikasi Perpustakaan - Tugas Bab XIII (CRUD Update & Delete)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpData.ResumeLayout(false);
            this.grpData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuku)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Button btnUjiKoneksi;
        private System.Windows.Forms.Button btnSegarkan;
        private System.Windows.Forms.GroupBox grpData;
        private System.Windows.Forms.Label lblKode;
        private System.Windows.Forms.TextBox txtKodeBuku;
        private System.Windows.Forms.Label lblJudulBuku;
        private System.Windows.Forms.TextBox txtJudulBuku;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.TextBox txtKategori;
        private System.Windows.Forms.Label lblTahun;
        private System.Windows.Forms.TextBox txtTahunTerbit;
        private System.Windows.Forms.Label lblPengarang;
        private System.Windows.Forms.TextBox txtPengarang;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.TextBox txtStokBuku;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnUbah;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnBersihkan;
        private System.Windows.Forms.DataGridView dgvBuku;
        private System.Windows.Forms.Label lblStatus;
    }
}
