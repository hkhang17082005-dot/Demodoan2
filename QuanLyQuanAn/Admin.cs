using BUS;
using DAL.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanAn
{
    public partial class fAdmin : Form
    {
        public fAdmin()
        {
            InitializeComponent();
        }

        private QLQAContext context = new QLQAContext();
        private DoanhThuService doanhthuservice = new DoanhThuService();
        private BanAnService bananservice = new BanAnService();
        private MonanService monanservice = new MonanService();
        private KhoHangService khohangservice = new KhoHangService();   
        private TaiKhoanService taikhoanservice = new TaiKhoanService();    
        private void LoadDoanhThu()
        {
            dtgvDoanhThu.DataSource = doanhthuservice.GetAll();
        }
        /*private void LoadMonAn()
        {
            var listFood = monanservice.GetAll();  
            dtgvThucAn.DataSource = listFood.Select(x=> new
            {
                x.ID,
                x.TenMonAn,
                x.DonGia,
                x.HinhAnh
            }).ToList();
            if (dtgvThucAn.Columns.Contains("HinhAnh"))
                dtgvThucAn.Columns["HinhAnh"].Visible = false;

            
            if (!dtgvThucAn.Columns.Contains("HinhAnhThuc"))
            {
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
                imgCol.Name = "HinhAnhThuc";
                imgCol.HeaderText = "Hình ảnh món ăn";
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                dtgvThucAn.Columns.Add(imgCol);
            }

            // Load ảnh
            foreach (DataGridViewRow row in dtgvThucAn.Rows)
            {
                string fileName = row.Cells["HinhAnh"].Value?.ToString();
                string path = Path.Combine(Application.StartupPath, "Image", fileName ?? "");
                if (File.Exists(path))
                {
                    using (var imgTemp = Image.FromFile(path))
                    {
                        row.Cells["HinhAnhThuc"].Value = new Bitmap(imgTemp);
                    }
                }
            }
        }
        */
        private void LoadMonAn()
        {
            monanservice.LoadMonAnToGridView(dtgvThucAn);
        }
        private void LoadBanAn()
        {
            bananservice.LoadToGrid(dtgvBanAn);
        }
        private void LoadKhoHang()
        {
            khohangservice.LoadToGrid(dtgvKhoHang);
        }
        
        private void LoadTaiKhoan()
        {
            taikhoanservice.LoadToGrid(dtgvTaiKhoan);
        }
        private void btnTaiKhoanDatLaiMK_Click(object sender, EventArgs e)
        {
            fThongTin f = new fThongTin();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }
        private void fAdmin_Load(object sender, EventArgs e)
        {
            LoadDoanhThu();
            LoadMonAn();
            LoadKhoHang();
            LoadBanAn();
            LoadTaiKhoan();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            DateTime Ngaybd = dtpFrom.Value.Date;
            DateTime Ngaykt = dtpTo.Value.Date;
            var thongke = doanhthuservice.GetByDateRange(Ngaybd, Ngaykt);
            dtgvDoanhThu.DataSource = thongke;
        }
    }
}
