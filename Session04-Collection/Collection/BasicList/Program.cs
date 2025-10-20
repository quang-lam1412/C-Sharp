using BasicArrayList.Entities;
using System.Collections;

namespace BasicList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlayWithArrayList();
        }
        public static void PlayWithArrayList()
        {
            //java : list gồm 2 thằng con là arrayList và Vector
            //      abstract                cu thể - concrete class
            //List      bag = new ArrayList();
            //ArrayList      bag = new ArrayList();
            //List      bag = new ArrayList(); cấm !!!!!!!!!!!

            //C# : List và ArrayList rât khác nhau!!!!
            //      2 thằng đều new đc luôn!!!!!!!
            //2 thằng đều là concrete class, class cụ thể 
            ArrayList bag = new ArrayList();//có 1 cái túi sẽ đựng nhiều con trỏ!!!! trỏ vào các object khác
            //nó là một mảng , khởi đầu là 0 phần từ , add() vào thì thêm phần tử , thêm con trỏ

            //bag[0] = ??;
            //bag[1] = ??; theo mảng
            bag.Add(5);
            bag.Add(10);
            bag.Add(3.14);
            bag.Add("Hello");
            bag.Add(new Student() { Id = "SE1", Name = "AN"});
            //ArrayList trong C# cho phép add lộn xộn von trỏ , phần tử
            //in thử coi
            Console.WriteLine("THE LIST OF VALUES");
            for (int i = 0; i < bag.Count; i++)
            {
                Console.WriteLine(bag[i]);
            }
            //ArrayList là cái mảng co giãn chứa lộn xộn các loại object bên trong
            //để k chứa lộn xộn bên trong, C# cung cấp thêm list
            //khi new List() thì chỉ có chứa 1 loại object nào đó mà thoy
            //java cấm new List() 
        }
    }
}
