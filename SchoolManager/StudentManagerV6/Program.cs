using StudentManagerV6.Entities;
using System.Security.Cryptography;

namespace StudentManagerV6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CreateStudentsV3();
        }
        public static void CreateStudentsV3()//phôt 1 form nhưng chưa điền 
                                             //
        {
            //new full từ đầu 
            Student s1 = new Student("SE1", "AN NGUYỄN ", 2004, 8.6);
            Student s2 = new Student();
            //new và 1 đống hàm set phía sau dài quá , hoặc new dùng conructor bản full
            s2.Id = "SE1";
            s2.Name = "J97";
            //...

            //stype xịn sò
            Student s3 = new Student() { Id = "SE!", Name = "J97", Yob = 2007, Gpa = 8.6 };
            //new và 3 cái sẻ đc gọi, k nhầm với named - agument xài dấu; và trong () của constructor vì là tham só hàm
            //còn đây là { bên trong các hàm set = value , set = value}
            //kĩ thuật này gọi là object initiation khởi tạo object đi kềm hàm set!!!!!!! giống như json
            Console.WriteLine("AN full info again: " + s3);
        }
        public static void CreateStudentsV2()//phôt 1 form nhưng chưa điền 
                                             //
        {
            Student an = new Student();
            //object mà thông tin mang default
            //chữ rỗng, số là 0 , boolean là false
            Console.WriteLine("AN full info: " + an);//gọi thầm ToString()

            //cập nhật hoy
            //xài hàm set

            an.Id = "SE1";
            an.Name = "HOÀNG THÙY LINH - ĐEN VÂU";
            an.Yob = 2004;
            an.Gpa = 8.6;
            Console.WriteLine("AN full info again: " + an);
        }
        public static void CreateStudents()
        {
            Student an = new Student("SE1", "AN NGUYỄN ", 2004,8.6);
            Console.WriteLine("AN full info: "+ an);//gọi thầm ToString()
            //hỏi riêng tên của an?

            Console.WriteLine("AN name: " + an.Name);//ko ngoặc tròn nhen, vì sài biến là get

            //đổi tên thử , xài set
            an.Name = "J97 5 Tỏi"; //tên biến = tức là set giá trị
            Console.WriteLine("AN full info again!!!! :  "+ an);
        }

        

    }
}
