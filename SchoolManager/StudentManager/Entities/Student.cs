using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManager.Entities//sub folder , sub namespace
{
    public class Student
    {
        //khuôn , form , biểu mẫu, temple, blueprint 
        private string _id;//id:___
        private string _name;//name:___
        private int _yob;//yob:___
        private double _gpa;//gpa:___
        
        //hàm contructor là cái phễu nhận vật liệu bên ngoài để vào cacsi khuôn , hành động lấy bít mục điền vào các mục tring biểu mẫu; điền xong ra đc 1 object
        public Student(string id, string name, int yob, double gpa)
        {
            _id = id;//no this. any more
            this._name = name;//dư chứ k sai
            _yob = yob;     //dùng this khi có sự trùng tên 
            _gpa = gpa;     //giữa tham số và bên trong obj
        }
        //cặp hàm / hành động huyền thoại của mỗi object khi đã đc đổ full info: get; set
        public string GetName()
        {
             return _name;
        }
        public int GetYob() {
            return _yob;
        }
        public double GetGpa()=>_gpa;//expression bodies
        //hàm set nhận info từ bên ngoài đè vào info đang có
        //tương đương tẩy xóa , thay info cũ bằng info mới  
        //giống và khác constructor
        public void SetGpa(double gpa)
        {
            _gpa = gpa;//gpa bên ngoài đổ đè vào bên trong
        }
        public void SetId(string id)
        {
            _id = id;//id bên ngoài đổ đè vào bên trong
        }
        //tham số đầu vào của hàm set đặt là gì cx đc , miễn k vi phạm codeing convention; ta đặt trùng tên với atttribute , bỏ đi dấu shift gạch 
        //hoặc đặt là value 1 cách chung chung!!!!!!!!!
        public void SetName(string value)
        =>this._name = value;//name bên ngoài đổ đè vào bên trong
        
        //1 object đc đổ info vào ta sẽ show toàn bộ infor của nó thay vì từng miếng get nhỏ nhỏ, getName, getYob
        //nay ta get hết cả đám
        //2 hàm : show hết info (như ở của tiệm bán đồ có miếng giấy ghi chú hết cấu hình sản phẩm), hoặc trả về chuỗi full info - toString  ToString()

        public void ShowProfile()
        {//4 kỹ thuật ghép chuỗi
            Console.WriteLine($"Student info: {_id} | {_name} | {_yob} | {_gpa}");
        }
        //@Override bên java
        public override string ToString()
        {
            return $"Student info: {_id} | {_name} | {_yob} | {_gpa}";
        }
        //2 hàm này y chang như líc mình gặp chứ csgt , show cccd là show ta full info của mình
    }
}
