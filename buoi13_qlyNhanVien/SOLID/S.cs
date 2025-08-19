public class S // Nguyên tắc trách nhiêmk đơn lẻ
{
    /*
    Nguyên tắt Single Responsibility Principle (SRP) - Nguyên tắc trách nhiệm đơn lẻ
    Mỗi class chỉ nên có một lý do để thay đổi, nghĩa là mỗi class chỉ nên có một trách nhiệm duy nhất.

    // Ví dụ: class NhanVien chỉ nên quản lý thông tin nhân viên , không liên quan đến nghiêp vụ giao hang, gửi mail.....


    Khi có nhiều service liên quan đến cùng 1 nhóm nghiệp vụ thì nên gom lại thành 1 service lớn để dễ quản lý và sử dụng - FACADE PARTTERN

    */


    // NGUYÊN TẮC O - Open/Closed Principle (OCP) - Nguyên tắc mở/đóng
    /*
    ĐÓNG: Class đã được hoàn thiện, không cần thay đổi nữa
    MỞ : Class có thể mở rộng thêm tính năng mới mà không cần thay đổi code cũ.
    */

    //NGUYÊN TẮC L - Liskov Substitution Principle (LSP) - Nguyên tắc thay thế Liskov
    /*
     Lớp con có thể thay thế cho lớp cha mà không làm thay đổi tính đúng đắn của chưởng trình
     Tập trung vào tính kế thừa và tính đúng đắn của chương trình khi thay thế lớp cha bằng lớp con.
    
    Ví dụ: nếu có một lớp cha là Bird và lớp con là ChimSe, thì ta có thể thay thế Bird bằng ChimSe mà không làm thay đổi tính đúng đắn của chương trình.
    Giải thích theo ngôn ngữ tự nhiên: 
    */
    // NGUYÊN TẮC I - Interface Segregation Principle (ISP) - Nguyên tắc phân tách giao diện
    /*
    - Một class khong nên phụ thuộc vào các interface mà nó không sử dụng. (interface quá lớn)
    - Nên tách các interface lớn thành các interface nhỏ hơn để dễ dàng sử dụng
    - Dùng cái nào thì implement cái đó
    - Tập trung vào interface
    */

    // NGUYÊN TẮC D - Dependency Inversion Principle (DIP) - Nguyên tắc đảo ngược phụ thuộc
    /*
    - Casc module cấp cao không phụ thuộc vào module cập thấp thấp, cả hai đều phụ thuộc vào abstraction (interface)
    - không khởi tạo trực tiếp đối tượng của class mà phụ thuộc vào interface
    
    */

}


public class MuaHangSevice
{
    public void Mua()
    {
        Console.WriteLine("mua");
    }
}
// tính tiền
public class TinhTienService
{
    public void TinhTien()
    {
        Console.WriteLine("tính tiền");
    }
}
// cập nhật kho
public class CapNhatKhoService
{
    public void CapNhatKho()
    {
        Console.WriteLine("cập nhật kho");
    }
}

// facade pattern : khắc phục vấn đề về quá nhiều service bị tách ra 

// gom nghiệp vụ liên quan đến mua hàng lại với nhay thành 1 service lớn 
public class MuaHangOnlineFacade // Facade Pattern
{
    private MuaHangSevice _muaHangSevice;
    private TinhTienService _tinhTienService;
    private CapNhatKhoService _capNhatKhoService;


    public void ThucHienMuaHang()
    {
        _muaHangSevice.Mua();
        _tinhTienService.TinhTien();
        _capNhatKhoService.CapNhatKho();
    }
}

// Muâhng Thanhtoasn khi nhận


// Ví dụ về Liskov 


public interface IFly
{ 
    void Fly();
}
public abstract class Bird
{
    // public abstract void Fly(); // trừu tượng -> bắc buộc phải ghi đè ở class con

    public virtual void An() // có thể ghi đè nhưng không bắt buộc
    {
        Console.WriteLine("Ăn");
    }
    public virtual void Ngủ() // có thể ghi đè nhưng không bắt buộc
    {
        Console.WriteLine("Ngủ");
    }
}

public class ChimSe : Bird, IFly
{
    //nên tách fly ra interface
    public void Fly()
    {
        Console.WriteLine("Bay");
    }
}
public class ChimCanhCut : Bird
{
   
}
