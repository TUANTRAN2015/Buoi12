class Program
{
    static void Main(string[] args)
    {
        //  Box<string> boxA = new Box<string>();
        //  boxA.GiaTri = "Hello World";
        //  Box<int> boxB = new Box<int>();
        //  boxB.GiaTri = 123;
        //  Box<NhanVien> boxC = new Box<NhanVien>();
        //  boxC.GiaTri = new NhanVien();
        //  QuanLy<NhanVien> quanLyNhanVien = new QuanLy<NhanVien>();
        //  QuanLy<CucGach> quanLyCucGach = new QuanLy<CucGach>();
        //  QuanLyNhanVien<NVVP> quanLyNVVP = new QuanLyNhanVien<NVVP>();
                // activator
        // Type tcucgach = typeof(CucGach);
        // dynamic cucgach1 = Activator.CreateInstance(tcucgach);
        // cucgach1.Ten = "Cuc gach 1";
        // Console.WriteLine($"Ten cua cuc gach 1: {cucgach1.Ten}");
        // // khởi tại object vì có contructor có tham số
        // object memon= Activator.CreateInstance(typeof(Cat), "Tom");
        // Cat cat1 = (Cat)memon;
        // cat1.Speak();
        Manager<book> managerBook = new Manager<book>();
        managerBook.Add(new book("C# Programming", "John Doe", 2020));
        managerBook.Add(new book("Java Programming", "Jane Smith", 2019));
        managerBook.Display();
        Manager<Student> managerStudent = new Manager<Student>();
        managerStudent.Add(new Student("Nguyen Van A", "12A1", 2005));
        managerStudent.Add(new Student("Tran Thi B", "12A2", 2006));
        managerStudent.Display();
        managerStudent.AddByActivator();
        managerStudent.Display();

    }
}