using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagerV2.Entities
{
    public class Student
    {
        private string _id; //id:___
        private string _name; //name:___
        private int _yob; //yob:___
        private double _gpa; //gpa:___

        
        public Student(string id, string name, int yob, double gpa)
        {
            _id = id;
            _name = name;
            _yob = yob;
            _gpa = gpa;
        }

        public override string? ToString()
        {
            //return base.ToString(); chính là super trong java
            return $"{_id} | {_name} | {_yob} | {_gpa}";
        }
        //get set phải tự gõ , vì 1 lí do , sẽ học sau
        public string GetName() => _name;

        public void SetName(string value)=> _name = value;
        //expression body - dẹp đi cú pháp rườm rài khi hàm chỉ có 1 lệnh duy nhất





        //constructor , get, set,tostring
        //gõ code như java , hoặc dùng phím generae
        //ctrl .
    }
}
