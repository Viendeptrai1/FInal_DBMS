namespace helloworld
{
    partial class frmBaoCaoDonHang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;


        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnNamTruoc = new System.Windows.Forms.Button();
            this.btnNamNay = new System.Windows.Forms.Button();
            this.btnThangTruoc = new System.Windows.Forms.Button();
            this.btnThangNay = new System.Windows.Forms.Button();
            this.btnXem = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnInBaoCao = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblTrungBinhDonHang = new System.Windows.Forms.Label();
            this.lblSoHuy = new System.Windows.Forms.Label();
            this.lblSoDaDuyet = new System.Windows.Forms.Label();
            this.lblSoChuaDuyet = new System.Windows.Forms.Label();
            this.lblTongSanPham = new System.Windows.Forms.Label();
            this.lblTongDonHang = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.dgvDonHang = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHang)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cboTrangThai);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btnNamTruoc);
            this.groupBox1.Controls.Add(this.btnNamNay);
            this.groupBox1.Controls.Add(this.btnThangTruoc);
            this.groupBox1.Controls.Add(this.btnThangNay);
            this.groupBox1.Controls.Add(this.btnXem);
            this.groupBox1.Controls.Add(this.dtpDenNgay);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dtpTuNgay);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(20, 20);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(800, 80);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chọn thời gian và trạng thái";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Location = new System.Drawing.Point(500, 35);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(120, 21);
            this.cboTrangThai.TabIndex = 10;
            this.cboTrangThai.SelectedIndexChanged += new System.EventHandler(this.cboTrangThai_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(450, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Trạng thái:";
            // 
            // btnNamTruoc
            // 
            this.btnNamTruoc.Location = new System.Drawing.Point(700, 30);
            this.btnNamTruoc.Name = "btnNamTruoc";
            this.btnNamTruoc.Size = new System.Drawing.Size(80, 25);
            this.btnNamTruoc.TabIndex = 8;
            this.btnNamTruoc.Text = "Năm trước";
            this.btnNamTruoc.UseVisualStyleBackColor = true;
            this.btnNamTruoc.Click += new System.EventHandler(this.btnNamTruoc_Click);
            // 
            // btnNamNay
            // 
            this.btnNamNay.Location = new System.Drawing.Point(600, 30);
            this.btnNamNay.Name = "btnNamNay";
            this.btnNamNay.Size = new System.Drawing.Size(80, 25);
            this.btnNamNay.TabIndex = 7;
            this.btnNamNay.Text = "Năm nay";
            this.btnNamNay.UseVisualStyleBackColor = true;
            this.btnNamNay.Click += new System.EventHandler(this.btnNamNay_Click);
            // 
            // btnThangTruoc
            // 
            this.btnThangTruoc.Location = new System.Drawing.Point(500, 30);
            this.btnThangTruoc.Name = "btnThangTruoc";
            this.btnThangTruoc.Size = new System.Drawing.Size(80, 25);
            this.btnThangTruoc.TabIndex = 6;
            this.btnThangTruoc.Text = "Tháng trước";
            this.btnThangTruoc.UseVisualStyleBackColor = true;
            this.btnThangTruoc.Click += new System.EventHandler(this.btnThangTruoc_Click);
            // 
            // btnThangNay
            // 
            this.btnThangNay.Location = new System.Drawing.Point(400, 30);
            this.btnThangNay.Name = "btnThangNay";
            this.btnThangNay.Size = new System.Drawing.Size(80, 25);
            this.btnThangNay.TabIndex = 5;
            this.btnThangNay.Text = "Tháng nay";
            this.btnThangNay.UseVisualStyleBackColor = true;
            this.btnThangNay.Click += new System.EventHandler(this.btnThangNay_Click);
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(300, 30);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(80, 25);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Xem";
            this.btnXem.UseVisualStyleBackColor = true;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(200, 32);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(80, 20);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(160, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Đến:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(60, 32);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(80, 20);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(24, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Từ:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnInBaoCao);
            this.groupBox2.Controls.Add(this.btnXuatExcel);
            this.groupBox2.Controls.Add(this.btnLamMoi);
            this.groupBox2.Location = new System.Drawing.Point(20, 120);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(800, 60);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Chức năng";
            // 
            // btnInBaoCao
            // 
            this.btnInBaoCao.Location = new System.Drawing.Point(200, 20);
            this.btnInBaoCao.Name = "btnInBaoCao";
            this.btnInBaoCao.Size = new System.Drawing.Size(100, 30);
            this.btnInBaoCao.TabIndex = 2;
            this.btnInBaoCao.Text = "In báo cáo";
            this.btnInBaoCao.UseVisualStyleBackColor = true;
            this.btnInBaoCao.Click += new System.EventHandler(this.btnInBaoCao_Click);
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Location = new System.Drawing.Point(100, 20);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(100, 30);
            this.btnXuatExcel.TabIndex = 1;
            this.btnXuatExcel.Text = "Xuất Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = true;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(20, 20);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(80, 30);
            this.btnLamMoi.TabIndex = 0;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lblTrungBinhDonHang);
            this.groupBox3.Controls.Add(this.lblSoHuy);
            this.groupBox3.Controls.Add(this.lblSoDaDuyet);
            this.groupBox3.Controls.Add(this.lblSoChuaDuyet);
            this.groupBox3.Controls.Add(this.lblTongSanPham);
            this.groupBox3.Controls.Add(this.lblTongDonHang);
            this.groupBox3.Controls.Add(this.lblTongTien);
            this.groupBox3.Location = new System.Drawing.Point(20, 200);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(800, 80);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Tổng hợp";
            // 
            // lblTrungBinhDonHang
            // 
            this.lblTrungBinhDonHang.AutoSize = true;
            this.lblTrungBinhDonHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrungBinhDonHang.ForeColor = System.Drawing.Color.Purple;
            this.lblTrungBinhDonHang.Location = new System.Drawing.Point(400, 55);
            this.lblTrungBinhDonHang.Name = "lblTrungBinhDonHang";
            this.lblTrungBinhDonHang.Size = new System.Drawing.Size(17, 17);
            this.lblTrungBinhDonHang.TabIndex = 6;
            this.lblTrungBinhDonHang.Text = "0";
            // 
            // lblSoHuy
            // 
            this.lblSoHuy.AutoSize = true;
            this.lblSoHuy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoHuy.ForeColor = System.Drawing.Color.Red;
            this.lblSoHuy.Location = new System.Drawing.Point(400, 35);
            this.lblSoHuy.Name = "lblSoHuy";
            this.lblSoHuy.Size = new System.Drawing.Size(17, 17);
            this.lblSoHuy.TabIndex = 5;
            this.lblSoHuy.Text = "0";
            // 
            // lblSoDaDuyet
            // 
            this.lblSoDaDuyet.AutoSize = true;
            this.lblSoDaDuyet.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoDaDuyet.ForeColor = System.Drawing.Color.Green;
            this.lblSoDaDuyet.Location = new System.Drawing.Point(400, 15);
            this.lblSoDaDuyet.Name = "lblSoDaDuyet";
            this.lblSoDaDuyet.Size = new System.Drawing.Size(17, 17);
            this.lblSoDaDuyet.TabIndex = 4;
            this.lblSoDaDuyet.Text = "0";
            // 
            // lblSoChuaDuyet
            // 
            this.lblSoChuaDuyet.AutoSize = true;
            this.lblSoChuaDuyet.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoChuaDuyet.ForeColor = System.Drawing.Color.Orange;
            this.lblSoChuaDuyet.Location = new System.Drawing.Point(200, 55);
            this.lblSoChuaDuyet.Name = "lblSoChuaDuyet";
            this.lblSoChuaDuyet.Size = new System.Drawing.Size(17, 17);
            this.lblSoChuaDuyet.TabIndex = 3;
            this.lblSoChuaDuyet.Text = "0";
            // 
            // lblTongSanPham
            // 
            this.lblTongSanPham.AutoSize = true;
            this.lblTongSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSanPham.ForeColor = System.Drawing.Color.Blue;
            this.lblTongSanPham.Location = new System.Drawing.Point(200, 35);
            this.lblTongSanPham.Name = "lblTongSanPham";
            this.lblTongSanPham.Size = new System.Drawing.Size(17, 17);
            this.lblTongSanPham.TabIndex = 2;
            this.lblTongSanPham.Text = "0";
            // 
            // lblTongDonHang
            // 
            this.lblTongDonHang.AutoSize = true;
            this.lblTongDonHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongDonHang.ForeColor = System.Drawing.Color.Green;
            this.lblTongDonHang.Location = new System.Drawing.Point(200, 15);
            this.lblTongDonHang.Name = "lblTongDonHang";
            this.lblTongDonHang.Size = new System.Drawing.Size(17, 17);
            this.lblTongDonHang.TabIndex = 1;
            this.lblTongDonHang.Text = "0";
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongTien.ForeColor = System.Drawing.Color.Red;
            this.lblTongTien.Location = new System.Drawing.Point(20, 15);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(17, 17);
            this.lblTongTien.TabIndex = 0;
            this.lblTongTien.Text = "0";
            // 
            // dgvDonHang
            // 
            this.dgvDonHang.AllowUserToAddRows = false;
            this.dgvDonHang.AllowUserToDeleteRows = false;
            this.dgvDonHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDonHang.Location = new System.Drawing.Point(20, 300);
            this.dgvDonHang.Name = "dgvDonHang";
            this.dgvDonHang.ReadOnly = true;
            this.dgvDonHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonHang.Size = new System.Drawing.Size(800, 300);
            this.dgvDonHang.TabIndex = 3;
            // 
            // frmBaoCaoDonHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 620);
            this.Controls.Add(this.dgvDonHang);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmBaoCaoDonHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo đơn hàng";
            this.Load += new System.EventHandler(this.frmBaoCaoDonHang_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHang)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnNamTruoc;
        private System.Windows.Forms.Button btnNamNay;
        private System.Windows.Forms.Button btnThangTruoc;
        private System.Windows.Forms.Button btnThangNay;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnInBaoCao;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblTrungBinhDonHang;
        private System.Windows.Forms.Label lblSoHuy;
        private System.Windows.Forms.Label lblSoDaDuyet;
        private System.Windows.Forms.Label lblSoChuaDuyet;
        private System.Windows.Forms.Label lblTongSanPham;
        private System.Windows.Forms.Label lblTongDonHang;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.DataGridView dgvDonHang;
    }
}
