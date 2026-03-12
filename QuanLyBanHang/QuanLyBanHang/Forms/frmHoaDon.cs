using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
namespace QuanLyBanHang.Forms
{
    public partial class frmHoaDon : Form
    {
        public frmHoaDon()
        {
            InitializeComponent();
        }
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        int id;
        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.SoLuongBan * r.DonGiaBan),
                XemChiTiet = "Xem chi tiết"
            }).ToList();
            dataGridView.DataSource = hd;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa hóa đơn?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                HoaDon hd = context.HoaDon.Find(id);
                if (hd != null)
                {
                    context.HoaDon.Remove(hd);
                }
                context.SaveChanges();
                frmHoaDon_Load(sender, e);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult thoat = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (thoat == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "HoaDon_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        // --- XUẤT SHEET 1: HÓA ĐƠN ---
                        DataTable tableHoaDon = new DataTable();
                        tableHoaDon.Columns.AddRange(new DataColumn[] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("HoVaTenNhanVien", typeof(string)),
                    new DataColumn("HoVaTenKhachHang", typeof(string)),
                    new DataColumn("NgayLap", typeof(DateTime)),
                    new DataColumn("GhiChuHoaDon", typeof(string))
                });

                        // Dùng LINQ Select để lấy tên thay vì lấy ID
                        var listHoaDon = context.HoaDon.Select(r => new
                        {
                            r.ID,
                            HoVaTenNhanVien = r.NhanVien.HoVaTen,
                            HoVaTenKhachHang = r.KhachHang.HoVaTen,
                            r.NgayLap,
                            r.GhiChuHoaDon
                        }).ToList();

                        foreach (var hd in listHoaDon)
                        {
                            tableHoaDon.Rows.Add(hd.ID, hd.HoVaTenNhanVien, hd.HoVaTenKhachHang, hd.NgayLap, hd.GhiChuHoaDon);
                        }
                        var sheet1 = wb.Worksheets.Add(tableHoaDon, "HoaDon");
                        sheet1.Columns().AdjustToContents();

                        // --- XUẤT SHEET 2: CHI TIẾT HÓA ĐƠN ---
                        DataTable tableChiTiet = new DataTable();
                        tableChiTiet.Columns.AddRange(new DataColumn[] {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("HoaDonID", typeof(int)),
                    new DataColumn("TenSanPham", typeof(string)), // Xuất Tên SP thay vì ID
                    new DataColumn("SoLuongBan", typeof(short)),
                    new DataColumn("DonGiaBan", typeof(int))
                });

                        var listChiTiet = context.HoaDon_ChiTiet.Select(ct => new
                        {
                            ct.ID,
                            ct.HoaDonID,
                            TenSanPham = ct.SanPham.TenSanPham,
                            ct.SoLuongBan,
                            ct.DonGiaBan
                        }).ToList();

                        foreach (var ct in listChiTiet)
                        {
                            tableChiTiet.Rows.Add(ct.ID, ct.HoaDonID, ct.TenSanPham, ct.SoLuongBan, ct.DonGiaBan);
                        }
                        var sheet2 = wb.Worksheets.Add(tableChiTiet, "HoaDon_ChiTiet");
                        sheet2.Columns().AdjustToContents();

                        // Lưu file
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi Xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private DataTable DocDuLieuTuSheet(IXLWorksheet worksheet)
        {
            DataTable table = new DataTable();
            bool firstRow = true;
            string readRange = "1:1";

            foreach (IXLRow row in worksheet.RowsUsed())
            {
                if (firstRow)
                {
                    readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                    foreach (IXLCell cell in row.Cells(readRange))
                        table.Columns.Add(cell.Value.ToString());
                    firstRow = false;
                }
                else
                {
                    table.Rows.Add();
                    int cellIndex = 0;
                    foreach (IXLCell cell in row.Cells(readRange))
                    {
                        table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                        cellIndex++;
                    }
                }
            }
            return table;
        }
        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        // Đọc 2 sheet từ Excel
                        IXLWorksheet sheetHoaDon = workbook.Worksheet("HoaDon");
                        DataTable tableHoaDon = DocDuLieuTuSheet(sheetHoaDon);

                        IXLWorksheet sheetChiTiet = workbook.Worksheet("HoaDon_ChiTiet");
                        DataTable tableChiTiet = DocDuLieuTuSheet(sheetChiTiet);

                        if (tableHoaDon.Rows.Count > 0)
                        {
                            foreach (DataRow rHoaDon in tableHoaDon.Rows)
                            {
                                // 1. Dò tìm ID Nhân viên và Khách hàng dựa vào Tên
                                string tenNV = rHoaDon["HoVaTenNhanVien"].ToString();
                                var nhanVien = context.NhanVien.FirstOrDefault(n => n.HoVaTen == tenNV);
                                if (nhanVien == null) throw new Exception($"Không tìm thấy nhân viên: {tenNV}");

                                string tenKH = rHoaDon["HoVaTenKhachHang"].ToString();
                                var khachHang = context.KhachHang.FirstOrDefault(k => k.HoVaTen == tenKH);
                                if (khachHang == null) throw new Exception($"Không tìm thấy khách hàng: {tenKH}");

                                // 2. Tạo Hóa đơn mới
                                HoaDon hd = new HoaDon();
                                hd.NhanVienID = nhanVien.ID;
                                hd.KhachHangID = khachHang.ID;
                                hd.NgayLap = Convert.ToDateTime(rHoaDon["NgayLap"]);
                                hd.GhiChuHoaDon = rHoaDon["GhiChuHoaDon"].ToString();

                                context.HoaDon.Add(hd);
                                context.SaveChanges(); // Lưu để sinh ra hd.ID

                                // 3. Tìm các chi tiết tương ứng với ID hóa đơn cũ trong Excel
                                string oldHoaDonID = rHoaDon["ID"].ToString();
                                DataRow[] chiTietRows = tableChiTiet.Select($"HoaDonID = '{oldHoaDonID}'");

                                foreach (DataRow rChiTiet in chiTietRows)
                                {
                                    // Dò tìm ID Sản phẩm dựa vào Tên sản phẩm
                                    string tenSP = rChiTiet["TenSanPham"].ToString();
                                    var sanPham = context.SanPham.FirstOrDefault(s => s.TenSanPham == tenSP);
                                    if (sanPham == null) throw new Exception($"Không tìm thấy sản phẩm: {tenSP}");

                                    // Tạo chi tiết hóa đơn
                                    HoaDon_ChiTiet ct = new HoaDon_ChiTiet();
                                    ct.HoaDonID = hd.ID; // Gán theo ID mới
                                    ct.SanPhamID = sanPham.ID;
                                    ct.SoLuongBan = Convert.ToInt16(rChiTiet["SoLuongBan"]);
                                    ct.DonGiaBan = Convert.ToInt32(rChiTiet["DonGiaBan"]);

                                    context.HoaDon_ChiTiet.Add(ct);
                                }
                                context.SaveChanges();
                            }
                            MessageBox.Show("Đã nhập thành công dữ liệu Hóa đơn và Chi tiết.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Tải lại lưới dữ liệu
                            frmHoaDon_Load(sender, e);
                        }
                        else
                        {
                            MessageBox.Show("Tập tin Excel Hóa đơn rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi Nhập Excel", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
//import export định dạng ->dữ liệu bán hàng 
//tbao có bn dòng đã import thành công, có bn dòng lỗi (nếu có), vì sao  -> lỗi do tên nv, tên kh, tên sp không tồn tại trong CSDL