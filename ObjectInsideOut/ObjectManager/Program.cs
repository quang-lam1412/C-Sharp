using ObjectManager.Entities;

namespace ObjectManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //CreateEmptyObject();
            PlayWithObjectV2(); 
            Student an = new Student {  Id = "SE1", Name = "AN NGUYỄN", Yob = 2004,Gpa = 8.6 };
            Console.WriteLine("in main , before calling method , an: "+an);
            PlayWithObjectV3(an);
            Console.WriteLine("in main , before calling method , an now is: " + an);
        }
        //kết luận truyền tham số mà là biến object quan gàm bản chất là 2 chàng cx trỏ 1 nàng biến tham ssos và biến ngoài hàm trỏ cx vùng new 
        // trong hàm mà sửa bên ngoài bị sửa the!!!
        //hàm nhận vào biến object đc goijlaf truyền tham chiếu , 2 thằng cx chiểu trỏ 1 vùng new , pass by reference!!
        public static void PlayWithObjectV3(Student s)
        {
            //s là tham số , là bieensobject, nó sẽ trỏ vùng new nào đó
            //vùng new này có thể từ bên ngoài đưa vào , hoặc s chủ động tạ vùng new riêng
            Console.WriteLine("in function before updating gpa: "+s);
            
            //sửa object bên trng hàm !!!!!!!!!!
            s.Gpa = 8.8; //trc đó là bao nheeiu k biết 
            Console.WriteLine("in function before updating gpa: " + s);
        }
        public static void PlayWithObjectV2()
        {
            //2 chàng cùng trỏ 1 nàng
            Student s1 = new Student { Gpa = 8.5, Id = "SE1", Name = "AN NGUYỄN", Yob = 2004 };
            Console.WriteLine("S1: " + s1);//gọi thầm tên em
            Student s2 = s1; //2 chàng cùng trỏ 1 nàng

            s1 = null; //s1 k còn trỏ ai nx hỏi rằng s1 s2 khi ra thế nào
            Console.WriteLine("ARFTER S1 = NULL");
            Console.WriteLine("S1 after null: " +s1);
            Console.WriteLine("S2 after null: " +s2);//s2 vẫn còn trỏ vùng neww s1 vô định k trỏ ai cả

            //khi 1 biến đang trỏ null cấm tuyệt đối gọi hàm, vì sẽ bị null refence exception app bị giết vì vùng nill k có hàm để gọi
            //trong viết code, kiểm tra != null thì mới dc gọi hàm khi ta k chắc biến có giá tri hay k , ví dụ khi query từ db lên
            Student s3 = s2;//vị trí câu lệnh nà cực kỳ qua trọng giữ lại vùng new trc khi k còn ai trỏ , s1 đi chs s2 sắp đi
            //
            s2 = null;//ram thế nào
            //vùng neww thằng k bị mồ côi - orphan memory, k có con trỏ trỏ đến
            Console.WriteLine("s1 after s1 & s2 null: "+s1);
            Console.WriteLine("s2 after s1 & s2 null: "+s2);
            //bộ gom rác của runtume /garbaage collertor sẽ đi gom, clear vùng new mồ côi để dành sẳn cho các new sua này

            


        }
        public static void PlayWithObjectV1()
        { 
            //2 chàng cùng trỏ 1 nàng
            Student s1 = new Student { Gpa = 8.5, Id = "SE1", Name = "AN NGUYỄN", Yob = 2004  };
            Console.WriteLine("S1: "+s1);//gọi thầm tên em
            Student s2 = s1; //2 chàng cùng trỏ 1 nàng

            //s2 và s1 cx trỏ chung 1 vùng new  bự trong ram vùng new bự này chứa full info id, name, yob, gpa
            //chứng mình trỏ cx
            Console.WriteLine("S2 trỏ cùng s1: "+ s2);
            s2.Gpa = 9.9; //sửa điểm qa s2 hỏi s1 thế nào
            Console.WriteLine("s1 again after 9.9 by s2: "+s1);
            //s1 cầm chắc là 9.9 vì s1 


        }

        public static void CreateEmptyObject()
        {
            //dùng constructor rỗng và default value- tự có sẵn nếu class k có constructor tường mình do ta tự tạo ra
            Student s1 = new Student(); //implicit constructor
            Console.WriteLine("s1 (empty): "+s1);//gọi thầm ToString
            //cài hàm set từng cái , hoặc dùng object iniation
            s1.Id = "SE1";
            s1.Name = "AN NGUYỄN";
            s1.Gpa = 8.6;
            Console.WriteLine("s1 (after setting): " + s1);

            //OBJECT INITIALIZATION
            Student s2 = new Student()
            {
                Id = "SE2",
                Name = "BẢO NGUYỄN",
                Gpa = 9.0,
                Yob = 2004 //có thể set Yob khác với mặc định
            };
            Console.WriteLine($"s2 ful info: {s2}");//gọi thầm
        }
    }
}
