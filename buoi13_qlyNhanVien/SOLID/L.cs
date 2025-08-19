public interface IHocTap
{
    void HocTap();

    void Thi();

}
// tách interface ra thành các interface nhỏ hơn
// nếu có một interface quá lớn thì sẽ khó khăn trong việc sử dụng, vì vậy ta nên tách nó ra thành các interface nhỏ hơn để dễ dàng sử dụng hơn.
// Ví dụ:
public interface IThiNghiem
{
    void ThiNghiem();
}
public interface IHuongNghiep
{
    void HuongNghiep();
}
public interface ITraNoMon
{
    void TraNoMon();
}



public class HocSinhCap1 : IHocTap
{

    public void HocTap()
    {
        Console.WriteLine("Học sinh cấp 1 học tập");
    }

    public void Thi()
    {
        Console.WriteLine("Học sinh cấp 1 thi");
    }

}

public class HocSinhCap2 : IHocTap, IThiNghiem, IHuongNghiep
{
    public void HocTap()
    {
        Console.WriteLine("Học sinh cấp 2 học tập");
    }

    public void Thi()
    {
        Console.WriteLine("Học sinh cấp 2 thi");
    }

    public void HuongNghiep()
    {
        Console.WriteLine("Học sinh cấp 2 có hướng nghiệp");
    }

    public void ThiNghiem()
    {
        Console.WriteLine("Học sinh cấp 2 có thí nghiệm");
    }
}
public class SVDaiHoc : IHocTap, IThiNghiem, IHuongNghiep, ITraNoMon
{
    public void HocTap()
    {
        Console.WriteLine("Học sinh cấp 3 học tập");
    }

    public void Thi()
    {
        Console.WriteLine("Học sinh cấp 3 thi");
    }

    public void HuongNghiep()
    {
        Console.WriteLine("Học sinh cấp 3 có hướng nghiệp");
    }

    public void ThiNghiem()
    {
        Console.WriteLine("Học sinh cấp 3 có thí nghiệm");
    }

    public void TraNoMon()
    {
        Console.WriteLine("Học sinh cấp 3 trả nợ môn");
    }
}