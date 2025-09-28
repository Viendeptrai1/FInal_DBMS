namespace helloworld
{
    partial class frmBaoCaoTonKho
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
            this.chkChiCoHang = new System.Windows.Forms.CheckBox();
            this.btnTatCa = new System.Windows.Forms.Button();
            this.btnHetHang = new System.Windows.Forms.Button();
            this.btnSapHetHang = new System.Windows.Forms.Button();
            this.txtNgưỡng = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboKho = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnInBaoCao = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lblSoSanPham = new System.Windows.Forms.Label();
            this.lblTongSoLuong = new System.Windows.Forms.Label();
            this.lblTongGiaTri = new System.Windows.Forms.Label();
            this.dgvTonKho = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkChiCoHang);
            this.groupBox1.Controls.Add(this.btnTatCa);
            this.groupBox1.Controls.Add(this.btnHetHang);
            this.groupBox1.Controls.Add(this.btnSapHetHang);
            this.groupBox1.Controls.Add(this.txtNgưỡng);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cboKho);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(20, 20);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(800, 80);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Bộ lọc";
            // 
            // chkChiCoHang
            // 
            this.chkChiCoHang.AutoSize = true;
            this.chkChiCoHang.Location = new System.Drawing.Point(300, 37);
            this.chkChiCoHang.Name = "chkChiCoHang";
            this.chkChiCoHang.Size = new System.Drawing.Size(120, 17);
            this.chkChiCoHang.TabIndex = 7;
            this.chkChiCoHang.Text = "Chỉ sản phẩm có hàng";
            this.chkChiCoHang.UseVisualStyleBackColor = true;
            this.chkChiCoHang.CheckedChanged += new System.EventHandler(this.chkChiCoHang_CheckedChanged);
            // 
            // btnTatCa
            // 
            this.btnTatCa.Location = new System.Drawing.Point(700, 30);
            this.btnTatCa.Name = "btnTatCa";
            this.btnTatCa.Size = new System.Drawing.Size(80, 30);
            this.btnTatCa.TabIndex = 6;
            this.btnTatCa.Text = "Tất cả";
            this.btnTatCa.UseVisualStyleBackColor = true;
            this.btnTatCa.Click += new System.EventHandler(this.btnTatCa_Click);
            // 
            // btnHetHang
            // 
            this.btnHetHang.Location = new System.Drawing.Point(600, 30);
            this.btnHetHang.Name = "btnHetHang";
            this.btnHetHang.Size = new System.Drawing.Size(80, 30);
            this.btnHetHang.TabIndex = 5;
            this.btnHetHang.Text = "Hết hàng";
            this.btnHetHang.UseVisualStyleBackColor = true;
            this.btnHetHang.Click += new System.EventHandler(this.btnHetHang_Click);
            // 
            // btnSapHetHang
            // 
            this.btnSapHetHang.Location = new System.Drawing.Point(500, 30);
            this.btnSapHetHang.Name = "btnSapHetHang";
            this.btnSapHetHang.Size = new System.Drawing.Size(80, 30);
            this.btnSapHetHang.TabIndex = 4;
            this.btnSapHetHang.Text = "Sắp hết hàng";
            this.btnSapHetHang.UseVisualStyleBackColor = true;
            this.btnSapHetHang.Click += new System.EventHandler(this.btnSapHetHang_Click);
            // 
            // txtNgưỡng
            // 
            this.txtNgưỡng.Location = new System.Drawing.Point(420, 35);
            this.txtNgưỡng.Name = "txtNgưỡng";
            this.txtNgưỡng.Size = new System.Drawing.Size(60, 20);
            this.txtNgưỡng.TabIndex = 3;
            this.txtNgưỡng.Text = "10";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(360, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Ngưỡng:";
            // 
            // cboKho
            // 
            this.cboKho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKho.FormattingEnabled = true;
            this.cboKho.Location = new System.Drawing.Point(80, 35);
            this.cboKho.Name = "cboKho";
            this.cboKho.Size = new System.Drawing.Size(200, 21);
            this.cboKho.TabIndex = 1;
            this.cboKho.SelectedIndexChanged += new System.EventHandler(this.cboKho_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Kho:";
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
            this.groupBox3.Controls.Add(this.lblSoSanPham);
            this.groupBox3.Controls.Add(this.lblTongSoLuong);
            this.groupBox3.Controls.Add(this.lblTongGiaTri);
            this.groupBox3.Location = new System.Drawing.Point(20, 200);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(800, 60);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Tổng hợp";
            // 
            // lblSoSanPham
            // 
            this.lblSoSanPham.AutoSize = true;
            this.lblSoSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoSanPham.ForeColor = System.Drawing.Color.Blue;
            this.lblSoSanPham.Location = new System.Drawing.Point(500, 25);
            this.lblSoSanPham.Name = "lblSoSanPham";
            this.lblSoSanPham.Size = new System.Drawing.Size(17, 17);
            this.lblSoSanPham.TabIndex = 2;
            this.lblSoSanPham.Text = "0";
            // 
            // lblTongSoLuong
            // 
            this.lblTongSoLuong.AutoSize = true;
            this.lblTongSoLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSoLuong.ForeColor = System.Drawing.Color.Green;
            this.lblTongSoLuong.Location = new System.Drawing.Point(250, 25);
            this.lblTongSoLuong.Name = "lblTongSoLuong";
            this.lblTongSoLuong.Size = new System.Drawing.Size(17, 17);
            this.lblTongSoLuong.TabIndex = 1;
            this.lblTongSoLuong.Text = "0";
            // 
            // lblTongGiaTri
            // 
            this.lblTongGiaTri.AutoSize = true;
            this.lblTongGiaTri.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongGiaTri.ForeColor = System.Drawing.Color.Red;
            this.lblTongGiaTri.Location = new System.Drawing.Point(20, 25);
            this.lblTongGiaTri.Name = "lblTongGiaTri";
            this.lblTongGiaTri.Size = new System.Drawing.Size(17, 17);
            this.lblTongGiaTri.TabIndex = 0;
            this.lblTongGiaTri.Text = "0";
            // 
            // dgvTonKho
            // 
            this.dgvTonKho.AllowUserToAddRows = false;
            this.dgvTonKho.AllowUserToDeleteRows = false;
            this.dgvTonKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTonKho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTonKho.Location = new System.Drawing.Point(20, 280);
            this.dgvTonKho.Name = "dgvTonKho";
            this.dgvTonKho.ReadOnly = true;
            this.dgvTonKho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTonKho.Size = new System.Drawing.Size(800, 300);
            this.dgvTonKho.TabIndex = 3;
            // 
            // frmBaoCaoTonKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 600);
            this.Controls.Add(this.dgvTonKho);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmBaoCaoTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo tồn kho";
            this.Load += new System.EventHandler(this.frmBaoCaoTonKho_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnTatCa;
        private System.Windows.Forms.Button btnHetHang;
        private System.Windows.Forms.Button btnSapHetHang;
        private System.Windows.Forms.TextBox txtNgưỡng;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboKho;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnInBaoCao;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label lblSoSanPham;
        private System.Windows.Forms.Label lblTongSoLuong;
        private System.Windows.Forms.Label lblTongGiaTri;
        private System.Windows.Forms.DataGridView dgvTonKho;
        private System.Windows.Forms.CheckBox chkChiCoHang;
    }
}
