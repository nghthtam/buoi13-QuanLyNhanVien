using System.Diagnostics.Contracts;
using Newtonsoft.Json;

public class QuanLyNhanVien
{
    private string FileName = "nhanvien.json";
    public List<NhanVien> lst { get; set; } = new List<NhanVien>();

    public QuanLyNhanVien()
    {
        //gọi đọc dữ liệu từ jsoon
    }

    //Thêm Nhân viên
    public void ThemNhanVien(NhanVien newNV)
    {
        lst.Add(newNV);
        Console.WriteLine("Đã thêm nhân viên thành công");
        LuuFile();
    }

    public void HienThiDanhSach()
    {
        Console.WriteLine("----------------------------");
        Console.WriteLine("Danh sách nhân viên: ");
        foreach (NhanVien n in lst)
        {
            n.HienThiThongTin();
        }
    }



    public void Search(string name)
    {
        var nv = lst.Where(c => c.Ten.Equals(name)).ToList();
        if (nv.Count == 0)
        {
            Console.WriteLine("Không tìm thấy nhân viên tương ứng");
        }
        else
        {
            foreach (NhanVien n in nv)
            {
                n.HienThiThongTin();
            }
        }
    }

    public void ThemNhanVienTheoLoai()
    {
        // Hiển thị loại nhân viên
        Console.WriteLine("Chọn loại nhân viên để thêm:");
        Console.WriteLine("1. Nhân viên văn phòng");
        Console.WriteLine("2. Nhân viên sản xuất");
        Console.WriteLine("3. Nhân viên kinh doanh");
        Console.Write("Nhập lựa chọn của bạn (1-3): ");
        int chon;
        while (int.TryParse(Console.ReadLine(), out chon) == false || chon < 1 || chon > 3)
        {
            Console.WriteLine("Vui lòng nhập lựa chọn hợp lệ (1-3):");
        }
        switch (chon)
        {
            case 1:
                NhanVienVanPhong newvp = new NhanVienVanPhong();
                newvp.NhapThongTin();
                ThemNhanVien(newvp);
                // gọi hàm thêm
                break;
            case 2:
                NhanVienSanXuat newsx = new NhanVienSanXuat();
                newsx.NhapThongTin();
                ThemNhanVien(newsx);
                break;
            case 3:
                NhanVienKinhDoanh newkd = new NhanVienKinhDoanh();
                newkd.NhapThongTin();
                ThemNhanVien(newkd);
                break;
            default:
                Console.WriteLine("Lựa chọn không hợp lệ.");
                break;
        }
    }

    public void LuuFile()
    {
        string json = JsonConvert.SerializeObject(lst, new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            TypeNameHandling = TypeNameHandling.All
        });

        File.WriteAllText(FileName, json);
        Console.WriteLine("Dữ liệu đã được lưu vào file Json");
    }

    public void DocFile()
    {
        //Kiểm tra tồn tại
        if (File.Exists(FileName))
        {
            //nếu tồn tại
            string json = File.ReadAllText(FileName);
            //Chuyển json sang list
            lst = JsonConvert.DeserializeObject<List<NhanVien>>(json, new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.All
            })  ?? new List<NhanVien>();
            Console.WriteLine("Dữ liệu đã được đọc từ file JSON");
        }
        else
        {
            Console.WriteLine("File không tồn tại, khởi tạo danh sách rỗng");
            lst = new List<NhanVien>();
        }
    }



}