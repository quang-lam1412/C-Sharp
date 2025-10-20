using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManageV3.Entities
{
    public class Student
    {
        private String _id;//backing field
        private String _name;//chống lưng cho hàm get set style mới, chống lưng cho thằng property id
        private int _yob;//Yob
        private double _gpa;//Gpa

        public Student(string id, string name, int yob, double gpa)
        {
            _id = id;
            _name = name;
            _yob = yob;
            _gpa = gpa;
        }
        //get set style mới
        public String Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public String Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public int Yob 
        {
            get { return _yob; }
            set { _yob = value; }
        }
        //public double Gpa 
        //{
        //    get { return _gpa; }
        //    set { _gpa = value; }
        //}
        public double Gpa
        {
            get => _gpa; 
            set => _gpa = value; 
        }
    }
}
