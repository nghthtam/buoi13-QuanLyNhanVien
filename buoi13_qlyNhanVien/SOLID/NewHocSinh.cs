public abstract class NewHocSinh
{
    public abstract void HocTap();
    public abstract void Thi();


}

public class HSC1 : NewHocSinh
{
    public override void HocTap()
    {
        Console.WriteLine("Học sinh cấp 1 học tập");
    }

    public override void Thi()
    {
        Console.WriteLine("Học sinh cấp 1 thi");
    }
}
public class HSC2 : NewHocSinh, IHuongNghiep, IThiNghiem
{
    public override void HocTap()
    {
        Console.WriteLine("Học sinh cấp 2 học tập");
    }

    public override void Thi()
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