// B1 : abstract class NhanVien  có mã tên lương, hàm tạo , hiên thị thông tin, tính lương
// B2 : NhanVienVanPhong : NhanVien
// B3 : NhanVienSanXuat : NhanVien
// B4 : NhanVienKinhDoanh : NhanVien


// B5 : QuanLyNhanVien : List<NhanVien> có hàm thêm nhân viên, hiển thị danh sách nhân viên, tính tổng lương

class Program
{
    static void Main()
    {
        // QuanLyNhanVien quanLy = new QuanLyNhanVien();
        // int choice;
        // do
        // {
        //     Console.ForegroundColor = ConsoleColor.Red;
        //     Console.WriteLine("\n-------------- Menu ------------");
        //     Console.WriteLine("| 1. Thêm");
        //     Console.WriteLine("| 2. Hiển thị danh sách");
        //     Console.WriteLine("| 3. Xoá");
        //     Console.WriteLine("| 4. Thoát chương trình");
        //     Console.WriteLine("------------------------------");
        //     Console.Write("Vui lòng chọn một tùy chọn (1-4): ");
        //     Console.ResetColor();

        //     while (int.TryParse(Console.ReadLine(), out choice) == false || choice < 0 || choice > 4)
        //     {
        //         Console.WriteLine("Vui lòng nhập lựa chọn hợp lệ (0-4):");
        //     }


        //     switch (choice)
        //     {
        //         case 1:
        //             Console.WriteLine("Thêm nhân viên mới");
        //             // show ra là chọn loại nhân viên cần thêm
        //             quanLy.ThemNhanVienTheoLoai();
        //             //viết hàm hiển thị loại nhân viên -> chọn 
        //             // nhập thông tin nv
        //             //
        //             break;
        //         case 2:
        //             quanLy.HienThiDanhSach();
        //             break;
        //         default:
        //             Console.WriteLine("Default case");
        //             break;
        //     }

        // }
        // while (choice != 4);

        // khởi tạo StudentManager
        // tạo quản lý lưu thông tin vào json
        // IStudentSave studentSave = new SaveJson();
        // IStudentSave saveDB = new SaveDB();
        // StudentManager studentManager = new StudentManager(studentSave);
        // // gọi phương thức LuuThongTin
        // studentManager.LuuThongTin();

        // // thay đổi sang lưu vào DB
        // StudentManager studentManager2 = new StudentManager(saveDB);
        // studentManager2.LuuThongTin();

        // CaiLy<HocSinhCap1> ly1 = new CaiLy<HocSinhCap1>();
        // ly1.Show();
        // CaiLy<string> ly2 = new CaiLy<string>();
        // ly2.Show();
        // CaiLy<int> ly3 = new CaiLy<int>();
        // ly3.Show();

        // BlindBox<string> blindBox1 = new BlindBox<string>("Hộp bí mật 1");
        // blindBox1.ShowItem();

        // BlindBox<HocSinhCap1> blindBox2 = new BlindBox<HocSinhCap1>(new HocSinhCap1());
        // blindBox2.ShowItem();

        // BlindBox<List<int>> blindBox3 = new BlindBox<List<int>>(new List<int> { 1, 2, 3, 4, 5 });
        // blindBox3.ShowItem();

        // // int, hocsinhcap1


        // // ACTIVATOR : khởi tạo đối tượng từ tên class , không cần biết kiểu dữ liệu của class đó, không dùng từ khoá new
        // HocSinhCap1 hocSinh = new HocSinhCap1();
        // hocSinh.HocTap();
        // object newhs = Activator.CreateInstance(typeof(HocSinhCap1));
        // if (newhs is HocSinhCap1)
        // {
        //     ((HocSinhCap1)newhs).HocTap();
        // }
        // HocSinhCap1 convertHSC1 = (HocSinhCap1)newhs;
        // convertHSC1.HocTap();

        // ========== DI TỰ VIIẾT =======
        // DIContainer diContainer = new DIContainer();
        // // đăng ký service vào DI container
        // diContainer.Register<IStudentSave, SaveJson>();


        // StudentManager ql = new StudentManager(diContainer.Resolve<IStudentSave>());
        // ql.LuuThongTin();


        // ====== DI THƯ VIỆN =======
 

    }



    //GENERIC TYPE 
    /*
    Generic type là một kiểu dữ liệu có thể nhận bất kỳ kiểu dữ liệu nào khi khởi tạo., cho phép linh hoạt hơn trong việc sử dụng kiểu dữ liệu.

    Triển khai ràng buộc với where
    - where T : class // T chỉ có thể là class, hoặc các kiểu reference : class , string , object, dynamic,
    - where T : ClassA // T chỉ có thể là những class kế thừa/ thực thi từ ClassA
    
    */
    public void SayHello(String name)
    {
        Console.WriteLine("Hello " + name);
    }

    public class CaiLy<T> // T là bất kỳ kiểu dữ liệu nào, có thể là int, string, class, interface, struct, enum, class, ....
    {
        public void Show()
        {
            Console.WriteLine("Type của T là:  " + typeof(T).Name);
        }
    }
    public class BlindBox<T> where T : class // T chỉ có thể là class, hoặc các kiểu reference : class , string , object, dynamic, 
                                             // public class BlindBox<T> where T : IHocTap // T chỉ nhận các class hoặc interface có tên là IHocTap
    {
        public T Item { get; set; }
        public BlindBox(T item)
        {
            Item = item;
        }
        public void ShowItem()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Type của T là:  " + typeof(T).Name);
            Console.WriteLine("Item: " + Item);
            Console.ResetColor();
        }
    }
    public class BlindBox2<T> where T : IHocTap // T chỉ nhận các class hoặc interface có tên là IHocTap
    {
        public T Item { get; set; } = Activator.CreateInstance<T>(); // khởi tạo đối tượng T bằng Activator.CreateInstance<T>()
        public BlindBox2()
        {
        }

        public void ShowItem()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Type của T là:  " + typeof(T).Name);
            Console.WriteLine("Item: " + Item);
            Console.ResetColor();
        }
    }





}

