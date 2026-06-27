class Box <T>
{
    public T GiaTri { get; set; }
}
class NhanVien
{
    
}
class CucGach
{
    public string Ten { get; set; }
    public int SoLuong { get; set; }
}

class QuanLy<T> where T : class
{
    List<T> list= new List<T>();
}
interface INhanVien
{
}
class NVVP: INhanVien
{
    
}
class QuanLyNhanVien<T> where T : INhanVien
{
    List<T> list= new List<T>();
}
class Cat
{
    public string Ten { get; set; }
    public Cat(string ten)
    {
        Ten = ten;
    }
    public void Speak()
    {
        Console.WriteLine($"Meo meo, ten toi la {Ten}");
    }
}