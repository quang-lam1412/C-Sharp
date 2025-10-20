using StudentManager.Entities;
//mượn class ở nơi khác để dùng để đúc ra object , thì phải khai báo mượn, Java gọi là: import
//C# gọi là using
//ghé lên ngăn entities lấy ra cái form gốc Student 
//đi photo - new và phát mọi người điền 
namespace StudentManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CreateStudent();
        }
        public static void CreateStudentV3()
        {
            //Student an = new Student("SE1", "AN NGUYỄN", 2004, 8.6);
            //Student an = new("SE1", "AN NGUYỄN", 2004, 8.6);
            Student an = new(gpa: 8.6,id: "SE1",yob: 2004, name: "AN NGUYỄN");
            //named-arguments: kĩ thuật cho phép truyền value vào hàm lộn xộn thiws tự , miễn là ghi rõ tên tham số nào nhân value nào
            //gpa: 8.6 thì có nghã là giá trị 8.6 dành cho parameter gpa
            //bất chấp gpa đứng ở vị trí nào trong tham số hàm
            an.ShowProfile();
        }

        public static void CreateStudentV2()
        {
            //Student an = new Student("SE1", "AN NGUYỄN", 2004, 8.6);
            Student an = new ("SE1", "AN NGUYỄN", 2004, 8.6);
            //ăn bớt tay phải k cần chỉ ra new student vì đã có manh mối bên tay trái. new theo style simplify - đơn giản kiểu new
            an.ShowProfile();
            var binh = new Student("SE2", "BÌNH LÊ", 2004, 8.7);
            //bỏ data type bên tay trái , vì có manh mối bên tay phải
            //bình chắc chắn là student biến cho đến khi gán value thì biết ngay 
            //type inference - suy luận kiểu dữ liệu
            //mún xài kiểu này thì dùng từ khóa var biến = cvalue ;
            //bắt buộc phải gán ngay khia khai báo 

            //var a; //error vi chưa gán value khi dùng var

            Console.WriteLine(binh);
        }
        public static void CreateStudent()
        {
            Student an = new Student("SE1", "AN NGUYỄN", 2004, 8.6);
            //int yob = 2004;
            //double total =  1 trieu;
            //double pi = 3.14;
            //an đã là sv , giao tiếp với hắn! hỏi hắn sinh điểm tb
            Console.WriteLine("An gpa: " + an.GetGpa());
            Console.WriteLine("An name: {0}", an.GetName());
            Console.WriteLine($"An yob: {an.GetYob()}");
            //in full info
            an.ShowProfile();
            Console.WriteLine(an.ToString());
            an.ToString();
        }
    }
}
