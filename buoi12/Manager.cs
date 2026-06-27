using System.Reflection;
class Manager <T> where T: class
{
    List<T> list= new List<T>();
    public void Add(T item)
    {
        list.Add(item);
    }
  public void Display()
    {
        foreach (var item in list)
        {
            Console.WriteLine($"Danh sach cac doi tuong trong quan ly {typeof(T).Name}");
            Console.WriteLine(item.ToString());
        }   
    }  
    public void AddByActivator()
    {
        T item= Activator.CreateInstance<T>();
        /// LẤY PREOPERTY CỦA OBJECT
        PropertyInfo[] properties = typeof(T).GetProperties();
        foreach(PropertyInfo pro in properties)
        {
          Console.WriteLine($"--Nhập {pro.Name}");
            string value= Console.ReadLine();
            // value string, int, double
            // chuyển đổi type
            var valueconvert= Convert.ChangeType(value, pro.PropertyType);
            pro.SetValue(item,valueconvert);
            // set giá trị propertie đang nhập cho item-> đối tượng được khởi tạo
        }
        // nhập xong properties thì thêm vào list đang quảng lý
        list.Add(item);
        
    }
}
class Student
{
    public string FullName { get; set; }
    public string ClassName { get; set; }
    public int Yob { get; set; }
    public Student(){}
    public Student( string fullName, string className, int yob)
    {
        FullName = fullName;
        ClassName = className;
        Yob = yob;
    }
    public override string ToString()
    {
        return $"FullName: {FullName}, ClassName: {ClassName}, Yob: {Yob}";
    }

}
class book
{
    public string BookName { get; set; }
    public string AuthorName { get; set; }
    public book(){}
    public int Year { get; set; }
    public book(string bookName, string authorName, int year)
    {
        BookName = bookName;
        AuthorName = authorName;
        Year = year;
    }
    public override string ToString()
    {
        return $"BookName: {BookName}, AuthorName: {AuthorName}, Year: {Year}";
    }
}