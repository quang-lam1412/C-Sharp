using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV5.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Yob { get; set; }
        public double Gpa { get; set; }
        //cú pháp này là cú phap rút gọn , dẹp luôn _backing field cho đỡ nhàm chán
        //khi run time , C# sẽ tự động tạo ra _backing field tương ứng, để trả lại bản gốc get /set full
        //id, name, yob, gpa nó là hàm get/set trá hình, nhưng bản chất đằng sau class phải có field để lưu giá trị đổ vào qua contructor
        //cú pháp get/set nắng gọn,giấu đi backing field là auto-generated property
        //bạn thích xài cách full hay cách rút gọn thích
    }
}
