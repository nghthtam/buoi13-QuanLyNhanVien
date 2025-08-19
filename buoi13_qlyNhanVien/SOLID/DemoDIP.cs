public interface IStudentSave
{
    public void LuuThongTin();
}
public class SaveJson : IStudentSave
{
    public void LuuThongTin()
    {
        Console.WriteLine("Lưu thông tin sinh viên vào file json");
    }
}
public class SaveDB : IStudentSave
{
    public void LuuThongTin()
    {
        Console.WriteLine("Lưu thông tin sinh viên vào DB");
    }
}

public class StudentManager
{
    private IStudentSave _studentSave;

    public StudentManager(IStudentSave studentSave)
    {
        _studentSave = studentSave;
    }

    public void LuuThongTin()
    {
        _studentSave.LuuThongTin();
        
    }
}

