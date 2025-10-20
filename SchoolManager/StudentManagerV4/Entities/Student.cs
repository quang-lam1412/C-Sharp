using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV4.Entities
{
    public class Student
    {
    
        private string _id; //id:___
        private string _name; //name:___
        private int _yob; //yob:___
        private double _gpa; //gpa:___

        //get set
        //gõ propfull tab tab để gợi ý 

        public int Yob
        {
            get { return _yob; }
            set { _yob = value; }
        }
        public double Gpa
        {
            get { return _gpa; }
            set { _gpa = value; }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        //_id  ID tương tự
        //kĩ thuật viết get/set đầy đủ cả _backing field và property gồm hàm get/set gộp đc gọi là full property
        //property đầy đủ thành phần, từ khóa propfull tab tab
        //phát hiện vấn đề nhưng lại boiler - plate cái công thức viết get/set vẫn thấy dài dòng , rườm rà

        //level trùm cuối version 5

    }
}
