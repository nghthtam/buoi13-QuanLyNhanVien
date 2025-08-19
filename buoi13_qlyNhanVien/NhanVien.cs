public abstract class NhanVien
{
    // Thuộc tính
    public string Ma { get; set; }
    public string Ten { get; set; }
    public double Luong { get; set; }

    // Hàm tạo
    public NhanVien() { }
    public NhanVien(string ma, string ten, double luong)
    {
        Ma = ma;
        Ten = ten;
        Luong = luong;
    }
    // Phương thức hiển thị thông tin
    public virtual void HienThiThongTin()
    {
        Console.WriteLine($"Mã: {Ma}, Tên: {Ten}, Lương: {Luong}");
    }
    public virtual void NhapThongTin()
    {
        Console.Write("Nhập mã: ");
        Ma = Console.ReadLine();
        Console.Write("Nhập tên: ");
        Ten = Console.ReadLine();
        Console.Write("Nhập lương: ");
        Luong = double.Parse(Console.ReadLine());
    }
    // phương thức abs
    public abstract double TinhLuong();
}


public class NhanVienVanPhong : NhanVien
{
    public int GioOT { get; set; }
    // 
    public override double TinhLuong()
    {
        double newLuong = Luong + (GioOT * 20);
        return newLuong;
    }
    public override void HienThiThongTin()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Nhân viên văn phòng\nTên {Ten}, Mã {Ma}, Lương {TinhLuong()}, Giờ OT {GioOT}");
        Console.ResetColor();
    }
    public override void NhapThongTin()
    {
        base.NhapThongTin();
        Console.Write("Nhập giờ OT: ");
        GioOT = int.Parse(Console.ReadLine());
    }
}
public class NhanVienSanXuat : NhanVien
{
    public int SoSanPham { get; set; }
    public override double TinhLuong()
    {
        double newLuong = Luong + (SoSanPham * 50);
        return newLuong;
    }
    // Phương thức hiển thị thông tin
    public override void HienThiThongTin()
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("Nhân viên sản xuất");
        Console.WriteLine($"Tên: {Ten}, Mã: {Ma}, Lương: {TinhLuong()}, Số sản phẩm: {SoSanPham}");
        Console.ResetColor();
    }
    public override void NhapThongTin()
    {
        base.NhapThongTin();
        Console.Write("Nhập số SP: ");
        SoSanPham = int.Parse(Console.ReadLine());
    }
}
public class NhanVienKinhDoanh : NhanVien
{
    public double DoanhSo { get; set; }
    // ghi đè tính lương
    public override double TinhLuong()
    {
        double newLuong = Luong + (DoanhSo * 0.1);
        return newLuong;
    }
    // Phương thức hiển thị thông tin
    public override void HienThiThongTin()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Nhân viên kinh doanh");
        Console.WriteLine($"Tên: {Ten}, Mã: {Ma}, Lương: {TinhLuong()}, Doanh số: {DoanhSo}");
        Console.ResetColor();
    }
    public override void NhapThongTin()
    {
        base.NhapThongTin();
        Console.Write("Nhập giờ OT: ");
        DoanhSo = double.Parse(Console.ReadLine());
    }
}
