using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectManager.Entities
{
    public class Student
    {
        public string Id { get; set; }//prop tab tab
        public string Name { get; set; }
        public int Yob { get; set; } = 2007;// ~. Yob = 2007, set default _yob =2007
        public double Gpa { get; set; }

        public override string ToString()
        {
            return $"{Id} | {Name} | {Yob} | {Gpa}";
        }

        public Student(string id, string name, int yob, double gpa)
        {
            Id = id;
            Name = name;
            Yob = yob;
            Gpa = gpa;
        }

        public Student()
        {
        }


        //nếu class có 2 constructor bất kuf, thì k tồn tại constructor rỗng nữa , runtime k tạo giúp mình 1 constructor default lí do đã có cách khác để tạo object rồi

        //nhưng C# java cho phép bạn chỉ động - explicit tạo constructor  rỗng tường minh, mình có quyền đưa constructor rỗng ra ánh sáng
        //cú pháp nhanh ctor tab tab
        //lúc này class có 2 constructor 1 rỗng 1 full tham số
        //k ai cấm bạn tạo nhiều constructor
        //nhiều constructor tượng đương nhiều cách 


        //nếu class k có cái phiễu/contructor , thì mặc định runtime sẽ tạo cho class 1 constructor rỗng/default -> y chang java
        //ta chỉ gọi new student () k nhận đầu vào, k làm gì cả
        //khi đó mọi field của object mang fias trị default
        //y chang như tờ guấy forrm biểu mẫu cô ngân hàng , anh công chức ở cơ quan hành chính dưa cho mình kha báo
        //mình giữ cái form  tưc là giữ tờ giấy gốc đc clone ra 1 bản cho mình, mình chưa điền thì nó vẫn là obj của mình
        //vẫn chứa info trắng trơn trên form của mình , default
        //từ từ điền sau tức là điền qua hàm .set()
        //chữ -> rỗng
        //số ->0
        //boolean ->false
        //
    }
}
