using ObjectArray.Entities;

namespace ObjectArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CreateStudentV2();
        }

        public static void CreateStudentV2()
        { 
            Student[] arr = new Student[60];
            //arr[0] = 50; //primitive
            arr[0] = new Student() { Id = "SE1", Name = "AN", Yob = 2004, Gpa = 8.6 };
            arr[1] = new Student() { Id = "SE2", Name = "BINH", Yob = 2004, Gpa = 8.7 };
            arr[2] = new Student() { Id = "SE3", Name = "CUONG", Yob = 2005, Gpa = 8.8 };
            arr[3] = new Student() { Id = "SE4", Name = "DUNG", Yob = 2006, Gpa = 8.9 };
            arr[4] = new Student() { Id = "SE5", Name = "EM", Yob = 2007,Gpa = 0 };

            //mảng chưa full cấm for hết vì null exception , [5],[6] ... [59] trỏ null default
            for (int i = 0; i < 50; i++)
            {
                //Console.WriteLine(arr[i].ToString);
                Console.WriteLine(arr[i].Name);
            }
            //arr.Length
            //mảng có những hạn chế như sau:
            //1. k đc for hết nếu chưa gán phần tử còn lại- y chang nhiw nhìn 1 kháng phòng phòng họp k đc đếm số ghế , mà phải đếm số ng có mặt
            //2. xín bao nhiều ram (số ghế, số phần tử ) fix nhiêu đó 
            //phog thiết kế 30 chỗ chỉ chứa đc 30 cần thêm thu nhỏ lạo k cho
            //java C# cung cấp thêm kỹ thuạt làm cái túi co giãn kích thước , muốn nhiều có nhiều ,muồn ít có ít , xóa thì thủ nhỏ lại, cần thêm nới ra
            //map(treemap, hashmap), set(treeSet, hashSet), list(arrayList,vector)=> túi chứa con trỏ , túi chứa các biến ojbect co giãn số con trỏ thêm bớt mảng object nhưng linh hoạt về kích thước
            //collection trong c#
        }
        public static void CreateStudentV1()
        {
            //hãy lưu giùm tui thông tin của 30 sinh viên lớp này
            //30 nhát new Student(...) {...} -> 30 object -> 30 object, 30 "value"
            //ta cx cần đặt tên cho 30 nhát new , 30 biến
            //y chang như lưu con số cx cần 30 biến
            int a = 5, b = 6, c = 7, d = 8, e = 9, f = 30;//6 biến 6 value

            int[] arr = new int[60];//60 biến chưa có value

            arr[0] = 5;
            arr[1] = 10;
            arr[2] = 15;

            ////6 sv thì sao, 6 value y chang
            Student s1 = new Student() { }, s2 = new Student(), s3 = new Student(), s4 = new Student(), s5 = new Student(), s6 = new Student();

            Student[] ss = new Student[60];//60 biến chưa có value
             //value nè:
             ss[0] = new Student() { };
             ss[1] = new Student() { };//value phức tạp
             ss[2] = new Student() { };
             ss[3] = new Student() { };
             ss[4] = new Student() { };
            //ss[5],ss[6],ss[7]... ss[59] chưa gì bên trong
            //ss[0] chấm ra gì?? ss[0] .id .name
            //ss chấm ra gì?? ra length

            Console.WriteLine(ss[0].ToString());//màn hình có gì  ||0|0|
            Console.WriteLine(ss[0].ToString());//màn hình có gì  ||0|0|
            Console.WriteLine(ss[59].ToString());//màn hình có gì  Exception null reference
            //khi chs mảng object cấm tuyệt đối dỏ hết , vì phần còn lại của mản mang default 0 tức là null tỏ dáy ram
            //đáy ram thì k có hàm nào cả chấm gọi hàm là vỡ mặt
            //tưởng tượng mảng objet như 1 cáu túi đựng các mín đồ , mỗi món đồ là 1 object vì ta mô ta đc từng món đồ: bốc ra 1 cáu điện thoại thì hỏi tiếp đc điện thoại có gì chấm tiếp
            //mảng object chính là mảng con trỏ , 2 tầng dấu chấm!!!!!


            //tưởng tượng mảng primitivw như là 1 túi  dựng con số loto
            //bốc ra con số loto thì thôi lấy xài luôn
            //mảng primitive 1 tầng dấu chấm 
        }
    }
}
