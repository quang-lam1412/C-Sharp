namespace BasicList1
{
    internal class Program
    {
        static void Main(string[] args)
        {//typesafe: an toàn kiểu dữ liệu
            List<Student> bag = new List<Student>();
            ////            bag.add(student nào đó)
            ///Student [] bag = new student[500];
            //có túi mảng chứa nhiều con trỏ student l cho lộn xộn món khác
            bag.Add(new Student() { Id = "SE1", Name = "An"});//yob , gpa default 0
            bag.Add(new Student() { Id = "SE2", Name = "BINH"});
            bag.Add(new Student() { Id = "SE3", Name = "CUONG"});

            Student s = new Student() { Id = "SE4", Name = "DUNG" };
            bag.Add(s);

            //bag[i] = x; x new();
            Console.WriteLine("the list of student");
            foreach (Student x in bag) //luôn đc quyền for hết [i] hoặ each
            {
                //Console.WriteLine(x.Name);
                Console.WriteLine(x); //gọi thầm ToString

            }
        }
        
        public class Student
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public int Yob { get; set; }
            public double Gpa { get; set; }

            public override string ToString()
            {
                return $"{Id} | {Name} | {Yob} | {Gpa}";
            }
        }
    }
}
